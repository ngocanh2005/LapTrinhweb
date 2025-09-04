using Microsoft.AspNetCore.Mvc;
using PNADay03_View.Models;

namespace PNADay03_View.Controllers
{
    public class BookController : Controller
    {
        protected Book book = new Book();
        public IActionResult Index()
        {
            //danh sách geners convert SelecListItem để hiện thị trên combobox
            ViewBag.authors = book.Authors; //truyền dữ liệu từ SelectListItem qua View 
            ViewBag.geners = book.Genres;
            var books = book.GetBookList();
            return View(books);     //truyền dữ liệu qua View dưới dạng tham số 
        }
        public IActionResult Create()
        {
            ViewBag.authors = book.Authors; //truyền dữ liệu từ SelectListItem qua View 
            ViewBag.geners = book.Genres;
            Book model= new Book();
            return View(model);
        }
        public IActionResult Edit(int id)
        {
            ViewBag.authors = book.Authors; //truyền dữ liệu từ SelectListItem qua View 
            ViewBag.geners = book.Genres;
            var model = book.GetBookById(id);
            return View(model);
        }
        public PartialViewResult PopularBook()
        {
            var books = book.GetBookList();
            return PartialView(books);
        }

    }
}
   
