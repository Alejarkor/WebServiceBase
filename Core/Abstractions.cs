namespace WebServiceBase.Core;

public interface IClock
{
    DateTime UtcNow { get; }
}

public class Abstractions : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}

public record Item
{
    public string Name { get; init; } = "";
    public int Value { get; init; }
    public DateTime UpdatedAtUtc { get; init; }
}

public record ItemDto(string Name, int Value);

public interface IItemStore
{
    Task<Item> UpsertAsync(string id, Item item);
    Task<bool> DeleteAsync(string id);
}
