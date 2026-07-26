namespace Stashly.Core.Entities;

public class Category
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Color { get; set; } = default!;
    public bool Invest { get; set; }
}
