using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace guide.DAL.entities
{
    public class Mark
    {
        public bool? Value { get; set; }
        public bool IsAuthor { get; set; }

        public User User { get; set; }
        public Course Course { get; set; }

    }
}
