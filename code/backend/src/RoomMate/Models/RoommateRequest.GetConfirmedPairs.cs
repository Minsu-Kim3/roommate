using Microsoft.EntityFrameworkCore;
using RoomMate.Data;
namespace RoomMate.Models;

public partial class RoommateRequest
{
    // Returns every accepted request (confirmed roommate pair) for the admin view (FR-10)
    public static List<RoommateRequest> GetConfirmedPairs(RoomMateDbContext db)
    {
        return db.RoommateRequests
            .Include(r => r.Sender)
            .Include(r => r.Receiver)
            .Where(r => r.Status == RequestStatus.Accepted)
            .OrderBy(r => r.RequestId)
            .ToList();
    }
}
