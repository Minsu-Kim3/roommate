using RoomMate.Data;
namespace RoomMate.Models;

public partial class RoommateRequest
{
    public static bool AcceptRequest(
        RoomMateDbContext db,
        int requestId,
        int receiverId)
    {
        // Find the pending request
        var request = db.RoommateRequests.FirstOrDefault(r =>
            r.RequestId == requestId &&
            r.ReceiverId == receiverId &&
            r.Status == RequestStatus.Pending);

        if (request == null)
        {
            return false;
        }

        // Check if either user already has a roommate
        bool alreadyPaired = db.RoommateRequests.Any(r =>
            r.Status == RequestStatus.Accepted &&
            (r.SenderId == request.SenderId ||
             r.ReceiverId == request.SenderId ||
             r.SenderId == request.ReceiverId ||
             r.ReceiverId == request.ReceiverId));

        if (alreadyPaired)
        {
            return false;
        }

        // Accept the request
        request.Status = RequestStatus.Accepted;

        // Find other pending requests involving either user
        var otherRequests = db.RoommateRequests
            .Where(r =>
                r.RequestId != requestId &&
                r.Status == RequestStatus.Pending &&
                (r.SenderId == request.SenderId ||
                r.ReceiverId == request.SenderId ||
                r.SenderId == request.ReceiverId ||
                r.ReceiverId == request.ReceiverId))
            .ToList();

        // Cancel other pending requests
        foreach (var otherRequest in otherRequests)
        {
            otherRequest.Status = RequestStatus.Cancelled;
        }

        // Save all changes
        db.SaveChanges();

        return true;
    }

    public static bool DeclineRequest(
        RoomMateDbContext db,
        int requestId,
        int receiverId)
    {
        // Find the pending request
        var request = db.RoommateRequests.FirstOrDefault(r =>
            r.RequestId == requestId &&
            r.ReceiverId == receiverId &&
            r.Status == RequestStatus.Pending);

        if (request == null)
        {
            return false;
        }

        // Decline the request
        request.Status = RequestStatus.Declined;
        db.SaveChanges();

        return true;
    }
}