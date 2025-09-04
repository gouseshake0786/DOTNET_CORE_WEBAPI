using System.ComponentModel.DataAnnotations;
using WEBAPI_DEMO.Common;

namespace WEBAPI_DEMO.Models
{
    public class StudentDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Name is required.")]
        public string Name { get; set; }
        public int Age { get; set; }
        public string Grade { get; set; }

        //[NotFutureDate(ErrorMessage="Future date not allowed")]
        //public DateTime CreatedDate { get; set; }
    }
}
