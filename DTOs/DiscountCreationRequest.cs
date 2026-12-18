using System.ComponentModel.DataAnnotations;

namespace SupermarketSystem.DTOs;

public record DiscountCreationRequest(
    [Range(0, 100)] decimal Amount,
    DateTime EndDate,
    [MinLength(1)] IReadOnlyList<int> Items)
{
    public DateTime EndDate { get; init; } = EndDate.Date >= DateTime.Today
        ? EndDate
        : throw new ArgumentException("End date cannot be in the past.");
}
