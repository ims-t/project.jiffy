namespace Zeiterfassungssoftware.Data.Jiffy.Models;

public partial class Entry
{
    public Guid Id { get; set; }

    public DateTime Start { get; set; }
    public DateTime? End { get; set; }

    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;

    public Guid? RequiredTimeId { get; set; }
    public virtual RequiredTime RequiredTime { get; set; } = null!;
    public string Justification { get; set; } = string.Empty;
    public DateTime? EditedAt { get; set; }
    public string? EditedBy { get; set; }
    public Guid? ShouldTimeId { get; set; }
    public virtual ShouldTime ShouldTime { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public virtual ApplicationUser User { get; set; } = null!;


    public override bool Equals(object? obj)
    {
        if (obj is not Entry other)
            return false;

        return this.Id == other.Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
