using algebra_knjizara_models.Model;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace algebra_knjizara_repo
{
    public class KnjizaraRepo : IKnjizaraRepo
    {
        public static List<Book> _book;
        public static List<Author> _author;

        public KnjizaraRepo()
        {
            if (_author == null)
            {
                _author = new List<Author>();

                for (int i = 1; i <= 5; i++)
                {
                    _author.Add(new Author()
                    {
                        Id = i,
                        FirstName = "Ime" + i,
                        LastName = "Prezime" + i,
                        DateOfBirth = DateTime.Now.AddYears(-40 - i),
                        Description = "Opis za autora " + i
                    });
                }
            }

            if (_book == null)
            {
                _book = new List<Book>();
                for(int i = 1; i <= 15; i++)
                {
                    _book.Add(new Book()
                    {
                        Id=i,
                        Title="Knjiga"+i,
                        Author = _author[i%5],
                        DateOfIssue=DateTime.Now.AddMonths(-3-i),
                        Description="Opis za knjigu"+i
                    });
                }
            }
            
        }

        public List<Book> GetAllBook()
        {
            return _book;
        }

        public Book GetBook(int id)
        { 
            return _book.FirstOrDefault(b => b.Id == id);
        }
        public Book AddBook(Book book)
        {
            var maxId = _book.Max(b => b.Id);
            var newBook=new Book() { 
                Id = maxId+1,
                Title= book.Title,
                Author= book.Author,
                DateOfIssue= book.DateOfIssue,
                Description= book.Description
            };
            _book.Add(newBook);
            return newBook;
        }

        public Book UpdateBook(Book book)
        {
            var bookToUpdate=_book.FirstOrDefault(b=>b.Id==book.Id);
            if (bookToUpdate == null)
            {
                throw new ArgumentException("Trying to update a non existing book. A book with that Id does not exist!");
            }
            bookToUpdate.Author=book.Author;
            bookToUpdate.Title=book.Title;
            bookToUpdate.DateOfIssue=book.DateOfIssue;
            bookToUpdate.Description=book.Description;

            return bookToUpdate;
        }

        public Book DeleteBook(int id)
        {
            var bookToDelete = _book.FirstOrDefault(b => b.Id == id);
            if (bookToDelete == null)
            {
                throw new ArgumentException("Trying to delete a non existing book. A book with that Id does not exist!");
            }
            _book.Remove(bookToDelete);
            return bookToDelete;
        }
        public List<Author> GetAllAuthor()
        {
            return _author;
        }
        
        public Author GetAuthor(int id)
        {
            return _author.FirstOrDefault(a => a.Id == id);
        }

        public Author AddAuthor(Author author)
        {
            var maxId = _author.Max(a => a.Id);
            var newAuthor = new Author()
            {
                Id = maxId + 1,
                FirstName= author.FirstName,
                LastName= author.LastName,
                DateOfBirth= author.DateOfBirth,
                Description= author.Description
            };
            _author.Add(newAuthor);
            return newAuthor;
        }
        
        public Author UpdateAuthor(Author author)
        {
            var authorToUpdate = _author.FirstOrDefault(b => b.Id == author.Id);
            if (authorToUpdate == null)
            {
                throw new ArgumentException("Trying to update a non existing author. An author with that Id does not exist!");
            }
            authorToUpdate.FirstName= author.FirstName;
            authorToUpdate.LastName= author.LastName;
            authorToUpdate.DateOfBirth= author.DateOfBirth;
            authorToUpdate.Description= author.Description;

            return authorToUpdate;
        }

        public Author DeleteAuthor(int id)
        {
            var authorToDelete = _author.FirstOrDefault(b => b.Id == id);
            if (authorToDelete == null)
            {
                throw new ArgumentException("Trying to delete a non existing author. An author with that Id does not exist!");
            }
            _author.Remove(authorToDelete);
            return authorToDelete;
        }
        
    }
}
