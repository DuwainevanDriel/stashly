namespace Stashly.Api.Dtos;

public record CategoryResponse(Guid Id, string Name, string Color, bool Invest, decimal? BudgetAmount);
public record CreateCategoryRequest(string Name, string Color, bool Invest);
public record UpdateCategoryRequest(string Name, string Color, bool Invest, decimal? BudgetAmount);
public record CategoryUsageResponse(int TransactionCount);
