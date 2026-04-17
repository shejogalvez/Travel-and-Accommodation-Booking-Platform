namespace Backend.Db.Models;

public class Image<T> : BaseEntity where T : BaseEntity
{
    public string Url { get; set; } = null!;

    public int SizeKB { get; set; }

    public string Format { get; set; } = null!;

    int OwnerId { get; set; }
    T Owner { get; set; } = null!;
}