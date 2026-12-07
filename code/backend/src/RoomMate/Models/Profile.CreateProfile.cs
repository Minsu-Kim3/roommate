using System.ComponentModel.DataAnnotations;
using RoomMate.Data;

namespace RoomMate.Models;

public partial class Profile
{
    public static Profile CreateProfile(
        RoomMateDbContext db,
        int userId,
        int sleepSchedule,
        int cleanliness,
        int noiseTolerance,
        bool? isSmoker,
        bool okWithSmoker = false,
        int? socialInteraction = null)
    {
        Profile profile = new Profile
        {
            UserId = userId,
            SleepSchedule = sleepSchedule,
            Cleanliness = cleanliness,
            NoiseTolerance = noiseTolerance,
            IsSmoker = isSmoker,
            OkWithSmoker = okWithSmoker,
            SocialInteraction = socialInteraction
        };

        // Validate ratings and required selections
        Validator.ValidateObject(
            profile,
            new ValidationContext(profile),
            validateAllProperties: true);

        // Save profile to SQLite
        db.Profiles.Add(profile);
        db.SaveChanges();

        return profile;
    }
}
