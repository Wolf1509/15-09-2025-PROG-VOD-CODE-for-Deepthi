using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;

namespace ADO.NET
{
    public class StudentRepository
    {
        // create a variable to hodl the connection string
        private readonly string connectinString = "Server=localhost\\SQLEXPRESS;Database=StudentsDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // Create a method that allows us to view all studends
        // Retrieve all students that are in the database and view them in the application
        public void ViewStudents()
        {
            // Create a connection to the database
            using SqlConnection conn = new SqlConnection(connectinString);
            // using SqlConnection ~ its from the dispose pattern from garbage collection, so that it doesnt keep the memeory if we dont use it            

            // open the connection
            conn.Open();

            // create a querry that will allow us to view all stdents currently in the database
            string querry = "SELECT * FROM Student";

            // Make sue of SQLAdapter to fill a data table which will be used to display 
            SqlDataAdapter adapter = new SqlDataAdapter(querry , conn);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            // Display all Student Results
            Console.WriteLine(new string('-',10) + "Student Results" + new string('-', 10));


            //// personal attempt
            //foreach (var item in querry)
            //{
            //    Console.WriteLine( item.ToString() );
            //}
            //// wont work as that pulls the whole object

            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine($"{row["Id"]}: {row["Name"]} - Age {row["AGE"]}");
            }

            // connection to database automatically closes
        }

        // create a method to add a student to the database
        public void AddStudents()
        {
            // prompt student for Name and Age (Validate)

            //// personal attempt
            //bool nameValid = false;
            //string name = "";
            //bool ageValid = false;
            //int age = 0;

            //Console.Write("Enter Name -->");
            //name = Console.ReadLine();

            //while (!nameValid)
            //{
            //    if (name.IsNullOrEmpty())
            //    {
            //        Console.WriteLine("Name cannot be Null or Empty");
            //        Console.Write("ReEnter Name -->");
            //        name = Console.ReadLine();
            //    }
            //    else 
            //    {
            //        nameValid = true;
            //    }
            //}

            //Console.Write("Enter Age -->");
            //age = Console.ReadLine().;

            //while (!nameValid)
            //{
            //    if (name.IsNullOrEmpty())
            //    {
            //        Console.WriteLine("Name cannot be Null or Empty");
            //        Console.Write("ReEnter Name -->");
            //        name = Console.ReadLine();
            //    }
            //    else
            //    {
            //        nameValid = true;
            //    }
            //}


            Console.WriteLine("Please Enter Your Name >>>");
            string name = Console.ReadLine();

            Console.WriteLine("Please Enter Your Age >>>");
            if (!int.TryParse(Console.ReadLine(), out int age))
            {
                Console.WriteLine("Age is Invalid!!!");
                return;
            }

            // Make use of SQL Connection to Open a connection to table in database
            using SqlConnection conn = new SqlConnection(connectinString);
            conn.Open();

            // write an SQL Query to insert the acquired data into the database table
            string query = "INSERT INTO Student(Name, AGE)" +
                          $"VALUES ({name} , {age})";

            // we will be back to this next lesson
            
        }


    }

}
