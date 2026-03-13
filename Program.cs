namespace Shortname
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("\nEnter a first name! ");
            string firstname = Console.ReadLine();
            
            Console.Write("\nEnter a last name! ");
            string lastname = Console.ReadLine();

            char shortFirstname = firstname[0];

            string shortLastname = "";

            if (lastname.Length >= 4)
            {
                shortLastname = lastname.Substring(0, 4);
            }
            else
            {
                shortLastname = lastname;
            }

            Console.WriteLine("\nFirst name = " + firstname);
            Console.WriteLine("Last name = " + lastname);
            Console.WriteLine("Short name = " + shortFirstname + ". " + shortLastname);
        }
    }
}
