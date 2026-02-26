using System.Security;

namespace ConsoleApp10
{
    abstract class Shop
    {
        public List<Order> order { get; } = new List<Order>
        {
            new Meat(),
            new Bread(),
            new Sandwich()
        };


        public Queue<Order> OrderQueue { get; } = new Queue<Order>();

        public void Buy(Buyer buyer, Order order)
        {
            if (buyer.Money >= order.Price)
            {
                buyer.Money -= order.Price;
                order.OrderDate = DateTime.Now;
                buyer.Order = order;

                OrderQueue.Enqueue(order);

                Console.WriteLine($"{buyer.Name} ordered {order.Item}");
            }
            else
            {
                Console.WriteLine($"{buyer.Name} doesn't have enough money");
            }
        }

        public void ProcessOrders()
        {
            Console.WriteLine("\nProcessing orders...\n");

            string filePath = @"../../..result.txt";
            File.WriteAllText(filePath, "");

            while (OrderQueue.Count > 0)
            {
                Order currentOrder = OrderQueue.Dequeue();
                string log = $"Preapearing {currentOrder.Item} orderd at {currentOrder.OrderDate}";

                Console.WriteLine(log);

                File.WriteAllText(filePath, log + Environment.NewLine);
            }
        }


    }

    class Myshop : Shop
    {

    }

}
