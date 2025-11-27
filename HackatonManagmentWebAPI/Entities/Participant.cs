using System.ComponentModel.DataAnnotations;

namespace HackatonManagmentWebAPI.Entities;

public class Participant
{
    public long Id { get; set; }

    [MaxLength(50)] public string FullName { get; set; }

    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Password { get; set; }
    public DateTime CreatedAt { get; set; }

    public long GroupId { get; set; }
    public Group? Group { get; set; }
}