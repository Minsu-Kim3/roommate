using System.ComponentModel.DataAnnotations;

namespace RoomMate.Models;

public class User
{
    [Key]
    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    [Required]
    public string Email { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";

    // One user can have one profile
    public Profile? Profile { get; set; }
}