using System.Text.Json;

class Program
{
    static void Main(string[] args)
    {
        string jsonData = File.ReadAllText("cars.json");
        var carList = JsonSerializer.Deserialize<List<CarInfo>>(jsonData);

        foreach (var car in carList)
        {
            car.Display();
        }
    }
}
