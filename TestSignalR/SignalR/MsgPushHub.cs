using Microsoft.AspNetCore.SignalR;

namespace TestSignalR.SignalR
{
    public class MsgPushHub : Hub<IPushMessageHubAsync>
    {
        public async Task SendMessage(string message)
        {
            await Clients.All.ReceiveMessage(message);
        }
    }
}