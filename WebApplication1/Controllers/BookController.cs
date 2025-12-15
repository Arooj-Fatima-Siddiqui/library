using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Models.Database;
using System.Linq;

namespace WebApplication1.Controllers
{
    public class BookController : Controller
    {
        private readonly LibraryDbContext _context;

        public BookController(LibraryDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var list = _context.books.ToList();
            return View(list);
        }


        public IActionResult ViewAll()
        {
            var list = _context.books.ToList();
            return View("Index", list);
        }


        public IActionResult Create()
        {
            return View(new Book());
        }
        

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book book)
        {
            if (ModelState.IsValid)
            {
                _context.books.Add(book);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        public IActionResult Edit(int id)
        {
            var book = _context.books.Find(id);
            if (book == null)
                return NotFound();

            return View(book);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Book model)
        {
            if (id != model.BookId)
                return BadRequest();

            if (ModelState.IsValid)
            {
                _context.books.Update(model);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public IActionResult Delete(int id)
        {
            var book = _context.books.Find(id);
            if (book == null)
                return NotFound();

            return View(book);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var book = _context.books.Find(id);
            if (book != null)
            {
                _context.books.Remove(book);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
