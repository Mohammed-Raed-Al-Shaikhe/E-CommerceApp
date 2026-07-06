namespace ECommerce.Domain.DTOs.Responses;
public class SalesDashboardResponse { public List<DailySalesPoint> DailySales { get; set; } = []; public List<MonthlySalesPoint> MonthlySales { get; set; } = []; public List<DailyOrdersPoint> DailyOrders { get; set; } = []; public List<MonthlyOrdersPoint> MonthlyOrders { get; set; } = []; public List<ActiveOrderStatusPoint> ActiveOrders { get; set; } = []; }
public class DailySalesPoint { public string Day { get; set; } = ""; public decimal Total { get; set; } }
public class MonthlySalesPoint { public string Month { get; set; } = ""; public decimal Total { get; set; } }
public class DailyOrdersPoint { public string Day { get; set; } = ""; public int Count { get; set; } }
public class MonthlyOrdersPoint { public string Month { get; set; } = ""; public int Count { get; set; } }
public class ActiveOrderStatusPoint { public string Status { get; set; } = ""; public int Count { get; set; } public double Percentage { get; set; } }
public class ProductsDashboardResponse { public List<TopProductPoint> TopProducts { get; set; } = []; public List<TopCategoryPoint> TopCategories { get; set; } = []; public List<TopProductPoint> TrendingProducts { get; set; } = []; public List<ProductSalesPoint> ProductSales { get; set; } = []; }
public class TopProductPoint { public string ProductName { get; set; } = ""; public int TotalQuantity { get; set; } }
public class TopCategoryPoint { public string CategoryName { get; set; } = ""; public int TotalQuantity { get; set; } }
public class ProductSalesPoint { public string Day { get; set; } = ""; public int Quantity { get; set; } }
