// AdminController.cs
[ApiController]
[Route("admin")]
[Authorize(Roles = "admin")]
public class AdminController : ControllerBase
{
    [HttpGet("dashboard")]
    public IActionResult Dashboard() => Ok("Sensitive admin data");
}

// AccessControlService.cs
public class AccessControlService
{
    public bool CanAccessAdminDashboard(User user) => user?.Role == "admin";
    public bool CanEditUser(User currentUser, string targetUsername)
        => currentUser != null && (currentUser.Role == "admin" || currentUser.Username == targetUsername);
}