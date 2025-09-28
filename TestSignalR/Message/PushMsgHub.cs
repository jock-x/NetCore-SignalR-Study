using Microsoft.AspNetCore.SignalR;

namespace TestSignalR.Message
{
    public class PushMsgHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            // 调用所有客户端的 ReceiveMessage 方法
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}