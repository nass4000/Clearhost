namespace WordpressHostingService.Core.Interfaces
{
    public interface IDatabaseService
    {
        void Connect();
        void Disconnect();
        void ExecuteCommand(string command);
        T ExecuteQuery<T>(string query);
    }
}