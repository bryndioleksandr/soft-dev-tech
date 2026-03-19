using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// fictitious comment for new branch
namespace Lab4.Patterns.Creational
{
    public class TaskManager
    {
        private static TaskManager _instance;
        private static readonly object _lock = new object ();
        private List<string> _tasks = new List<string>();

        private TaskManager() { }

        public static TaskManager Instance
        {
            get {
                lock (_lock) {
                    if(_instance == null)
                    {
                        _instance = new TaskManager();
                    }
                    return _instance;
                }
            }
        }

        public void AddTask(string taskName) {
            _tasks.Add(taskName);
        }

        public void RemoveTask(string taskName) {
            _tasks.Remove(taskName);
        }

        public List<string> GetTasks() {
            return _tasks;
        }

        public void ShowTasks()
        {
            Console.WriteLine("\n--- Tasks list ---");
            if (_tasks.Count == 0) Console.WriteLine("List is empty.");
            foreach (var task in _tasks)
            {
                Console.WriteLine($"- {task}");
            }
        }

    }
}
