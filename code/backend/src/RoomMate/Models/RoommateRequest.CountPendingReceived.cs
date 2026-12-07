using RoomMate.Data;
namespace RoomMate.Models;

public partial class RoommateRequest
{
    // Number of pending requests this user has received, shown in the navbar (FR-07)
    public static int CountPendingReceived(RoomMateDbContext db, int userId)
    {
        return db.RoommateRequests.Count(r =>
            r.ReceiverId == userId &&
            r.Status == RequestStatus.Pending);
    }
}
