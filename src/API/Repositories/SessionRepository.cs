using System;
using System.Threading;
using FlexiObject.API.Model;
using FlexiObject.API.Transport;
using FlexiObject.Core.Config;
using FlexiObject.Core.Interfaces;
using FlexiObject.Core.Repository;
using FlexiObject.Core.Transport.DataContracts;
using FlexiObject.Core.Utilities;

namespace FlexiObject.API.Repositories;

[Repository(typeof(ISessionRepository), typeof(ClientSessionRepository))]
internal sealed class ClientSessionRepository(IContainer container) : ISessionRepository, IDisposable
{
    private Client client;
    public ISession CreateSession(string host, int port) => throw new Core.Exceptions.UnauthorizedException();
    public ISession CreateSession(string host, int port, string username, string password)
    {
        Dispose();
        client = container.Get<Client>();
        try
        {
            return TaskHelper.RunSync(async () =>
            {
                await client.Open(host, port).ConfigureAwait(false);
                var result = await client.PostDataAsync<SessionDataContract>("/api/OpenSession", new LoginRequest { Username = username, Password = password }, CancellationToken.None).ConfigureAwait(false);
                client.Authenticate(result.Token);
                var transport = client;
                return (ISession)new Session((Application)container.Get<IApplication>(), result.User, new RemoteAdministration(transport),
                    () => { TaskHelper.RunSync(() => transport.PostDataAsync<bool>("/api/CloseSession", new { }, CancellationToken.None)); transport.Dispose(); });
            });
        }
        catch { Dispose(); throw; }
    }
    public void LogOff(ISession session) => session.Logoff();
    public void Dispose() { client?.Dispose(); client = null; }
}
