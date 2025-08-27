// See https://aka.ms/new-console-template for more information
class Program{
    public static void Main(string[] args)
    {
        DateTime datetime = new DateTime(); 
        Console.WriteLine($"{datetime.Hour}{datetime.Minute}{datetime.Second}");
    }
}
