using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4.Patterns.Behavioral
{
    public class FitnessStation
    {
        private List<IObserver> _observers = new List<IObserver>();
        private string _activityLevel = "Low";
        private int _steps = 0;

        public void Subscribe(IObserver observer)
        {
            _observers.Add(observer);
            Console.WriteLine("[System] New subscriber added.");
        }

        public void Unsubscribe(IObserver observer)
        {
            _observers.Remove(observer);
            Console.WriteLine("[System] Subscriber removed.");
        }

        public void SetFitnessData(string level, int steps)
        {
            _activityLevel = level;
            _steps = steps;
            Console.WriteLine($"\n[Tracker] New data updated: Level - {level}, Steps - {steps}");
            NotifyObservers();
        }

        private void NotifyObservers()
        {
            foreach (var observer in _observers)
            {
                observer.Update(_activityLevel, _steps);
            }
        }
    }
}
