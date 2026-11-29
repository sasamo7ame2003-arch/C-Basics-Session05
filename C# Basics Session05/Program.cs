using Microsoft.VisualBasic;
using System.Drawing;
using System.Transactions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C__Basics_Session05
{
    internal class Program
    {
        static void Main(string[] args)

        {
            #region Question1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main
            // (outside the class). What happens, and why?



            //Book password2 = new Book();

            //password2.password = "secret";
            //Console.WriteLine(password2.copiesInStock);

            //An error will occur because private protects the data and prevents direct access from outside the class.
            #endregion

            #region Question2
            //Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why?


            //Book copiesInStock2 = new Book();

            //copiesInStock2.copiesInStock = 5;

            //Console.WriteLine(copiesInStock2.copiesInStock);
            //Yes, the code compiles because internal allows access to members from anywhere within the same project
            #endregion

            #region Question3
            //Add a public string Title; field to Book. Set it and print it from Main.

            //Book Title2 = new Book();
            //Title2.Title = "Python";
            //Console.WriteLine(Title2.Title);
            //public allows access to data from outside the class so you can modify and print it normally
            #endregion

            #region Question4
            //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
            //assign it Genre.Science, and print it

            //Book Book2 = new Book();

            //Book2.BookGenre = Genre.Science;

            //Console.WriteLine(Book2.BookGenre);

            #endregion


            #region Question5
            //Using the Genre enum above, print the underlying int value of
            //Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.

            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);
            #endregion

            #region Question6
            //Given int genreNumber = 1;, cast it into a Genre value and print the result.
            //int genreNumber = 1;
            //Genre genre = (Genre)genreNumber;
            //Console.WriteLine(genre);
            #endregion

            #region Question8
            //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
            // print the result.

            //string genreText = "Science";
            //Genre genre = (Genre)Enum.Parse(typeof(Genre), genreText);

            //Console.WriteLine(genre);
            #endregion

            #region Question9
            //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
            // attempt the conversion.Print "Unknown genre" if it fails.
            //string genreText = "Mystery";

            //bool result = Enum.TryParse(genreText, out Genre genre);
            //if (result)
            //{
            //    Console.WriteLine(genre);
            //}
            //else
            //{
            //    Console.WriteLine("Unknown genre");
            //}
            #endregion

            #region Question10 Task
            Member m1 = new Member();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("========== Entere your data ============");
            Console.ResetColor();

            bool isparsed;
            int id;
            do
            {
                Console.WriteLine("Entere your id :");
                isparsed = int.TryParse(Console.ReadLine(), out id);
            } while (!isparsed);
            m1.Id = id;

            Console.WriteLine("Entere your name");
            m1.Name = Console.ReadLine() ?? "no name found";

            int age;
            do
            {
                Console.WriteLine("Enter your age:");

                isparsed = int.TryParse(Console.ReadLine(), out age);
                        

               
            } while (!isparsed);

            m1.Age = age;

            Gender steGender;
            do
            {
                isparsed = Enum.TryParse<Gender>(Console.ReadLine(), out steGender);
            } while (!isparsed);
            m1.Gender = steGender;

            MembershipType steMembershipType;
            do
            {
                isparsed = Enum.TryParse<MembershipType>(Console.ReadLine(), out steMembershipType);
            } while (!isparsed);
            m1.MembershipType = steMembershipType;
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Hello{m1.Name},\n welcome to GOLD Gym");




            #endregion

        }
    }
}
