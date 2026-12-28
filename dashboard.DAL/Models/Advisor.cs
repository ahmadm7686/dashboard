using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.DAL.Models
{
    public class Advisor
    {
        public int Id { get; set; }

        public int InstractorId { get; set; }

        public Instractor Instractor { get; set; }
        public List<Student> Students { get; set; }


    }
}
