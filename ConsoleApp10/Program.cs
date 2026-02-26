namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Myshop shop = new();

            Buyer buyer1 = new Buyer { Name = "Name1", Money = 10 };
            Buyer buyer2 = new Buyer { Name = "Name2" };
            Buyer buyer3 = new Buyer { Name = "Name3" };

            shop.Buy(buyer1, new Meat());
            shop.Buy(buyer2, new Bread());
            shop.Buy(buyer3, new Sandwich());

            shop.ProcessOrders();

            Console.ReadKey();
        }
    }
}
