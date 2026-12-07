// Lets the housing administrator view all confirmed roommate pairs (FR-10).
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RoomMate.Data;
using RoomMate.Models;

namespace RoomMate.Pages.Admin;

[Authorize(Roles = "Admin")]
public class PairsModel : PageModel
{
    private readonly RoomMateDbContext _db;

    public PairsModel(RoomMateDbContext db)
    {
        _db = db;
    }

    public List<RoommateRequest> Pairs { get; set; } = new();

    public List<User> UnmatchedStudents { get; set; } = new();

    public void OnGet()
    {
        Pairs = RoommateRequest.GetConfirmedPairs(_db);
        UnmatchedStudents = RoommateRequest.GetUnmatchedStudents(_db);
    }
}
