using algebra_knjizara_models.Model;
using algebra_knjizara_repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace mvc_algebra_knjizara.Controllers
{
    public class BookController : Controller
    {
        private readonly IKnjizaraRepo _repo;

        public BookController(IKnjizaraRepo repo)
        {
            _repo = repo;
        }

        // GET: BookController
        public ActionResult Index()
        {
            return View(_repo.GetAllBook());
        }

        // GET: BookController/Details/5
        public ActionResult Details(int id)
        {
            var book= _repo.GetBook(id);
            if (book == null) return NotFound();
            return View(book);
        }

        // GET: BookController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: BookController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Book book)
        {
            try
            {
                _repo.AddBook(book);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(book);
            }
        }

        // GET: BookController/Edit/5
        public ActionResult Edit(int id)
        {
            var booktoEdit=_repo.GetBook(id);
            if(booktoEdit == null) return NotFound();
            return View(booktoEdit);
        }

        // POST: BookController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Book book)
        {
            try
            {
                if (id != book.Id) throw new Exception("Greška u podacima!");
                _repo.UpdateBook(book);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(book);
            }
        }

        // GET: BookController/Delete/5
        public ActionResult Delete(int id)
        {
            var book=_repo.GetBook(id);
            if( book == null) return NotFound();
            return View(book);
        }

        // POST: BookController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Book book)
        {
            try
            {
                _repo.DeleteBook(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
