namespace WordpressHostingService.Core.Interfaces
{
    public interface IWordpressService
    {
        Task<WordpressInstance> CreateInstanceAsync(WordpressInstance instance);
        Task<WordpressInstance> GetInstanceAsync(string instanceId);
        Task<IEnumerable<WordpressInstance>> GetAllInstancesAsync();
        Task<bool> DeleteInstanceAsync(string instanceId);
        Task<bool> UpdateInstanceAsync(WordpressInstance instance);
        Task<bool> StartInstanceAsync(string instanceId);
        Task<bool> StopInstanceAsync(string instanceId);
    }
}