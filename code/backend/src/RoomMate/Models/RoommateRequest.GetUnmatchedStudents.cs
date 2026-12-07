using RoomMate.Data;
namespace RoomMate.Models;

public partial class RoommateRequest
{
    // Students with a profile who are not in a confirmed pair yet (FR-10 admin view)
    // The admin account has no profile, so it is never listed
    public static List<User> GetUnmatchedStudents(RoomMateDbContext db)
    {
        //everyone who is already in an accepted request
        var pairedIds = db.RoommateRequests
            .Where(r => r.Status == RequestStatus.Accepted)
            .Select(r => r.SenderId)
            .Union(db.RoommateRequests
                .Where(r => r.Status == RequestStatus.Accepted)
                .Select(r => r.ReceiverId))
            .ToList();

        return db.Users
            .Where(u => u.Profile != null && !pairedIds.Contains(u.UserId))
            .OrderBy(u => u.Name)
            .ThenBy(u => u.UserId)
            .ToList();
    }
}
