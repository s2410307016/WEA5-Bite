using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class Customer       //  we try to keep personal data as minimal as possible
    {
        public int Id { get; set; }
        public required string Phone { get; set; }
        public required string Email { get; set; }
    }
}
