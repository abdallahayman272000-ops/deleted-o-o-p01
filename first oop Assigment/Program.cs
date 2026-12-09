

using first_oop_Assigment;

DeliveryAddress address = new DeliveryAddress("shibinElkom", "Elgala", 20);
DeliveryAddress address2 = new DeliveryAddress();
address2 = address;
Console.WriteLine(address.GetFullAdress());
Console.WriteLine(address2.GetFullAdress());

address2.buldingnumber = 12;
Console.WriteLine(address.GetFullAdress());
Console.WriteLine(address2.GetFullAdress());
/////////////////////////////////////////////////////////////////////////////

DeliveryCenter center = new DeliveryCenter();

for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"Enter Shipment {i + 1}");

    Console.Write("Tracking Code: ");
    string code = Console.ReadLine();

    Console.Write("Description: ");
    string description = Console.ReadLine();

    Console.Write("Weight: ");
    double weight = double.Parse(Console.ReadLine());

    Console.Write("Delivery Fee: ");
    decimal fee = decimal.Parse(Console.ReadLine());

    Console.Write("City: ");
    string city = Console.ReadLine();

    Console.Write("Street: ");
    string street = Console.ReadLine();

    Console.Write("Building Number: ");
    int building = int.Parse(Console.ReadLine());

    DeliveryAddress addres =
        new DeliveryAddress(city, street, building);

    Shipment shipment = new Shipment(
        code, description, weight, fee, address
    );


}
