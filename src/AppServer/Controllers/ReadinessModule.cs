using System.Threading.Tasks;
using EmbedIO;
using FlexiObject.AppServer.Services;

namespace FlexiObject.AppServer.Controllers
{
    internal sealed class ReadinessModule : WebModuleBase
    {
        private readonly DatabaseStartup _startup;

        public ReadinessModule(DatabaseStartup startup) : base("/") => _startup = startup;
        public override bool IsFinalHandler => false;

        protected override Task OnRequestAsync(IHttpContext context)
        {
            var status = _startup.Status;
            if (status.IsReady || (context.Request.HttpVerb == HttpVerbs.Get &&
                context.RequestedPath is "/ping" or "/ready"))
                return Task.CompletedTask;

            context.Response.StatusCode = 503;
            context.SetHandled();
            return context.SendDataAsync(status);
        }
    }
}
