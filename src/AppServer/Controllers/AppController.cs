using EmbedIO.Routing;
using EmbedIO.WebApi;

using FlexiObject.Core.Exceptions;
using FlexiObject.Core.Repository.Database;
using FlexiObject.Core.Transport.DataContracts;

using System.Threading.Tasks;
using System;
using EmbedIO;
using FlexiObject.DbProvider;
using FlexiObject.DbProvider.Administration;
using FlexiObject.AppServer.Services;

namespace FlexiObject.AppServer.Controllers
{
    internal class AppController : WebApiController
    {
        private readonly IAppDbContextFactory _factory;
        private readonly SessionRegistry _sessions;
        public AppController(IAppDbContextFactory factory, SessionRegistry sessions)
        {
            _factory = factory;
            _sessions = sessions;
        }
        [Route(HttpVerbs.Post, "/OpenSession")]
        public Task OpenSession([JsonData] LoginRequest request) => Handle(async () =>
        {
            if (request == null) throw new ArgumentException("Укажите логин и пароль.");
            var user = await ApplicationAdministration.AuthenticateAsync(_factory, request.Username, request.Password, HttpContext.CancellationToken);
            return new SessionDataContract { Token = _sessions.Open(user.Id), User = ApplicationAdministration.Contract(user) };
        });

        [Route(HttpVerbs.Post, "/CloseSession")]
        public Task CloseSession() => Handle(() => { _sessions.Close(HttpContext.Request.Headers["Authorization"]); return Task.FromResult(true); });

        private ApplicationAdministration Administration => new(_factory, _sessions.GetUser(HttpContext.Request.Headers["Authorization"]));

        [Route(HttpVerbs.Get, "/administration")]
        public Task GetAdministration() => Handle(() => Administration.GetAdministrationAsync(HttpContext.CancellationToken));

        [Route(HttpVerbs.Post, "/accounts")]
        public Task CreateAccount([JsonData] CreateAccountRequest request) => Handle(() => Administration.CreateAccountAsync(request, HttpContext.CancellationToken));

        [Route(HttpVerbs.Post, "/folders")]
        public Task CreateFolder([JsonData] CreateFolderRequest request) => Handle(() => Administration.CreateFolderAsync(request, HttpContext.CancellationToken));

        private async Task Handle<T>(Func<Task<T>> operation)
        {
            object response;
            try { response = await operation(); }
            catch (UnauthorizedException) { HttpContext.Response.StatusCode = 401; response = new { Message = "Неверные учётные данные или недостаточно прав." }; }
            catch (ArgumentException ex) { HttpContext.Response.StatusCode = 400; response = new { Message = ex.Message }; }

            HttpContext.SetHandled();
            await HttpContext.SendDataAsync(response);
        }
    }
}
