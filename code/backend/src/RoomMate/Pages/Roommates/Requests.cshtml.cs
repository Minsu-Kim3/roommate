using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RoomMate.Data;
using RoomMate.Models;

namespace RoomMate.Pages.Roommates;

[Authorize]
public class RequestsModel : PageModel
{
    private readonly RoomMateDbContext _db;

    public RequestsModel(RoomMateDbContext db)
    {
        _db = db;
    }

    public List<RoommateRequest> ReceivedRequests { get; set; } = new();

    public List<RoommateRequest> SentRequests { get; set; } = new();

    public RoomMate.Models.User? ConfirmedRoommate { get; set; }

    [TempData]
    public string? RequestMessage { get; set; }

    public IActionResult OnGet()
    {
        // Get the logged-in user's ID
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int userId))
        {
            return Challenge();
        }

        // Get received requests
        ReceivedRequests = _db.RoommateRequests
            .Include(r => r.Sender)
            .Where(r => r.ReceiverId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();

        // Get sent requests
        SentRequests = _db.RoommateRequests
            .Include(r => r.Receiver)
            .Where(r => r.SenderId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();

        // Get the confirmed roommate
        ConfirmedRoommate = RoommateRequest.GetConfirmedRoommate(_db, userId);

        return Page();
    }

    public IActionResult OnPostAccept(int requestId)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int receiverId))
        {
            return Challenge();
        }

        bool success = RoommateRequest.AcceptRequest(
            _db, requestId, receiverId);

        RequestMessage = success
            ? "Roommate request accepted."
            : "Unable to accept roommate request.";

        return RedirectToPage();
    }

    public IActionResult OnPostDecline(int requestId)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int receiverId))
        {
            return Challenge();
        }

        bool success = RoommateRequest.DeclineRequest(
            _db, requestId, receiverId);

        RequestMessage = success
            ? "Roommate request declined."
            : "Unable to decline roommate request.";

        return RedirectToPage();
    }
}