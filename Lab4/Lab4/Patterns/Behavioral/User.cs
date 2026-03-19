using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4.Patterns.Behavioral
{
    public class User : IObserver
    {
        private string _userName;

        public User(string name)
        {
            _userName = name;
        }

        public void Update(string activityLevel, int steps)
        {
            Console.WriteLine($"Notification for {_userName}: Ur fitness activity level is '{activityLevel}'! Total steps: {steps}.");
        }
    }
}
