using System.ComponentModel.DataAnnotations;
namespace RoomMate.Models;

public enum RequestStatus
{
    Pending,
    Accepted,
    Declined,
    Cancelled
}

public partial class RoommateRequest
{
    [Key]
    public int RequestId { get; set; }

    public int SenderId { get; set; }

    public int ReceiverId { get; set; }

    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? Sender { get; set; }

    public User? Receiver { get; set; }
}