using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace BITE.Core.Entities
{
    public class Address
    {
        private int Id { get; set; }    // is this FK for Restaurant? Otherwise, do we really need an ID for address?
                                        // maybe use compound PK for DB
        public string Country { get; set; } = "";

        public string Street { get; set; } = "";

        public int Streetnumber { get; set; }

        public string City { get; set; } = "";

        public int PostalCode { get; set; }

        public Coordinates Coordinates { get; set; } = new Coordinates();
    }   
}
