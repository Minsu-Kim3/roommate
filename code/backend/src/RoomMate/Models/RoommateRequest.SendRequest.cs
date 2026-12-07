using RoomMate.Data;
namespace RoomMate.Models;

public partial class RoommateRequest
{
    public static bool SendRequest(
        RoomMateDbContext db,
        int senderId,
        int receiverId)
    {
        // Prevent requests to yourself
        if (senderId == receiverId)
        {
            return false;
        }

        // Check if both users have profiles
        bool senderExists = db.Profiles
            .Any(p => p.UserId == senderId);

        bool receiverExists = db.Profiles
            .Any(p => p.UserId == receiverId);

        if (!senderExists || !receiverExists)
        {
            return false;
        }

        // Check if either user already has a roommate
        bool alreadyPaired = db.RoommateRequests.Any(r =>
            r.Status == RequestStatus.Accepted &&
            (r.SenderId == senderId ||
             r.ReceiverId == senderId ||
             r.SenderId == receiverId ||
             r.ReceiverId == receiverId));

        if (alreadyPaired)
        {
            return false;
        }

        // Prevent duplicate pending requests
        bool requestExists = db.RoommateRequests.Any(r =>
            r.Status == RequestStatus.Pending &&
            ((r.SenderId == senderId &&
              r.ReceiverId == receiverId) ||
             (r.SenderId == receiverId &&
              r.ReceiverId == senderId)));

        if (requestExists)
        {
            return false;
        }

        // Create a new roommate request
        var request = new RoommateRequest
        {
            SenderId = senderId,
            ReceiverId = receiverId,
            Status = RequestStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        // Save the request to the database
        db.RoommateRequests.Add(request);
        db.SaveChanges();

        return true;
    }
}