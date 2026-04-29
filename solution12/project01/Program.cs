using System;
using System.Collections.Generic;

namespace project01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region C# Data Structures Task (Stack, Queue, Dictionary)

            Dictionary<int, string> StudentData = new Dictionary<int, string>();
            Queue<int> serviceQueue = new Queue<int>();
            Stack<int> serviceHistory = new Stack<int>();

            string lastServed = "No one has been served yet.";
            int choice = 0;

            while (choice != 13)
            {
                Console.WriteLine("\n--- Student Service Center ---");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Update Student");
                Console.WriteLine("3. Remove Student");
                Console.WriteLine("4. Show All Students");
                Console.WriteLine("5. Search for Student by ID");
                Console.WriteLine("6. Join Service Queue ");
                Console.WriteLine("7. Serve Next Student");
                Console.WriteLine("8. Show the next student in line ");
                Console.WriteLine("9. Display all students waiting");
                Console.WriteLine("10. Undo Last Service");
                Console.WriteLine("11. Show Queue");
                Console.WriteLine("12. Show Last Served Student ");
                Console.WriteLine("13. Exit");
                Console.Write("Enter your choice: ");

               
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1: // Add Student
                        Console.Write("Enter Student ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());
                        if (!StudentData.ContainsKey(id))
                        {
                            Console.Write("Enter Student Name: ");
                            string name = Console.ReadLine();
                            StudentData.Add(id, name);
                            Console.WriteLine("Student registered.");
                        }
                        else { Console.WriteLine("ID already exists!"); }
                        break;

                    case 2: // Update Student
                        Console.Write("Enter ID to update: ");
                        int upId = Convert.ToInt32(Console.ReadLine());
                        if (StudentData.ContainsKey(upId))
                        {
                            Console.Write("Enter new name: ");
                            StudentData[upId] = Console.ReadLine();
                            Console.WriteLine("Updated successfully.");
                        }
                        else { Console.WriteLine("Student not found."); }
                        break;

                    case 3: // Remove Student
                        Console.Write("Enter ID to remove: ");
                        int remId = Convert.ToInt32(Console.ReadLine());
                        if (StudentData.Remove(remId))
                            Console.WriteLine("Student removed.");
                        else
                            Console.WriteLine("ID not found.");
                        break;

                    case 4: // Show All Students
                        Console.WriteLine("\n--- Registered Students ---");
                        foreach (KeyValuePair<int, string> student in StudentData)
                        {
                            Console.WriteLine($"ID: {student.Key}, Name: {student.Value}");
                        }
                        break;
                    case 5: // Search for Student 
                        Console.Write("Enter Student ID to search: ");
                        int searchId = Convert.ToInt32(Console.ReadLine());
                        if (StudentData.ContainsKey(searchId))
                        {
                            Console.WriteLine($"Student Found: {StudentData[searchId]}");
                        }
                        else
                        {
                            Console.WriteLine("No student found with that ID.");
                        }
                        break;

                    // 5. Join Service Queue (Add)
                    case 6:
                        Console.Write("Enter Student ID to join queue: ");
                        int qId = Convert.ToInt32(Console.ReadLine());
                        if (StudentData.ContainsKey(qId))
                        {
                            serviceQueue.Enqueue(qId);
                            Console.WriteLine($"{StudentData[qId]} added to the queue.");
                        }
                        else { Console.WriteLine("Student ID not found in registration.Please add the student first."); }
                        break;

                    // 6. Serve Next Student (Remove)
                    case 7:
                        if (serviceQueue.Count > 0)
                        {
                            int servedId = serviceQueue.Dequeue();
                            serviceHistory.Push(servedId); // Push to Stack for Undo later
                            Console.WriteLine($"Now serving: {StudentData[servedId]}");
                        }
                        else { Console.WriteLine("The queue is empty."); }
                        break;

                    // 7. Show the next student in line (Peek)
                    case 8:
                        if (serviceQueue.Count > 0)
                        {
                            int nextId = serviceQueue.Peek();
                            Console.WriteLine($"The next student in line is: {StudentData[nextId]}");
                        }
                        else { Console.WriteLine("No one is waiting in line."); }
                        break;

                    // 8. Display all students waiting (Foreach)
                    case 9:
                        Console.WriteLine($"\n--- Students Waiting ({serviceQueue.Count}) ---");
                        foreach (int idInQueue in serviceQueue)
                        {
                            Console.WriteLine($"- {StudentData[idInQueue]} (ID: {idInQueue})");
                        }
                        break;

                    case 10: // Undo Last Service
                            // Check if the stack has any IDs to undo
                        if (serviceHistory.Count > 0)
                        {
                            // 1. Get the last served student ID from the Stack
                            int lastServedId = serviceHistory.Pop();

                            // 2. Add them back to the Queue
                            serviceQueue.Enqueue(lastServedId);

                            // 3. Notify the user using the Dictionary to get the name
                            string studentName = StudentData[lastServedId];
                            Console.WriteLine($"Undo successful: {studentName} (ID: {lastServedId}) has been returned to the queue.");
                        }
                        else
                        {
                            // If the stack is empty, there is nothing to undo
                            Console.WriteLine("Error: No recently served students to undo.");
                        }
                        break;

                    case 11: // Show Queue
                        Console.WriteLine($"\nQueue Count: {serviceQueue.Count}");
                        foreach (int idInQueue in serviceQueue)
                        {
                            Console.WriteLine($"Waiting: {StudentData[idInQueue]} (ID: {idInQueue})");
                        }
                        break;

                    case 12: // Show Last Served
                        Console.WriteLine($"Last served student: {lastServed}");
                        break;

                    case 13:
                        Console.Clear();
                        Console.WriteLine("Exiting program... Thank you!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            #endregion
        }
    }
}