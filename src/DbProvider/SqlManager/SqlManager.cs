using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace FlexiObject.DbProvider
{
    // One logical operation, sequential access only: DbContext is not thread safe.
    public static class SqlManager
    {
        private static readonly AsyncLocal<Session> Current = new();
        private static IAppDbSettings _settings;
        public static void RegisterManager(AppDbSettings settings) => _settings = settings;
        public static ISqlConnectionItem Register(Guid owner)
        {
            if (_settings == null && (Current.Value == null || Current.Value.Items.Count == 0)) throw new InvalidOperationException("Register database settings first.");
            return Register(owner, () => new AppDbContext(_settings));
        }
        public static ISqlConnectionItem Register(Guid owner, Func<AppDbContext> factory)
        {
            if (owner == Guid.Empty) throw new ArgumentException("Owner must not be empty.", nameof(owner));
            if (Current.Value == null || Current.Value.Items.Count == 0)
                Current.Value = new Session(factory());
            return Current.Value.Register(owner);
        }
        internal sealed class Session
        {
            internal readonly AppDbContext Context;
            internal readonly Dictionary<Guid, SqlConnectionItem> Items = new();
            private Guid _owner;
            private IDbContextTransaction _transaction;
            internal Session(AppDbContext context) => Context = context;
            internal ISqlConnectionItem Register(Guid owner)
            {
                if (Items.TryGetValue(owner, out var existing)) return existing;
                if (Items.Count == 0) _owner = owner;
                var item = new SqlConnectionItem(owner, this);
                Items.Add(owner, item);
                return item;
            }
            internal void Begin(Guid owner)
            {
                if (!Context.Database.IsRelational())
                    throw new NotSupportedException("EF InMemory has no transactions. Use SQLite :memory: for transactional tests.");
                if (_transaction == null && owner == _owner)
                    _transaction = Context.Database.BeginTransaction();
            }
            internal void Commit(Guid owner)
            {
                if (owner != _owner || _transaction == null) return;
                _transaction.Commit();
                _transaction.Dispose();
                _transaction = null;
            }
            internal void Rollback()
            {
                if (_transaction == null) return;
                try { _transaction.Rollback(); }
                finally
                {
                    _transaction.Dispose();
                    _transaction = null;
                    Context.ChangeTracker.Clear();
                }
            }
            internal void Transfer(Guid from, Guid to)
            {
                if (from != _owner || !Items.ContainsKey(to))
                    throw new InvalidOperationException("Only the owner can transfer ownership to a registered participant.");
                _owner = to;
            }
            internal void Close(Guid owner)
            {
                Items.Remove(owner);
                if (Items.Count == 0)
                {
                    try { Rollback(); }
                    finally { Context.Dispose(); }
                }
                else if (_owner == owner) _owner = Items.Keys.First();
            }
        }
    }
}
