using CrmMetal.Services;

namespace CrmMetal.Tests;

public class PasswordHasherTests
{
    [Fact]
    public void Same_password_matches_stored_hash()
    {
        var hash = PasswordHasher.Hash("admin123");
        Assert.True(PasswordHasher.Verify("admin123", hash));
    }

    [Fact]
    public void Different_password_does_not_match()
    {
        var hash = PasswordHasher.Hash("admin123");
        Assert.False(PasswordHasher.Verify("other", hash));
    }
}
