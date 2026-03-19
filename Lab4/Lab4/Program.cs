using Lab4.Patterns.Behavioral;
using Lab4.Patterns.Creational;
using Lab4.Patterns.Structural;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("   DESIGN PATTERNS LABORATORY WORK #4 - VAR 1");
            Console.WriteLine("==================================================\n");

            Console.WriteLine("[PATTERN: SINGLETON]");
            TaskManager taskManager1 = TaskManager.Instance;
            taskManager1.AddTask("Complete C# Lab 4");
            taskManager1.AddTask("Prepare UML Diagrams");

            TaskManager taskManager2 = TaskManager.Instance;
            taskManager2.AddTask("Upload Report to Google Drive");

            taskManager2.ShowTasks();

            bool isSameInstance = object.ReferenceEquals(taskManager1, taskManager2);
            Console.WriteLine($"\nAre both managers the same instance? {isSameInstance}");
            Console.WriteLine("--------------------------------------------------\n");

            Console.WriteLine("[PATTERN: ADAPTER]");
            PayPalApi payPalApi = new PayPalApi();
            IPayment payPalAdapter = new PayPalAdapter(payPalApi);
            payPalAdapter.ProcessPayment(150.75);

            StripeApi stripeApi = new StripeApi();
            IPayment stripeAdapter = new StripeAdapter(stripeApi);
            stripeAdapter.ProcessPayment(299.99);

            Console.WriteLine("--------------------------------------------------\n");

            Console.WriteLine("[PATTERN: OBSERVER]");
            FitnessStation tracker = new FitnessStation();

            User user1 = new User("Oleksandr");
            User user2 = new User("Andrew");

            tracker.Subscribe(user1);
            tracker.Subscribe(user2);

            tracker.SetFitnessData("Medium", 6500);

            Console.WriteLine("\n--- User Andrew unsubscribes from updates ---");
            tracker.Unsubscribe(user2);

            tracker.SetFitnessData("High", 12500);

            Console.WriteLine("\n==================================================");
            Console.WriteLine("           ALL TESTS COMPLETED SUCCESSFULLY");
            Console.WriteLine("==================================================");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
