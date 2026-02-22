using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Academy.Models.Models
{
    public class SessionDay : EntityBase
    {
        public int MasterId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        [MaxLength(10)]
        public string FromTime { get; set; }
        [MaxLength(10)]
        public string ToTime { get; set; } 
    }
}
