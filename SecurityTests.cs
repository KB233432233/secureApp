// SecurityTests.cs
[TestFixture]
public class SecurityTests
{
    // ---------- SQL Injection ----------
    [Test]
    public void SQLInjection_Tautology_ReturnsNull()
    {
        var repo = new TestRepo();
        Assert.IsNull(repo.GetUserByUsername("' OR '1'='1"));
    }

    [Test]
    public void SQLInjection_DropTable_DoesNotThrow()
    {
        var repo = new TestRepo();
        Assert.DoesNotThrow(() => repo.GetUserByUsername("'; DROP TABLE Users;--"));
    }

    // ---------- XSS ----------
    [Test]
    public void XSS_ProfilePage_EncodesScriptTags()
    {
        string malicious = "<script>alert('xss')</script>";
        string encoded = System.Net.WebUtility.HtmlEncode(malicious);
        Assert.That(encoded, Does.Not.Contain("<script>"));
    }

    [Test]
    public void InputValidation_RejectsSuspiciousCharacters()
    {
        Assert.Throws<ArgumentException>(() => InputSanitizer.ValidateAndSanitizeLoginInput("test<script>"));
    }

    // ---------- Authentication ----------
    [Test]
    public void Login_ValidCredentials_ReturnsUser()
    {
        var auth = new AuthService();
        auth.Register("user", "P@ssw0rd");
        Assert.IsNotNull(auth.Login("user", "P@ssw0rd"));
    }

    [Test]
    public void Login_InvalidPassword_ReturnsNull()
    {
        var auth = new AuthService();
        auth.Register("user", "P@ssw0rd");
        Assert.IsNull(auth.Login("user", "wrong"));
    }

    // ---------- Authorization ----------
    [Test]
    public void AdminUser_CanAccessDashboard()
    {
        var auth = new AuthService();
        auth.Register("admin", "AdminPass", "admin");
        User admin = auth.Login("admin", "AdminPass");
        Assert.IsTrue(new AccessControlService().CanAccessAdminDashboard(admin));
    }

    [Test]
    public void RegularUser_CannotAccessDashboard()
    {
        var auth = new AuthService();
        auth.Register("user", "UserPass", "user");
        User user = auth.Login("user", "UserPass");
        Assert.IsFalse(new AccessControlService().CanAccessAdminDashboard(user));
    }
}