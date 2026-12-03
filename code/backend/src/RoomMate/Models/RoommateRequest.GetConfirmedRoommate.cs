using RoomMate.Data;
using Microsoft.EntityFrameworkCore;
namespace RoomMate.Models;

public partial class RoommateRequest
{
    public static User? GetConfirmedRoommate(
        RoomMateDbContext db,
        int userId)
    {
        // Find an accepted roommate request
        var request = db.RoommateRequests
            .Include(r => r.Sender)
            .Include(r => r.Receiver)
            .FirstOrDefault(r =>
                r.Status == RequestStatus.Accepted &&
                (r.SenderId == userId ||
                 r.ReceiverId == userId));

        // No confirmed roommate
        if (request == null)
        {
            return null;
        }

        // Return the other user
        if (request.SenderId == userId)
        {
            return request.Receiver;
        }

        return request.Sender;
    }
}