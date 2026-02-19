using CreateX2026.Data;
using CreateX2026.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CreateX2026.Pages.Admin
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Registration> Registrations { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string? ThemeFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? TrackFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? StatusFilter { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.Registrations.AsQueryable();

            if (!string.IsNullOrEmpty(ThemeFilter))
            {
                query = query.Where(r => r.Theme == ThemeFilter);
            }

            if (!string.IsNullOrEmpty(TrackFilter))
            {
                query = query.Where(r => r.Track == TrackFilter);
            }

            if (!string.IsNullOrEmpty(StatusFilter))
            {
                query = query.Where(r => r.Status == StatusFilter);
            }

            Registrations = await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
        }

        public async Task<IActionResult> OnPostUpdateStatusAsync(int id, string status)
        {
            var registration = await _context.Registrations.FindAsync(id);
            if (registration == null)
            {
                return NotFound();
            }

            registration.Status = status;
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}
