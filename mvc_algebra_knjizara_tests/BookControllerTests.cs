using System;
using System.Collections.Generic;
using System.Text;
using algebra_knjizara_models.Model;
using algebra_knjizara_repo;
using Microsoft.AspNetCore.Mvc;
using mvc_algebra_knjizara.Controllers;

namespace mvc_algebra_knjizara_tests
{
    public class BookControllerTests
    {
        [Fact]
        public void Index_returns_all_books()
        {
            var bookrepo =new Testdata();
            BookController bookcontroller = new BookController(bookrepo);

            var rez=bookcontroller.Index();
            var viewResult=Assert.IsType<ViewResult>(rez);
            var model = Assert.IsAssignableFrom<IEnumerable<Book>>(viewResult.ViewData.Model);
            Assert.Equal(2, model.Count());
        }
    }

    internal class Testdata : IKnjizaraRepo
    {
        private readonly List<Book> books;
        public Testdata()
        {
            books=new List<Book>();
            books.Add(new Book());
            books.Add(new Book());
        }
        public Author AddAuthor(Author author)
        {
            throw new NotImplementedException();
        }

        public Book AddBook(Book book)
        {
            throw new NotImplementedException();
        }

        public Author DeleteAuthor(int id)
        {
            throw new NotImplementedException();
        }

        public Book DeleteBook(int id)
        {
            throw new NotImplementedException();
        }

        public List<Author> GetAllAuthor()
        {
            throw new NotImplementedException();
        }

        public List<Book> GetAllBook()
        {
            return books;
        }

        public Author GetAuthor(int id)
        {
            throw new NotImplementedException();
        }

        public Book GetBook(int id)
        {
            throw new NotImplementedException();
        }

        public Author UpdateAuthor(Author author)
        {
            throw new NotImplementedException();
        }

        public Book UpdateBook(Book book)
        {
            throw new NotImplementedException();
        }
    }
}
