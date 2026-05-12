using System;
using System.Collections.Generic;
using System.Text;

namespace algebra_knjizara_models.Model
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public Author Author { get; set; }
        public DateTime DateOfIssue { get; set; }
        public string Description { get; set; }
    }
}
