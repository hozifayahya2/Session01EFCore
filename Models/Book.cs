using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Session01_EFCore.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public decimal Price { get; set; }
        public int NumberOfPages { get; set; }
        public int Year { get; set; }
        public bool IsAvailable { get; set; }
        public Category Category { get; set; }

    }
}
