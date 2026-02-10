


Console.WriteLine("Enter the invoice amount ");

double price = Convert.ToDouble(Console.ReadLine());



if (price < 0)
{

    Console.WriteLine("Invalid ");

}
else if (price >= 500)

{
    Console.WriteLine($" Invoice value {price}JD with  Discount 20% ");

    Console.WriteLine($"Final Price price - {price-(price * 0.20)}");
}


else if (price > 300 && price < 499)

{
    Console.WriteLine($" Invoice value {price}JD with Discount 10% ");

    Console.WriteLine($"Final Price {price - (price * 0.10)}");
}

else if (price < 300)

{
    Console.WriteLine($"Not Discount");
    Console.WriteLine($"Final Price {price}JD ");
}
