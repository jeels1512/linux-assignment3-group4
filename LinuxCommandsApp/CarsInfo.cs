public class CarInfo
{
    public required string brand { get; set; }
    public required string model { get; set; }
    public required int year { get; set; }
    public required string type { get; set; }
    public required string price { get; set; }

    public void Display()
    {
        Console.WriteLine($"Brand: {brand}");
        Console.WriteLine($"Model: {model}");
        Console.WriteLine($"Year: {year}");
        Console.WriteLine($"Type: {type}");
        Console.WriteLine($"Price: {price}");
        Console.WriteLine("-------------------------------------");
    }
}
