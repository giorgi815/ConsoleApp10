namespace ConsoleApp10
{
    abstract class Order
    {

        public string Item { get; set; }
        public int Price { get; set; }
        public DateTime OrderDate { get; set; }


        public Order(string item, int price, DateTime orderDate)
        {
            Item = item;
            Price = price;
            OrderDate = orderDate;
        }

    }


    class Meat : Order
    {
        public Meat() : base("Meat", 40, DateTime.Now)
        {

        }
    }

    class Bread : Order
    {
        public Bread() : base("Bread", 10, DateTime.Now)
        {

        }
    }

    class Sandwich : Order
    {
        public Sandwich() : base("Sandwich", 15, DateTime.Now)
        {

        }
    }


}
