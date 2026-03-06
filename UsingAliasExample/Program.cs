//creating alias name;
//Syntax:using aliasname=namespacename;
using i = India;
using p = Pakisthan;

namespace India
{
    class Hyderabad
    {
        public void City()
        {
            System.Console.WriteLine("India.Hyderabad");
        }
    }
}

namespace Pakisthan
{
    class Hyderabad
    {
        public void City()
        {
            System.Console.WriteLine("Pakisthan.Hyderabad");
        }
    }
}

namespace UsingAliasExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            i.Hyderabad h1 = new i.Hyderabad();
            p.Hyderabad h2 = new p.Hyderabad();

            h1.City();
            h2.City();

            System.Console.ReadKey();
        }
    }
}
