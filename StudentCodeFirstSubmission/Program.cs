using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace StudentCodeFirstSubmission
{
    //keeping it all in one file for simplicity
    internal class Program
    {
        static void Main(string[] args)
        {
            // Initialize the database and add a student
            using (var db = new StudentContext())
            {
                Console.WriteLine("Enter a name for a new student: ");
                var name = Console.ReadLine();
                Console.WriteLine("Enter the student's age: ");
                var age = Convert.ToInt32(Console.ReadLine());

                // Create and save a new student based on user input
                var student = new Student { Name = name, Age = age };

                // Add the new student to the database
                db.Students.Add(student);
                // Save changes to the database
                db.SaveChanges();

                Console.WriteLine("Student saved successfully!");

                //query the databse for all students, ordered by name is alphabetical order
                var query = from s in db.Students
                            orderby s.Name
                            select s;


                Console.WriteLine("All students in the database:");
                // Iterate through the results and print them to the console
                foreach (var row in query)
                {
                    Console.WriteLine($"ID: {row.Id}, Name: {row.Name}, Age: {row.Age}");
                }


            }

        }

        // Define the Student entity
        public class Student
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Age { get; set; }
        }

        // Define the DbContext
        public class StudentContext : DbContext
        {
            public DbSet<Student> Students { get; set; }

        }

    }
}
