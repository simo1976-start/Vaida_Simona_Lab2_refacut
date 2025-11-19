using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vaida_Simona_Lab3.Data;
using Vaida_Simona_Lab3.Models;

namespace Vaida_Simona_Lab3.Pages.Authors
{
    public class IndexModel : PageModel
    {
        private readonly Vaida_Simona_Lab3.Data.Vaida_Simona_Lab3Context _context;

        public IndexModel(Vaida_Simona_Lab3.Data.Vaida_Simona_Lab3Context context)
        {
            _context = context;
        }

        public IList<Author> Author { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Author = await _context.Author.ToListAsync();
        }
    }
}
