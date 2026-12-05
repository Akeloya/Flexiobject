using FlexiObject.API.Model;
using FlexiObject.Core.Config;
using FlexiObject.Core.Interfaces;
using FlexiObject.Core.Repository;
using FlexiObject.Core.Utilities;
using FlexiObject.DbProvider;
using FlexiObject.DbProvider.Administration;

namespace FlexiObject.AppServer.Repositories;

[Repository(typeof(ISessionRepository), typeof(ServerSessionRepository), true)]
internal sealed class ServerSessionRepository(IContainer container, IAppDbContextFactory factory) : ISessionRepository
{
    public ISession CreateSession(string host, int port)
    {
        var user = TaskHelper.RunSync(() => ApplicationAdministration.AuthenticateLocalWindowsAsync(factory));
        return new Session((Application)container.Get<IApplication>(), ApplicationAdministration.Contract(user), new ApplicationAdministration(factory, user.Id));
    }
    public ISession CreateSession(string host, int port, string username, string password)
    {
        var user = TaskHelper.RunSync(() => ApplicationAdministration.AuthenticateAsync(factory, username, password));
        return new Session((Application)container.Get<IApplication>(), ApplicationAdministration.Contract(user), new ApplicationAdministration(factory, user.Id));
    }
    public void LogOff(ISession session) => session.Logoff();
}
