internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("1-ci toplanani daxil edin:");
        int var1 = int.Parse(Console.ReadLine());
        Console.WriteLine("2-ci toplanani daxil edin:");
        int var2 = int.Parse(Console.ReadLine());
        Console.WriteLine("Cavab: "+ var1 + " + " + var2 +" = " + (var1+var2) );
        Console.ReadKey();



    }
}