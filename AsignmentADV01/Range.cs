using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsignmentADV01
{
    public class Range<T> where T : IComparable<T>
    {
        public T Min { get; }

        public T Max { get; }



        public Range(T min, T max)
        {
            if (min.CompareTo(max) > 0)
            {
                Console.WriteLine("Min cannot be greater than Max.");
            }
            Min = min;
            Max = max;
        }

        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        }


        public double Length()
        {  
            if (Min is IConvertible && Max is IConvertible)
            {
                double minValue = Convert.ToDouble(Min);
                double maxValue = Convert.ToDouble(Max);
                return maxValue - minValue;
            }
            else
            {
                Console.WriteLine("Length can only be calculated for numeric types.");
            }
            return 0.0;

        }

       
    }
}
