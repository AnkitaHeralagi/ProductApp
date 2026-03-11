using System;
class Program
{
    static void Main()
    {
        ItemModel item1 = new ItemModel(101, "Wireless Mouse", 1500, 10);
        ItemModel item2 = new ItemModel(102, "Mechanical Keyboard", 4500, 15);

        item1.ShowDetails();
        Console.WriteLine("---------------------------------");
        item2.ShowDetails();
    }
}