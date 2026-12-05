using FlexiObject.Core.Interfaces;
using FlexiObject.Core.Repository.Database;

using System;
using System.Text.Json.Serialization;
using FlexiObject.API.Repositories;
using FlexiObject.Core.Transport.DataContracts;
using System.Threading;
using System.Threading.Tasks;

namespace FlexiObject.API.Model
{
    public class Session : AppBase, ISession, IAdministrationSession
    {
        private readonly IUserRepository _userDbRepository;
        private readonly ICustomObjectRepository _customObjectRepository;
        private readonly IAdministrationSession _administration;
        private readonly Action _logoff;
        private bool _closed;
        public Session(Application app, AccountDataContract user, IAdministrationSession administration, Action logoff = null) : base(app, app)
        {
            _administration = administration;
            _logoff = logoff;
            _userDbRepository = new AdministrationUserRepository(app, administration);
            ActiveUser = new User(app, this, _userDbRepository, null, AdministrationUserRepository.Entity(user));
        }
        public Session(Application app, IUserRepository userDbRepo, ICustomObjectRepository customObjectRepository): base(app, app)
        {
            _userDbRepository = userDbRepo;
            _customObjectRepository = customObjectRepository;
        }
        public ICustomFolders RequestFolders => throw new NotImplementedException();
        public IActiveSessions ActiveSessions { get; }
        public string Username => ActiveUser?.LoginName;
        public IPictures Pictures => throw new NotImplementedException();
        public IUser ActiveUser { get; }
        public IGroups Groups => new Groups(Application, this, _userDbRepository);
        public IUsers Users => new Users(Application, this, _userDbRepository, _customObjectRepository);
        public IScheduledTasks ScheduledTasks => throw new NotImplementedException();

        public IQueryResult ExecuteSqlRequest(string sqlCommand, params object[] parameters)
        {
            throw new NotImplementedException();
        }

        public ICustomObjects GetDeletedRequests()
        {
            throw new NotImplementedException();
        }

        public IGroup GetGroupByUniqueId(int id)
        {
            return _userDbRepository.GetGroup(id, this);
        }

        public ICustomObject GetRequestByUniqueId(long id)
        {
            return _customObjectRepository.GetById(id);
        }

        public ICustomFolder GetRequestFolderByPath(string path)
        {
            throw new NotImplementedException();
        }

        public ICustomFolder GetRequestFolderByUniqueId(int id)
        {
            throw new NotImplementedException();
        }

        public IScript GetServerScript(string name)
        {
            throw new NotImplementedException();
        }

        public IState GetStateByUniqueId(int id)
        {
            throw new NotImplementedException();
        }

        public string GetSystemParameter(string table, string name)
        {
            throw new NotImplementedException();
        }

        public IUser GetUserByUniqueId(int id)
        {
            return _userDbRepository.GetUser(id, this);
        }

        public IUserFieldDefinition GetUserFieldDefinitionByUniqueId(int id)
        {
            throw new NotImplementedException();
        }

        public IView GetViewByUniqueId(int id)
        {
            throw new NotImplementedException();
        }

        public void LogMessage(string msg)
        {

        }

        public void Logoff()
        {
            if (_closed) return;
            _logoff?.Invoke();
            _closed = true;
        }

        private IAdministrationSession Administration => !_closed ? _administration ?? throw new NotSupportedException() : throw new InvalidOperationException("Сессия закрыта.");
        public Task<AdministrationDataContract> GetAdministrationAsync(CancellationToken token = default) => Administration.GetAdministrationAsync(token);
        public Task<AccountDataContract> CreateAccountAsync(CreateAccountRequest request, CancellationToken token = default) => Administration.CreateAccountAsync(request, token);
        public Task<FolderDataContract> CreateFolderAsync(CreateFolderRequest request, CancellationToken token = default) => Administration.CreateFolderAsync(request, token);

        public void NotifyUser(object reciever, string message, ICustomObject linkedRequest)
        {
            throw new NotImplementedException();
        }
    }
}
