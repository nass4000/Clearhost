public class HostingPlan
{
    public int PlanId { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; }
    public int StorageLimit { get; set; } // in GB
    public int BandwidthLimit { get; set; } // in GB
    public bool IsActive { get; set; }
}