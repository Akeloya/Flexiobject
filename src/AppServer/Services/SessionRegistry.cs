using System.Collections.Concurrent;
using System.Security.Cryptography;
using FlexiObject.Core.Exceptions;

namespace FlexiObject.AppServer.Services;

public sealed class SessionRegistry
{
    private readonly ConcurrentDictionary<string, int> sessions = new();
    public string Open(int userId)
    {
        var token = System.Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        sessions[token] = userId;
        return token;
    }
    public int GetUser(string authorization)
    {
        if (authorization == null || !authorization.StartsWith("Bearer ", System.StringComparison.Ordinal) ||
            !sessions.TryGetValue(authorization.Substring(7), out var user)) throw new UnauthorizedException();
        return user;
    }
    public void Close(string authorization)
    {
        GetUser(authorization);
        sessions.TryRemove(authorization.Substring(7), out _);
    }
}
