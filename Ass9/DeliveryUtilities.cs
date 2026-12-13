public static class DeliveryUtilities
{
    public static void PrintSeparator(char symbol = '=')
    {
        Console.WriteLine(new string(symbol, 40));
    }

    public static void PrintSystemTitle()
    {
        PrintSeparator();
        Console.WriteLine("Smart Delivery Management System");
        PrintSeparator();
    }
}