using System;
using System.Collections.Generic;
using System.Text;

namespace algebra_knjizara_models.Model
{
    public class Author
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName {  get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Description { get; set; }
    }
}
