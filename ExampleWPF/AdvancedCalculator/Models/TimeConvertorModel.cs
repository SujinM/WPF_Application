using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCalculator.Models
{
    public class TimeConvertorModel
    {
        public double ConvertTimeToDecimal(string time)
        {
            if(TimeSpan.TryParse(time, out TimeSpan timeSpan))
            {
                return timeSpan.TotalHours;
            }
            return 0;
        }
    }
}
