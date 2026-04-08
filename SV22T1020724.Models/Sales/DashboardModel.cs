using SV22T1020724.Models.Sales;

namespace SV22T1020724.Models
{
    public class DashboardModel
    {
        public int TotalProducts { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalOrders { get; set; }
        public int TotalPendingOrders { get; set; }
        public List<OrderViewInfo> PendingOrders { get; set; } = new List<OrderViewInfo>();
    }
}