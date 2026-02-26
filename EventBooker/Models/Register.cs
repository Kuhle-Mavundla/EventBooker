using System;
using System.Collections.Generic;

namespace EventBooker.Models
{
    public class Register
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        
        public int EventId { get; set; }
        public Event Event { get; set; }

        public Register()
        {

        }
    }
}
