// See https://aka.ms/new-console-template for more information
using System.Linq;
Console.WriteLine("Hello, World!");
List<int> numbers = new[] { 1, 2, 3, 4, 5, 6 }.ToList();
var everyThird = numbers.Where((num, index) => (index + 1) % 3 == 0);
foreach (var number in everyThird)
{
    Console.WriteLine(number);
}

var nums = Enumerable.Range(1, 10);
var evens = nums.Where(nameof => nameof % 2 == 0);

foreach (var e in evens)
{
    Console.WriteLine(e);
}

var squares = nums.Select(n => n * n);
foreach (var i in squares)
{
    Console.WriteLine(i);
}

var evenSquares = nums.Where(n => n % 2 == 0).Select(n => n * n);
foreach (var i in evenSquares)
{
    Console.WriteLine(i);
}

var first = nums.First();
Console.WriteLine(first);
var firstEven = nums.First(n => n % 2 == 0);
Console.WriteLine(firstEven);
var single = nums.Single(n => n == 5);
Console.WriteLine(single);

var count = nums.Count();
Console.WriteLine(count);

var max = nums.Max();
var min = nums.Min();
var avg = nums.Average();

var orderedAsc = nums.OrderBy( n => n);
var orderedByDesc = nums.OrderByDescending(n => n);

var students = new List<Student>
{
    new Student{Name ="Selva",Grade =90},
    new Student{Name ="Janesh",Grade =100 },
    new Student{Name ="Bhavesh",Grade =100}
};

var groups = students.GroupBy(s => s.Grade);
foreach (var group in groups)
{
    Console.WriteLine($"Grade: {group.Key}");
    foreach (var student in group)
    {
        Console.WriteLine($"{student.Name}");
    }
}


var products = new List<Product>
{
    new Product{Id =1, Name ="Apple", CategoryId = 1},
    new Product{Id =2 ,Name ="Carrot",CategoryId =2}
};


var categories = new List<Category>
{
    new Category{Id = 1, Name="Fruits"},
    new Category{Id = 2, Name="Vegetables"}
};

var joined = from p in products
             join c in categories on p.CategoryId equals c.Id
             select new { p.Name, Category = c.Name };


foreach (var item in joined)
{
    Console.WriteLine($"{item.Name} - {item.Category}");
}

 var setA = new[] { 1, 2, 3, 4 };
        var setB = new[] { 3, 4, 5, 6 };

var union = setA.Union(setB);
var intersect = setA.Intersect(setB);
var except = setA.Except(setB);

foreach (var item in union)
{
    Console.WriteLine(item);
}

var listNumbers = new[] { 1, 2, 434, 44, 43, 55, 56 };
bool anyEven = listNumbers.Any(x => x % 2 == 0);
bool anyOdd = listNumbers.Any(x => x % 2 != 0);

bool allEven = listNumbers.All(x => x % 2 == 0);
bool allOdd = listNumbers.All(x => x % 2 != 0);

var paginationNumbers = new[] { 1, 2, 4, 5, 55, 53, 45, 43 };
var page = paginationNumbers.Skip(10).Take(5).ToList();

var everyThird1= paginationNumbers.Where((numbers, index) => (index + 1) % 3 == 0).ToList();


var lstEmployees = new List<Employee>()
{
    new Employee{Name="Alice",Dept="HR",Age=40},
    new Employee{Name="Bob",Dept="HR",Age=35},
    new Employee{Name="Cathy",Dept="IT",Age=45},
    new Employee{Name="Dan",Dept="IT",Age=50},
};

var result = lstEmployees
             .GroupBy(x => x.Dept)
             .Select(g => new
             {
                 Department = g.Key,
                 TopEmployee = g.OrderByDescending(e => e.Age).Take(3)

             });

foreach (var emp in result)
{
    Console.WriteLine(emp);
}


public class Student
{
    public string Name { get; set; }
    public int Grade { get; set; }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int CategoryId { get; set; }
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
}

public class Employee
{
    public string Name { get; set; }
    public string Dept { get; set; }

    public int Age { get; set; }
}