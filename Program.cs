namespace EnkelMatte
{
    public class Program
    {
        static void Main(string[] args)
        {

            // Be användaren skriva första talet
            Console.WriteLine("Skriv ett tal:");
            int tal1 = Convert.ToInt32(Console.ReadLine());

            // Be användaren skriva andra talet
            Console.WriteLine("Skriv ett till tal:");
            int tal2 = Convert.ToInt32(Console.ReadLine());

            //  Räkna ut summan
            int sum = tal1 + tal2;

            //  Räkna ut produkten (multiplikation)
            int product = tal1 * tal2;

            // Skriv ut både summan och produkten
            Console.WriteLine("Summan blir: " + sum);
            Console.WriteLine("Produkten blir: " + product);
        }
    }
}
            
        
    

