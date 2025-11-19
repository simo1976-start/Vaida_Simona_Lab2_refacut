using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vaida_Simona_Lab3.Data;
using Vaida_Simona_Lab3.Models;

namespace Vaida_Simona_Lab3.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Vaida_Simona_Lab3.Data.Vaida_Simona_Lab3Context _context;

        public IndexModel(Vaida_Simona_Lab3.Data.Vaida_Simona_Lab3Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get;set; } = new List<Book>();
        [BindProperty(SupportsGet = true)]
        public int? AuthorID { get; set; }

        public async Task OnGetAsync()
        {// dropdown authors
            ViewData["AuthorID"] = new SelectList(_context.Author.OrderBy(a => a.LastName).ThenBy(a => a.FirstName), "ID", "LastName");

            var query = _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .AsQueryable();

            if (AuthorID.HasValue)
            {
                query = query.Where(b => b.AuthorID == AuthorID);
            }

            Book = await query.ToListAsync();

        }
    }
    }