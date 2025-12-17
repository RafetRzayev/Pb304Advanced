using System.Net.Cache;
using System.Text;
using System.IO;

namespace TuplesInDotNet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var cartItems = new List<Cart>()
            { 
                new Cart("T1",12,3),
                new Cart("T2",12,5),
                new Cart("T3",12,8),
            };

            //var count = CalculateCartSummary(cartItems, out decimal totalPrice);
            //Console.WriteLine(count);
            //Console.WriteLine(totalPrice);

            //var summary = CalculateCartSummary(cartItems);
            //Console.WriteLine(summary.Count);
            //Console.WriteLine(summary.TotalPrice);

            //var summary = CalculateCartSummary(cartItems);
            //Console.WriteLine(summary.Count);
            //Console.WriteLine(summary.TotalPrice);


            //var summaryRef = CalculateCartSummaryWithRefTuple(cartItems);
            //Console.WriteLine(summaryRef);
            string path = "D:\\CodeAcademy";

            var dir = new DirectoryInfo(path);
            
            foreach (var item in dir.EnumerateFiles().OrderByDescending(x => x.CreationTime))
            {
                Console.WriteLine(item.Name);
            }
        }


        //static int CalculateCartSummary(List<Cart> cartItems, out decimal totalPrice)
        //{
        //    var count = cartItems.Sum(ci => ci.Quantity);
        //    totalPrice = cartItems.Sum(ci => ci.Price * ci.Quantity);

        //    return count;
        //}

        //static CartSummary CalculateCartSummary(List<Cart> cartItems)
        //{
        //    var count = cartItems.Sum(ci => ci.Quantity);
        //    var totalPrice = cartItems.Sum(ci => ci.Price * ci.Quantity);

        //    return new CartSummary(count, totalPrice);
        //}

        static (int Count, decimal TotalPrice) CalculateCartSummary(List<Cart> cartItems)
        {
            var count = cartItems.Sum(ci => ci.Quantity);
            var totalPrice = cartItems.Sum(ci => ci.Price * ci.Quantity);

            return (count, totalPrice);
        }

        static Tuple<int,decimal> CalculateCartSummaryWithRefTuple(List<Cart> cartItems)
        {
            var count = cartItems.Sum(ci => ci.Quantity);
            var totalPrice = cartItems.Sum(ci => ci.Price * ci.Quantity);

            return Tuple.Create(count, totalPrice);
        }
    }

    class Cart
    {
        public Cart(string productName, decimal price, int quantity)
        {
            ProductName = productName;
            Price = price;
            Quantity = quantity;
        }

        public string ProductName {  get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

    class CartSummary
    {
        public CartSummary(int count, decimal totalPrice)
        {
            Count = count;
            TotalPrice = totalPrice;
        }

        public int Count { get; set; }
        public decimal TotalPrice { get; set; }
    }

}
