using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4.Patterns.Behavioral
{
    public interface IObserver
    {
        void Update(string activityLevel, int steps);
    }
}
