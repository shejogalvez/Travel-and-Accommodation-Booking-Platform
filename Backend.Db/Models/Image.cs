namespace Backend.Db.Models;

public class Image<T> : BaseEntity where T : BaseEntity
{
    public required string Url { get; set; }

    public int SizeKB { get; set; }

    public string? Format { get; set; }

    int OwnerId { get; set; }
    T Owner { get; set; } = null!;
}