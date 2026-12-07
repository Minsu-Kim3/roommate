using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RoomMate.Data;
using RoomMate.Models;
using Xunit;

namespace RoomMate.Tests;

// Sprint 3: request notifications (FR-07) and housing admin view of confirmed pairs (FR-10)
public class RequestAdminTests
{
    private static RoomMateDbContext CreateDatabase(SqliteConnection connection){
        connection.Open();
        var options = new DbContextOptionsBuilder<RoomMateDbContext>().UseSqlite(connection).Options;
        var db = new RoomMateDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }

    private static void AddUser(RoomMateDbContext db, int id){
        db.Users.Add(new User
        {
            UserId = id,
            Name = $"Student {id}",
            Email = $"student{id}@wsu.edu",
            Password = "test-only-placeholder"
        });
        db.SaveChanges();
    }

    private static void AddRequest(RoomMateDbContext db, int sender, int receiver, RequestStatus status){
        db.RoommateRequests.Add(new RoommateRequest
        {
            SenderId = sender,
            ReceiverId = receiver,
            Status = status
        });
        db.SaveChanges();
    }

    [Fact]
    public void OnlyAcceptedRequestsAreConfirmedPairs(){
        using var connection = new SqliteConnection("DataSource=:memory:");
        using var db = CreateDatabase(connection);
        for (int i = 1; i <= 6; i++) AddUser(db, i);

        AddRequest(db, 1, 2, RequestStatus.Accepted);
        AddRequest(db, 3, 4, RequestStatus.Pending);
        AddRequest(db, 5, 6, RequestStatus.Declined);

        var pairs = RoommateRequest.GetConfirmedPairs(db);

        Assert.Single(pairs);
        Assert.Equal("student1@wsu.edu", pairs[0].Sender!.Email);
        Assert.Equal("student2@wsu.edu", pairs[0].Receiver!.Email);
    }

    [Fact]
    public void NoAcceptedRequests_EmptyList(){
        using var connection = new SqliteConnection("DataSource=:memory:");
        using var db = CreateDatabase(connection);
        AddUser(db, 1);
        AddUser(db, 2);
        AddRequest(db, 1, 2, RequestStatus.Pending);

        Assert.Empty(RoommateRequest.GetConfirmedPairs(db));
    }

    [Fact]
    public void AdminSeed_CreatesAdminOnce(){
        using var connection = new SqliteConnection("DataSource=:memory:");
        using var db = CreateDatabase(connection);

        AdminSeed.AddAdmin(db);
        AdminSeed.AddAdmin(db);

        Assert.Equal(1, db.Users.Count(u => u.Email == AdminSeed.AdminEmail));
    }

    [Fact]
    public void CountPendingReceived_OnlyCountsPendingForReceiver(){
        using var connection = new SqliteConnection("DataSource=:memory:");
        using var db = CreateDatabase(connection);
        for (int i = 1; i <= 4; i++) AddUser(db, i);

        AddRequest(db, 2, 1, RequestStatus.Pending);
        AddRequest(db, 3, 1, RequestStatus.Pending);
        AddRequest(db, 4, 1, RequestStatus.Declined);
        AddRequest(db, 1, 2, RequestStatus.Pending);

        Assert.Equal(2, RoommateRequest.CountPendingReceived(db, 1));
        Assert.Equal(1, RoommateRequest.CountPendingReceived(db, 2));
        Assert.Equal(0, RoommateRequest.CountPendingReceived(db, 3));
    }
}
