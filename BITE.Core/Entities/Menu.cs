using BITE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core
{
    public class Menu
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public List<Category> CategoryList { get; set; } = new List<Category>();
    }
}
