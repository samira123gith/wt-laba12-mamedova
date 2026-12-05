using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using wt_lab8_8razor_postgresql_mamedova.Data;
using wt_lab8_8razor_postgresql_mamedova.Models;

namespace wt_lab8_8razor_postgresql_mamedova.Pages.Rooms;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    public IndexModel(AppDbContext context) { _context = context; }

    public IList<Room> Rooms { get; set; } = default!;
    
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public async Task<IActionResult> OnGetAsync()
{
    var userLogin = HttpContext.Session.GetString("UserLogin");
    if (string.IsNullOrEmpty(userLogin))
    {
        return RedirectToPage("/Login");
    }

    var query = _context.Rooms.AsQueryable();
    if (!string.IsNullOrWhiteSpace(Search))
        query = query.Where(p => p.Name.Contains(Search));

    Rooms = await query.OrderBy(p => p.Name).ToListAsync();
    return Page();
}
}