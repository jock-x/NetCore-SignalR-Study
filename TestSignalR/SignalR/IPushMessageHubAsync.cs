namespace TestSignalR.SignalR
{
    public interface IPushMessageHubAsync
    {
        Task ReceiveMessage(string message);
    }
}