using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vaida_Simona_Lab3.Data;
using Vaida_Simona_Lab3.Models;

namespace Vaida_Simona_Lab3.Pages.Publishers
{
    public class DetailsModel : PageModel
    {
        private readonly Vaida_Simona_Lab3.Data.Vaida_Simona_Lab3Context _context;

        public DetailsModel(Vaida_Simona_Lab3.Data.Vaida_Simona_Lab3Context context)
        {
            _context = context;
        }

        public Publisher Publisher { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var publisher = await _context.Publisher.FirstOrDefaultAsync(m => m.ID == id);
            if (publisher == null)
            {
                return NotFound();
            }
            else
            {
                Publisher = publisher;
            }
            return Page();
        }
    }
}
