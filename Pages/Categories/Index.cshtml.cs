using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Horj_Elisabetta_Lab2.Data;
using Horj_Elisabetta_Lab2.Models;

namespace Horj_Elisabetta_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Horj_Elisabetta_Lab2.Data.Horj_Elisabetta_Lab2Context _context;

        public IndexModel(Horj_Elisabetta_Lab2.Data.Horj_Elisabetta_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get; set; } = default!;
       
        public Category SelectedCategory { get; set; }

        public async Task OnGetAsync(int? id)
        {
            Category = await _context.Category
                .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Author)
                .OrderBy(c => c.CategoryName)
                .AsNoTracking()
                .ToListAsync();

            if (id != null)
            {
                SelectedCategory = Category
                    .FirstOrDefault(c => c.ID == id.Value);
            }
        }
    }
}
