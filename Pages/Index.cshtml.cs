using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace StudentManageProtoType.Pages
{
    public class IndexModel : PageModel
    {
        public string? UserName { get; private set; }
        public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

        public void OnGet()
        {
            if (IsAuthenticated)
            {
                UserName = User.FindFirstValue(ClaimTypes.Name) ?? User.Identity?.Name;
            }
        }
    }
}