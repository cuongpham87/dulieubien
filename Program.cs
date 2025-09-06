// See https://aka.ms/new-console-template for more information
class Program{
    public static void Main(string[] args)
    {
        float width;
        float height;
        Console.WriteLine("Hãy nhập giá trị chiều rộng");
        width = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Hãy nhập giá trị chiều cao");
        height = Convert.ToInt32(Console.ReadLine());
        float area = width * height;
        Console.WriteLine($"Giá trị diện tích là {area}"); 

            }
}
