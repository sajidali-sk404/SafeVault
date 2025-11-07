// Tests/AuthTests.cs
using NUnit.Framework;

[TestFixture]
public class AuthTests
{
    private AuthService _authService;

    [SetUp]
    public void Setup()
    {
        var repo = new UserRepository("SafeVaultDb");
        _authService = new AuthService(repo);
    }

    [Test]
    public void TestInvalidLogin()
    {
        bool result = _authService.Login("nonexistent", "wrongpassword");
        Assert.That(result, Is.False);
    }

    [Test]
    public void TestValidLogin()
    {
        _authService.Register("testuser", "test@example.com", "SecurePass123!", "user");
        bool result = _authService.Login("testuser", "SecurePass123!");
        Assert.That(result, Is.True);
    }

    [Test]
    public void TestRoleAuthorization_AdminAccess()
    {
        _authService.Register("adminuser", "admin@example.com", "AdminPass!", "admin");
        var user = _authService.Login("adminuser", "AdminPass!");
        Assert.That(user, Is.True); // login works
        // Next step: simulate role check for admin-only route
    }
}
