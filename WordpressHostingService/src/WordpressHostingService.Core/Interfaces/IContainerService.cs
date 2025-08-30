namespace WordpressHostingService.Core.Interfaces
{
    public interface IContainerService
    {
        void CreateContainer(string instanceId, string imageName);
        void StartContainer(string instanceId);
        void StopContainer(string instanceId);
        void RemoveContainer(string instanceId);
        string GetContainerStatus(string instanceId);
    }
}