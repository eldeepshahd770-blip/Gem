namespace Gem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GemMember gemmember = new();
            Console.Write("Enter ID: ");
            while (!int.TryParse(Console.ReadLine(), out gemmember.id) || gemmember.id <= 0)
            {
                Console.Write("Invalid ID, try again: ");
            }
            Console.Write("Enter Name: ");
            gemmember.name = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(gemmember.name))
            {
                Console.Write("Invalid Name, try again: ");
                gemmember.name = Console.ReadLine();
            }
            Console.Write("Enter Age: ");
            while (!int.TryParse(Console.ReadLine(), out gemmember.age) || gemmember.age < 16 || gemmember.age > 50)
            {
                Console.Write("Invalid Age (16-50), try again: ");
            }
            Console.WriteLine("Choose Gender:");
            Console.WriteLine("1. Male");
            Console.WriteLine("2. Female");

            int genderChoice;
            while (!int.TryParse(Console.ReadLine(), out genderChoice) || (genderChoice != 1 && genderChoice != 2))
            {
                Console.Write("Invalid choice, try again: ");
            }
            gemmember.gender = (Gender)genderChoice;
            Console.WriteLine("Choose Membership Type:");
            Console.WriteLine("1. Standard");
            Console.WriteLine("2. Premium");

            int typeChoice;
            while (!int.TryParse(Console.ReadLine(), out typeChoice) || (typeChoice != 1 && typeChoice != 2))
            {
                Console.Write("Invalid choice, try again: ");
            }
            gemmember.membershipType = (MembershipType)typeChoice;
            gemmember.MembershipPrice = gemmember.Showprice(gemmember.membershipType);

            // ✅ Output
            Console.WriteLine("\n--- Member Info ---");
            Console.WriteLine($"ID: {gemmember.id}");
            Console.WriteLine($"Name: {gemmember.name}");
            Console.WriteLine($"Age: {gemmember.age}");
            Console.WriteLine($"Gender: {gemmember.gender}");
            Console.WriteLine($"Membership Type: {gemmember.membershipType}");
            Console.WriteLine($"Price: {gemmember.MembershipPrice}");

        }
    }
}
