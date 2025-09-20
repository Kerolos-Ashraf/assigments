using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment_EFCORE02.Data.Models
{
    public class Course
    {
        //Fluent APIs

            public int ID { get; set; }
            public int Duration { get; set; }
            public string? Name { get; set; }
            public string? Description { get; set; }
            public int Top_ID { get; set; }
        
    }
}
