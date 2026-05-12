using System;
using System.Collections.Generic;
using System.Text;
using algebra_knjizara_models.Model;

namespace algebra_knjizara_repo
{
    public interface IKnjizaraRepo
    {
        List<Book> GetAllBook();
        Book GetBook(int id);
        Book AddBook(Book book);
        Book UpdateBook(Book book);
        Book DeleteBook(int id);

        List<Author> GetAllAuthor();
        Author GetAuthor(int id);
        Author AddAuthor(Author author);
        Author UpdateAuthor(Author author);
        Author DeleteAuthor(int id);
    }
}
