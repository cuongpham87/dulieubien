// See https://aka.ms/new-console-template for more information
using System.Text.RegularExpressions;

class Program{
    public static void Main(string[] args)
    {
        Console.WriteLine("Nhập bán kính hình tròn");
        Double R = Convert.ToDouble(Console.ReadLine());
        Double area = Math.PI * R * R;
        Double pre = 2 * Math.PI * R; 
        Console.WriteLine($"Chu vi của hình tròn là{area}");
        Console.WriteLine($"Diện tích của hình tròn là {pre}"); 
         


            }
}
