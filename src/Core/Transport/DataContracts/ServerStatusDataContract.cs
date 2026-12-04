using System;

namespace FlexiObject.Core.Transport.DataContracts
{
    public sealed class ServerStatusDataContract
    {
        public string ServerState { get; init; }
        public string DatabaseState { get; init; }
        public bool IsReady => ServerState == "Ready";
        public DateTime? LastCheckedAtUtc { get; init; }
        public DateTime? LastSuccessfulCheckAtUtc { get; init; }
        public string ErrorCode { get; init; }
    }
}
