namespace LibraryManagementSystem;

public class Member
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";

    public override string ToString() => $"#{Id,-3} {Name,-25} {Email}";
}
