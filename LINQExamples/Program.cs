
namespace LINQExamples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Func<int, int> func = Square;
            //IEnumarable LINQ extension methods
            int[] numbers = { 1, 2, 3, 4, 5 };
            //var squareNumberWithQuery = from n in numbers
            //                            select n * n;
            //var squaredNumbers = numbers.Select(n => n * n);

            //var anonymType = numbers.Select(n => new { Number = n, Square = n * n });

            //foreach (var item in anonymType)
            //{
            //    Console.WriteLine($"{item.Number}-{item.Square}");
            //}

            //var evenNumbers = numbers.MySelect(x=>x*x*x);

            //foreach (var item in evenNumbers)
            //{
            //    Console.WriteLine(item);
            //}

            var people = new List<Person>
            {
                new Person
                {
                    Id = 1,
                    Name = "John",
                    Children = new List<Person>
                    {
                        new Person
                        {
                            Id = 1, Name = "Test1"
                        }
                    }
                },
                new Person
                {
                    Id = 1,
                    Name = "Whick",
                    Children = new List<Person>
                    {
                        new Person
                        {
                            Id = 1, Name = "Test2"
                        },
                        new Person
                        {
                            Id = 1, Name = "Test4"
                        }
                    }
                },
                new Person
                {
                    Id = 1,
                    Name = "John",
                    Children = new List<Person>
                    {
                        new Person
                        {
                            Id = 1, Name = "Test3"
                        }
                    }
                },
            };
            //var children = people.SelectMany(p => p.Children.Select(x => new { x.Name }));

            //foreach (var item in children)
            //{
            //    Console.WriteLine(item.Name);
            //}


            //var firstEvenNumber = numbers.FirstOrDefault(x => x % 2 == 0);
            //var firstWithSingleOr = numbers.SingleOrDefault(x => x % 2 == 0); exception happened if sequence has one more element

            //Console.WriteLine(firstEvenNumber);
            //Console.WriteLine(numbers.MyLastOrDefault(x => x > 4));
            Dictionary<string, int> dict = new Dictionary<string, int>();

            //foreach (var item in people)
            //{
            //    if (dict.TryGetValue(item.Name, out int value))
            //    {
            //        dict[item.Name] = value + 1;
            //    }
            //    else
            //    {
            //        dict.Add(item.Name, 1);
            //    }
            //}

            //foreach (var item in dict)
            //{
            //    Console.WriteLine($"{item.Key} -- {item.Value}");
            //}

            people.GroupBy(x => x.Name)
                .Select(g => new { g.Key, ChildNames = g.SelectMany(x => x.Children.Select(y => y.Name)) })
                .ToList()
                .ForEach(x => 
                {
                    Console.WriteLine($"{x.Key}");

                    x.ChildNames.ToList().ForEach(x => Console.WriteLine(x));
                });

        }

        public class Person
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public List<Person> Children { get; set; } = new List<Person>();
        }    
    }

    public static class MyExtension
    {
        public static T MySingleOrDefault<T>(this IEnumerable<T> source, Func<T, bool> predicate, T defaultValue = default)
        {
            T result = defaultValue;
            int count = 0;

            foreach (var item in source)
            {
                if (predicate(item))
                {
                    count++;
                    result = item;
                }

                if (count == 2)
                {
                    throw new Exception("More than one element");
                }
            }

            return result;
        }
   
    
        public static T MyLastOrDefault<T>(this IEnumerable<T> source, Func<T, bool> predicate, T defaultValue = default)
        {
            T result = defaultValue;
            foreach (var item in source)
            {
                if (predicate(item))
                {
                    result = item;
                }
            }

            return result;
        }
    }

}
