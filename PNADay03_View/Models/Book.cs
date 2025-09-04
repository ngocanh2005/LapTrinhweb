
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PNADay03_View.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public int GenreId { get; set; }
        public string Image { get; set; }
        public float Price { get; set; }
        public int TotalPage { get; set; }
        public string Sumary { get; set; }
       

        // Danh sach cac cuon sach
        public List<Book> GetBookList ()
        {
            List<Book> books = new List<Book>()
           {
                new Book()
                {
                    Id=1,
                    Title="Chí Phèo ",
                    AuthorId=1,
                    GenreId=1,
                    Image="/Images/products/b1.jpg",
                    Price=500000,
                    TotalPage=250,
                    Sumary=""
                },
                new Book()
                {
                    Id=2,
                    Title="Lão hạc",
                    AuthorId=1,
                    GenreId=1,
                    Image="/Images/products/b2.jpg",
                    Price=700000,

                    TotalPage=250,
                    Sumary=""
                },
                new Book()
                {
                    Id=3,
                    Title="Conan Phiêu lưu kí",
                    AuthorId=1,
                    GenreId=1,
                    Image="/Images/products/b3.jpg",
                    Price=550000,
                    TotalPage=250,
                    Sumary="",
                },
                new Book()
                {
                    Id=4,
                    Title="Dường xưa mây trắng",
                    AuthorId=1,
                    GenreId=1,
                    Image="/Images/products/b4.jpg",
                    Price=850000,
                    TotalPage=250,
                    Sumary=""
                }
           };
            return books;

        }
        //chi tiết một cuốn sách theo id
        public Book GetBookById(int id)
        {
            Book book =this.GetBookList().FirstOrDefault(b => b.Id == id);
            return book;
        }
        //selectListItem Authors 
        public List<SelectListItem> Authors { get; } = new List<SelectListItem>
        {

                new SelectListItem { Text="Nam Cao",Value="1"},
                new SelectListItem { Text="Ngô Tất Tố",Value="2"},
                new SelectListItem { Text="Adamkhoom ",Value="3"},
                new SelectListItem { Text="Thiền sư thích nhất hạnh ",Value="4"}

        };
        //selectListItem Genres
        public List<SelectListItem> Genres { get; } = new List<SelectListItem>
        {
                new SelectListItem { Text=" Truyện tranh",Value="1"},
                new SelectListItem { Text=" Văn học đương đại ",Value="2"},
                new SelectListItem { Text=" Phật học phổ thông",Value="3"},
                new SelectListItem { Text=" Truyện cười ",Value="4"}
        };
    }
}
