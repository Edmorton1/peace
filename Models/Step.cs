namespace App.Models;

public class Step(string description, DateTime? deadline)
{
    public string Description { get; set; } = description;
    public DateTime? Deadline { get; set; } = deadline;
}
