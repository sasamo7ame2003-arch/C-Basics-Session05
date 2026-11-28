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

            Book Title2 = new Book();
            Title2.Title = "Python";
            Console.WriteLine(Title2.Title);
            //public allows access to data from outside the class so you can modify and print it normally
            #endregion


        }
    }
}
