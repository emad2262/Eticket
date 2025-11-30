using System.Diagnostics;
using Eticket.Date;
using Eticket.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eticket.Areas.Customar.Controllers
{
    [Area("Customar")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context=new();
        public IActionResult Index(int page = 1)
        {
            var movie = _context.movies.Include(e => e.Category);

            #region pagination
            
            #endregion
            return View(movie.ToList());
            
        }
       
    }
}
