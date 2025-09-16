namespace Metodöver
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Anropa de olika överlagrade metoderna
            Console.WriteLine(FormatName("Anna", "Svensson"));
            Console.WriteLine(FormatName("Anna", "Maria", "Svensson"));
            Console.WriteLine(FormatName("Anna", "Svensson", true));
        }

        // Överlagrade metoder för att formatera namn
        static string FormatName(string firstName, string lastName)
        { // Metod 1: Förnamn och efternamn
            return $"{firstName} {lastName}";
        } // Metod 2: Förnamn, mellannamn och efternamn
        static string FormatName(string firstName, string middleName, string lastName)
        { // Metod 3: Förnamn och efternamn med valfri versal
            return $"{firstName} {middleName} {lastName}";
        } 
        static string FormatName(string firstName, string lastName, bool uppercase)
        { 
            string fullName = $"{firstName} {lastName}";
            return uppercase ? fullName.ToUpper() : fullName;
            // Om uppercase är true, returnera namnet i versaler, annars som vanligt
        }
    }
}
