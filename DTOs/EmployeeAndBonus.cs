using SupermarketSystem.Entities;

namespace SupermarketSystem.DTOs;

public record EmployeeAndBonus(
    Employee Employee,
    Bonus Bonus
);