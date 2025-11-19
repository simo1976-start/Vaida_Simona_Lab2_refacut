using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Vaida_Simona_Lab3.Data;
using Vaida_Simona_Lab3.Models;

namespace Vaida_Simona_Lab3.Pages.Publishers
{
    public class CreateModel : PageModel
    {
        private readonly Vaida_Simona_Lab3.Data.Vaida_Simona_Lab3Context _context;

        public CreateModel(Vaida_Simona_Lab3.Data.Vaida_Simona_Lab3Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Publisher Publisher { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Publisher.Add(Publisher);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
