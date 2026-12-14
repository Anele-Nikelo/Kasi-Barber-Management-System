using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class BookingCreateResult
    {
        public int Code { get; set; }                     // 1 = ok, negative = problem
        public Guid? BookingRef { get; set; }
    }
}
