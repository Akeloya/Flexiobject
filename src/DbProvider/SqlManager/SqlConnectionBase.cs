using System;

namespace FlexiObject.DbProvider
{
    public sealed class SqlConnectionItem : ISqlConnectionItem
    {
        private readonly SqlManager.Session _session;
        private bool _closed;
        internal SqlConnectionItem(Guid owner, SqlManager.Session session)
        { Owner = owner; _session = session; }
        public Guid Owner { get; }
        public AppDbContext Context { get { CheckOpen(); return _session.Context; } }
        private void CheckOpen()
        { if (_closed) throw new ObjectDisposedException(nameof(SqlConnectionItem)); }
        public void BeginTransaction() { CheckOpen(); _session.Begin(Owner); }
        public void CommitTransaction() { CheckOpen(); _session.Commit(Owner); }
        public void RollbackTransaction() { CheckOpen(); _session.Rollback(); }
        public void TransferOwnership(Guid owner) { CheckOpen(); _session.Transfer(Owner, owner); }
        public void Close()
        {
            if (_closed) return;
            _closed = true;
            _session.Close(Owner);
        }
        public void Dispose() => Close();
    }
}
