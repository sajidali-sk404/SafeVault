// Tests/TestInputValidation.cs
using System;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;
using NUnit.Framework.Legacy;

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
        var repo = new UserRepository("SafeVaultDb");
        var user = repo.GetUserByUsername(maliciousInput);

        Assert.That(user, Is.Null); // Injection attempt should fail
    }

    [Test]
    public void TestForXSS()
    {
        string maliciousInput = "<script>alert('XSS');</script>";
        string sanitized = InputValidator.SanitizeEmail("test@example.com<script>");
         string safeOutput = System.Web.HttpUtility.HtmlEncode(maliciousInput);
        Assert.That(safeOutput.Contains("<script>"), Is.False);
        ClassicAssert.IsFalse(sanitized.Contains("<script>"));
    }

    [Test]
    public void TestValidInputs()
    {
        string username = InputValidator.SanitizeUsername("Safe_User123");
        string email = InputValidator.SanitizeEmail("user@example.com");

        ClassicAssert.AreEqual("Safe_User123", username);
        ClassicAssert.AreEqual("user@example.com", System.Web.HttpUtility.HtmlDecode(email));
    }
}

[TestFixture]
public class TestUserSubmission
{
    [Test]
    public void TestValidSubmission()
    {
        var repo = new UserRepository("SafeVaultDb");
        var controller = new UserController(repo);

        var result = controller.Submit("Safe_User", "user@example.com") as OkObjectResult;

        ClassicAssert.IsNotNull(result);
        ClassicAssert.AreEqual(200, result.StatusCode);
    }

    [Test]
    public void TestMaliciousSubmission_SQLInjection()
    {
        var repo = new UserRepository("SafeVaultDb");
        var controller = new UserController(repo);

        var result =
            controller.Submit("'; DROP TABLE Users; --", "attacker@example.com")
            as BadRequestObjectResult;

        ClassicAssert.IsNotNull(result);
        ClassicAssert.AreEqual(400, result.StatusCode);
    }
}
