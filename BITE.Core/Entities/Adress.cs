using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace BITE.Core.Entities
{
    public class Adress
    {
        private int Id { get; set; }

        public string Country { get; set; } = "";

        public string Street { get; set; } = "";

        public int Streetnumber { get; set; }

        public string City { get; set; } = "";

        public int PostalCode { get; set; }

        public Coordinates Coordinates { get; set; } = new Coordinates();
    }   
}
