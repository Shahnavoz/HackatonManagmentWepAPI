namespace HackatonManagmentWebAPI.Entities;

public class Group
{
    public long Id { get; set; }
    public string GroupNick { get; set; }
    public bool NeededMember { get; set; }
    public string TeamSlogan { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Participant>? Participants { get; set; }
}