namespace LinqMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<A> listA = new List<A>
            {
                new A { Id = 1, Name = "Alice" },
                new A { Id = 2, Name = "Bob" },
                new A { Id = 3, Name = "Charlie" }
            };

            //List<B> listB = new List<B>();

            //foreach (var item in listA)
            //{
            //    listB.Add(new B { Id = item.Id, Title = item.Name });
            //}

            List<B> listB = listA.Select(item => new B { Id = item.Id, Title = item.Name }).ToList();

        }
    }

    class A
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    class B
    {
        public int Id { get; set; }
        public string Title { get; set; }
    }
}
