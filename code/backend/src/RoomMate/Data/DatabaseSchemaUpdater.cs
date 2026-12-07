using Microsoft.EntityFrameworkCore;
namespace RoomMate.Data;

public static class DatabaseSchemaUpdater
{
    public static void UpdateSchema(RoomMateDbContext db)
    {
        db.Database.OpenConnection();

        try
        {
            using var transaction = db.Database.BeginTransaction();

            // Add Name column if it does not exist
            if (!HasNameColumn(db))
            {
                db.Database.ExecuteSqlRaw(
                    "ALTER TABLE Users ADD COLUMN Name TEXT NOT NULL DEFAULT ''");
            }

            // Set a default name for existing users
            db.Database.ExecuteSqlRaw(@"
                UPDATE Users
                SET Name = substr(Email, 1, instr(Email, '@') - 1)
                WHERE trim(Name) = ''
                AND instr(Email, '@') > 1
            ");

            // Create roommate requests table if it does not exist
            db.Database.ExecuteSqlRaw(@"
                CREATE TABLE IF NOT EXISTS RoommateRequests (
                    RequestId INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    SenderId INTEGER NOT NULL,
                    ReceiverId INTEGER NOT NULL,
                    Status INTEGER NOT NULL,
                    CreatedAt TEXT NOT NULL,
                    FOREIGN KEY (SenderId)
                        REFERENCES Users (UserId) ON DELETE RESTRICT,
                    FOREIGN KEY (ReceiverId)
                        REFERENCES Users (UserId) ON DELETE RESTRICT
                )
            ");

            // Add SocialInteraction column to existing profile tables
            if (!HasColumn(db, "Profiles", "SocialInteraction"))
            {
                db.Database.ExecuteSqlRaw(
                    "ALTER TABLE Profiles ADD COLUMN SocialInteraction INTEGER NULL");
            }

            // Create indexes for roommate requests
            db.Database.ExecuteSqlRaw(@"
                CREATE INDEX IF NOT EXISTS IX_RoommateRequests_SenderId
                ON RoommateRequests (SenderId)
            ");

            db.Database.ExecuteSqlRaw(@"
                CREATE INDEX IF NOT EXISTS IX_RoommateRequests_ReceiverId
                ON RoommateRequests (ReceiverId)
            ");

            transaction.Commit();
        }
        finally
        {
            db.Database.CloseConnection();
        }
    }

    private static bool HasNameColumn(RoomMateDbContext db)
    {
        using var command = db.Database.GetDbConnection().CreateCommand();

        command.Transaction =
            Microsoft.EntityFrameworkCore.Storage
                .DbContextTransactionExtensions.GetDbTransaction(
                    db.Database.CurrentTransaction!);

        command.CommandText = "PRAGMA table_info(Users)";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            if (reader.GetString(1).Equals(
                "Name", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasColumn(RoomMateDbContext db, string table, string column)
    {
        using var command = db.Database.GetDbConnection().CreateCommand();

        command.Transaction =
            Microsoft.EntityFrameworkCore.Storage
                .DbContextTransactionExtensions.GetDbTransaction(
                    db.Database.CurrentTransaction!);

        command.CommandText = $"PRAGMA table_info({table})";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            if (reader.GetString(1).Equals(
                column, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
