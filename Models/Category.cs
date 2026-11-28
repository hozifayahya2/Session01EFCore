using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Session01_EFCore.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
