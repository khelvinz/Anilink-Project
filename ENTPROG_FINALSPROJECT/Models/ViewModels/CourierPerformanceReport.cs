namespace AniLink.Models.ViewModels
{
    public class CourierPerformanceReport
    {
        public int CourierId { get; set; }
        public string CourierName { get; set; }
        public int DeliveryCount { get; set; }
        public double AverageDeliveryHours { get; set; }
        public double FastestDelivery { get; set; }
        public double SlowestDelivery { get; set; }
    }
}
