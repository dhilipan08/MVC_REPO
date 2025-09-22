using EFCoreEmptyControllers.Models;
using EFCoreEmptyControllers.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EFCoreEmptyControllers.Controllers
{
    public class BooksController : Controller
    {
        private readonly BookRepository _repo;

        public BooksController(BookRepository repo)
        {
            _repo = repo;
        }
        public async Task<IActionResult> Index()
        {
            IEnumerable<Book> listbooks = await _repo.GetAll();
            return View(listbooks);
        }
        public async Task<IActionResult> Details(int id)
        {
            Book book = await _repo.GetById(id);
            return View(book);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.authorId = new SelectList(await _repo.GetAll(), "authorId", "AuthorName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Book book)
        {
            ViewBag.authorId = new SelectList(await _repo.GetAll(), "authorId", "AuthorName");
            await _repo.Create(book);
            return RedirectToAction("Index");   

        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Book book =await _repo.GetById(id);
            ViewBag.authorId = new SelectList(await _repo.GetAll(), "authorId", "AuthorName");
            return View(book);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id , Book book)
        {
            ViewBag.authorId = new SelectList(await _repo.GetAll(), "authorId", "AuthorName");
            await _repo.Edit(id, book);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            Book book = await _repo.GetById(id);
            return View(book);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Book book)
        {
            await _repo.Delete(book);
            return RedirectToAction("Index");
        }


        //public IActionResult Index()
        //{
        //    IEnumerable<Book> listbooks = _bookcontext.Books.ToList();
        //    return View(listbooks);
        //}
        //public IActionResult Details(int id)
        //{
        //    var book = _bookcontext.Books.Where(b => b.bookId == id).FirstOrDefault(b => b.bookId == id) ?? throw new KeyNotFoundException("Key Not Found");
        //    return View(book);
        //}
        //[HttpGet]
        //public IActionResult create()
        //{
        //    ViewBag.authorid = new SelectList(_bookcontext.Authors.ToList(), "authorId", "AuthorName");
        //    return View();
        //}
        //[HttpPost]
        //public IActionResult create(Book newbook)
        //{
        //    ViewBag.authorid = new SelectList(_bookcontext.Authors.ToList(), "authorId", "AuthorName");
        //    _bookcontext.Books.Add(newbook);
        //    _bookcontext.SaveChanges();
        //    return RedirectToAction("Index");

        //}
        //[HttpGet]
        //public IActionResult Edit(int id)
        //{
        //    var book = _bookcontext.Books.Where(b => b.bookId == id).FirstOrDefault(b => b.bookId == id) ?? throw new KeyNotFoundException("Key Not Found");
        //    ViewBag.authorid = new SelectList(_bookcontext.Authors.ToList(), "authorId", "AuthorName");
        //    return View(book);
        //}
        //[HttpPost]
        //public IActionResult Edit(int id, Book book)
        //{
        //    ViewBag.authorid = new SelectList(_bookcontext.Authors.ToList(), "authorId", "AuthorName");
        //    Book curbook = _bookcontext.Books.FirstOrDefault(b => b.bookId == id);
        //    curbook.title = book.title;
        //    curbook.price = book.price;
        //    curbook.publishDate = book.publishDate;
        //    curbook.authorId = book.authorId;
        //    _bookcontext.SaveChanges();
        //    return RedirectToAction("Index");
        //}
        //public IActionResult Delete(int id)
        //{
        //    var book = _bookcontext.Books.Where(b => b.bookId == id).FirstOrDefault(b => b.bookId == id) ?? throw new KeyNotFoundException("Key Not Found");
        //    _bookcontext.Books.Remove(book);
        //    _bookcontext.SaveChanges();
        //    return RedirectToAction("Index");
        //}

    }
}
