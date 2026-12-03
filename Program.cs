namespace task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            decimal smallPrice = 25m;
            decimal largePrice = 35m;
            decimal taxRate = 0.06m;

            Console.WriteLine("Enter number of small carbets: ");
            int smallcount =
                Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter number of Large caarbets");
            int largeCount =
                Convert.ToInt32(Console.ReadLine());

            decimal cost = (smallcount * smallPrice) +(largeCount * largePrice);

            decimal tax = cost * taxRate;

            decimal total = tax * taxRate;

            Console.WriteLine("Estimate for carbet Cleaning service");


            Console.WriteLine($"price per small carpet: ${smallPrice}");

            Console.WriteLine($"price per large carpet: ${largePrice}");

            Console.WriteLine($"cost : ${cost: 0:00}");
            Console.WriteLine($"tax: ${tax:0.00}");



            Console.WriteLine($"Totalestimate : ${total:0.00}");

            Console.WriteLine("This estimate is valid for 30 days.");


        } 
    }
}
