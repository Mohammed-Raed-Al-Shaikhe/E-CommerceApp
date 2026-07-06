namespace ECommerce.Domain.DTOs.Requests.Order;
public class AddReviewRequest { public int OrderId { get; set; } public int ProductId { get; set; } public int Rating { get; set; } public string? Feedback { get; set; } }
