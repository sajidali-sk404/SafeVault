// Tests/TestInputValidation.cs
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

[TestFixture]
public class TestInputValidation
{
    [Test]
    public void TestForSQLInjection()
    {
        string maliciousInput = "'; DROP TABLE Users; --";
        Assert.Throws<ArgumentException>(() => InputValidator.SanitizeUsername(maliciousInput));
    }

    [Test]
    public void Test_SQLInjection_Prevented()
    {
        string maliciousInput = "'; DROP TABLE Users; --";
        var repo = new InMemoryUserRepository();
        var user = repo.GetUserByUsername(maliciousInput);

        Assert.That(user, Is.Null);
    }

    [Test]
    public void TestForXSS()
    {
        Assert.Throws<ArgumentException>(() => InputValidator.SanitizeUsername("<script>alert(1)</script>"));
        Assert.Throws<ArgumentException>(() => InputValidator.SanitizeEmail("test@example.com<script>"));
    }

    [Test]
    public void TestValidInputs()
    {
        string username = InputValidator.SanitizeUsername("Safe_User123");
        string email = InputValidator.SanitizeEmail("user@example.com");

        Assert.That(username, Is.EqualTo("Safe_User123"));
        Assert.That(email, Is.EqualTo("user@example.com"));
    }

    [TestCase("")]
    [TestCase("ab")]
    [TestCase("bad name")]
    [TestCase("user;drop")]
    public void TestInvalidUsernamesRejected(string username)
    {
        Assert.Throws<ArgumentException>(() => InputValidator.SanitizeUsername(username));
    }

    [TestCase("")]
    [TestCase("not-an-email")]
    [TestCase("user@")]
    [TestCase("<script>@example.com")]
    public void TestInvalidEmailsRejected(string email)
    {
        Assert.Throws<ArgumentException>(() => InputValidator.SanitizeEmail(email));
    }

    [TestCase("short1!")]
    [TestCase("alllowercase1!")]
    [TestCase("ALLUPPERCASE1!")]
    [TestCase("NoDigitsOrSymbols")]
    public void TestWeakPasswordsRejected(string password)
    {
        Assert.Throws<ArgumentException>(() => InputValidator.ValidatePassword(password));
    }
}

[TestFixture]
public class TestUserSubmission
{
    [Test]
    public void TestValidSubmission()
    {
        var repo = new InMemoryUserRepository();
        var controller = new UserController(repo);

        var result = controller.Submit("Safe_User", "user@example.com") as OkObjectResult;

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.StatusCode, Is.EqualTo(200));
    }

    [Test]
    public void TestMaliciousSubmission_SQLInjection()
    {
        var repo = new InMemoryUserRepository();
        var controller = new UserController(repo);

        var result = controller.Submit("'; DROP TABLE Users; --", "attacker@example.com")
            as BadRequestObjectResult;

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.StatusCode, Is.EqualTo(400));
    }

    [Test]
    public void TestDuplicateSubmissionRejected()
    {
        var repo = new InMemoryUserRepository();
        var controller = new UserController(repo);

        var first = controller.Submit("Safe_User", "user@example.com") as OkObjectResult;
        var duplicate = controller.Submit("Safe_User", "user@example.com") as ConflictObjectResult;

        Assert.That(first, Is.Not.Null);
        Assert.That(duplicate, Is.Not.Null);
        Assert.That(duplicate!.StatusCode, Is.EqualTo(409));
    }
}
