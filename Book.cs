using System.Text.Json.Serialization;

namespace LibraryManagementSystem;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Isbn { get; set; } = "";
    public int? BorrowedByMemberId { get; set; }
    public DateTime? DueDate { get; set; }

    [JsonIgnore]
    public bool IsAvailable => BorrowedByMemberId is null;

    public bool IsOverdue(DateTime today) => DueDate is not null && DueDate.Value.Date < today.Date;

    public override string ToString() =>
        $"#{Id,-3} {Title,-30} {Author,-20} {(IsAvailable ? "Available" : $"Due {DueDate:yyyy-MM-dd}")}";
}
