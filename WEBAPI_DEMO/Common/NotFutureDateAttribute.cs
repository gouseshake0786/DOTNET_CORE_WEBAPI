using System.ComponentModel.DataAnnotations;

namespace WEBAPI_DEMO.Common
{
    public class NotFutureDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value is DateTime date)
            {
                return date <=DateTime.Now;
            }
            return false;
        }
    }
}
