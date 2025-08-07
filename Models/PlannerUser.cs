using Microsoft.AspNetCore.Identity;

public class PlannerUser : IdentityUser
{
    //Add any customer user fields here later
}

//Models/TaskItem.cs
public class TaskItem
{
    public int Id { get; set; }
    public String Title { get; set; }
    public bool IsComplete { get; set; }
    public DateTime Date { get; set; }
    public string UserId { get; set; }
    public PlannerUser User { get; set; }
}

//Models/JournalEntry.cs
public class JournalEntry
{
    public int Id { get; set; }
    public string Content { get; set; }
    public DateTime Date { get; set; }
    public string UserId { get; set; }
    public PlannerUser User { get; set; }
}