using System.Net.Http.Headers;

namespace CommonInterfaces
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////IComparable
            //Car[] cars =
            //[
            //    new Car { Id = 1, Name = "Car A", Year = 2020 },
            //    new Car { Id = 2, Name = "Car B", Year = 2018 },
            //    new Car { Id = 3, Name = "Car C", Year = 2021 },
            //];

            ////Array.Sort(cars);
            ////foreach (var i in cars)
            ////{
            ////    Console.WriteLine(i.Name);
            ////}

            ////IComparer
            //CarComparer carComparer = new CarComparer(CarComparer.SortBy.Name);
            ////Array.Sort(cars, carComparer);
            //Array.Sort(cars, (x, y)=>x.CompareTo(y));
            //foreach (var i in cars)
            //{
            //    Console.WriteLine(i.Name);
            //}

            //List<Person> people = new List<Person>
            //{
            //    new Person { Id = 1, Name = "John", Age = 30 },
            //    new Person { Id = 2, Name = "Jane", Age = 25 },
            //    new Person { Id = 3, Name = "Bob", Age = 35 }
            //};

            //var person = new Person { Id = 1, Name = "Filenkes", Age = 30 };

            //Console.WriteLine(people.Contains(person));

            var manager = new Manager { Id = 1, Name = "Kenan", Age = 30, Department = "HR" };
            var person = new Person { Id = 1, Name = "Filenkes", Age = 30, Manager = manager };
            Person person1 = (Person)person.Clone();
            manager.Name = "Ali";
            Console.WriteLine(person1.Manager.Name);
        }
    }

    public class Person : IEquatable<Person>, ICloneable
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Age { get; set; }
        public Manager Manager { get; set; } = null!;

        public object Clone()
        {
            return new Person 
            {
                Id = this.Id,
                Age = this.Age,
                Name = this.Name, 
                Manager = new Manager { Name = this.Manager.Name}
            };
        }

        public bool Equals(Person? other)
        {
            return other != null &&
                   Id == other.Id;
        }
    }

    public class Manager : Person
    {
        public string Department { get; set; } = null!;
    }

    public class Car : IComparable<Car>
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Year { get; set; }

        public int CompareTo(Car? other)
        {
            if (other == null)
            {
                return 1; // This instance is greater than null
            }

            return this.Year.CompareTo(other.Year);
        }
    }

    public class CarComparer : IComparer<Car>
    {
        public CarComparer(SortBy sortByProperty)
        {
            SortByProperty = sortByProperty;
        }

        public SortBy SortByProperty { get; set; }

        public int Compare(Car? x, Car? y)
        {
            switch(SortByProperty)
            {
                case SortBy.Id:
                    return x.Id.CompareTo(y.Id);
                case SortBy.Name:
                    return string.Compare(x.Name, y.Name);
                case SortBy.Year:
                    return x.Year.CompareTo(y.Year);
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public enum SortBy
        {
            Id,
            Name,
            Year
        }
    }
}
