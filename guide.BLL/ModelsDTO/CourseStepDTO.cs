using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace guide.BLL.ModelsDTO
{
    public class CourseStepDTO
    {
        public long Id { get; set; }
        
        public byte NumberOfSteps { get; set; }
        
        public bool IsCompleted { get; set; }
        
        public string Header { get; set; }
        
        public string Description { get; set; }

        public CourseDTO Course { get; set; }

        public List<ReviewDTO> Reviews { get; set; } = new List<ReviewDTO>();
    }
}