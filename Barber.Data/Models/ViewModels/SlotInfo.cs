using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class SlotInfo
    {
        public string Time { get; set; } = "";   // HH:mm
        public bool Available { get; set; }
    }
}
