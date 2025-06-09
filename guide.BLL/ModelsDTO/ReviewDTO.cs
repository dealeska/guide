using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace guide.BLL.ModelsDTO
{
    public class ReviewDTO
    {
        public long Id { get; set; }
        
        public string Text { get; set; }
        
        public CourseDTO Course { get; set; }
        public CourseStepDTO CourseStep { get; set; }
        
        public UserDTO Author { get; set; }
        
        public DateTime DateCreation { get; set; }
    }
}
