using RoomMate.Models;
using Xunit;
namespace RoomMate.Tests;

// Sprint 3: social interaction preference in the compatibility score
public class PreferenceTests{
    private static Profile Make(int sleep, int clean, int noise, int? social){
        Profile p = new Profile();
        p.SleepSchedule = sleep;
        p.Cleanliness = clean;
        p.NoiseTolerance = noise;
        p.IsSmoker = false;
        p.OkWithSmoker = false;
        p.SocialInteraction = social;
        return p;
    }

    [Fact]
    public void SameSocial_Score100(){
        double score = Make(3, 3, 3, 4).CalculateCompatibility(Make(3, 3, 3, 4));
        Assert.Equal(100.0, score, 2);
    }

    [Fact]
    public void OppositeSocial_LowersScore(){
        // 1.0 + 1.0 + 1.0 + 0.0 = 3 / 4 = 75
        double score = Make(3, 3, 3, 1).CalculateCompatibility(Make(3, 3, 3, 5));
        Assert.Equal(75.0, score, 2);
    }

    [Fact]
    public void OneSkippedSocial_IgnoredInScore(){
        // social not counted, so it is the same as the 3 category score
        double score = Make(3, 2, 4, null).CalculateCompatibility(Make(3, 4, 5, 5));
        Assert.Equal(75.0, score, 2);
    }

    [Fact]
    public void BothSkippedSocial_StillComplete(){
        Assert.True(Make(3, 3, 3, null).IsComplete());
    }

    [Fact]
    public void SocialOutOfRange_NotComplete(){
        Assert.False(Make(3, 3, 3, 6).IsComplete());
    }
}
