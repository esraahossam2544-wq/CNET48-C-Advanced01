// See https://aka.ms/new-console-template for more information
#region Q01
using System.Numerics;
using System.Runtime.Intrinsics.X86;
using static System.Runtime.InteropServices.JavaScript.JSType;

//A generic class is a class that can work with any data type,
//    where the type is specified as a parameter (usually written as T)
//    when the class is used, instead of being fixed at design time
//Why use generics?

//1-Type Safety: Errors are caught at compile time instead of runtime
//    (unlike using object, which can cause InvalidCastException).
//2-Code Reusability: You write the logic once and reuse it with any type, instead of writing a separate class for int, string, etc.
//3-Performance: No boxing / unboxing overhead like when using object for value types (e.g., int, double).
#endregion
#region Q02
//public class Container<T>
//{
//    private List<T> items = new List<T>();

//    public void Add(T item)
//    {
//        items.Add(item);
//    }

//    public T Get(int index)
//    {
//        return items[index];
//    }
//}
//Container<string> container = new Container<string>();
//container.Add("Book");
//container.Add("Pen");

//Console.WriteLine(container.Get(0)); // Book
//Console.WriteLine(container.Get(1));
#endregion
#region Q03
//Multiple type parameters mean a generic class or method can accept more than one type placeholder at the same time,
// separated by commas (e.g., <TKey, TValue>),
// allowing different parts of the class to use different types.
//public class Pair<TKey, TValue>
//{
//    public TKey Key { get; set; }
//    public TValue Value { get; set; }

//    public Pair(TKey key, TValue value)
//    {
//        Key = key;
//        Value = value;
//    }

//    public override string ToString()
//    {
//        return "Key: " + Key + ", Value: " + Value;
//    }
//}
//Pair<string, int> pair = new Pair<string, int>("Age", 25);
//Console.WriteLine(pair);   // Key: Age, Value: 25
#endregion
#region Q04
//A generic method is a method that has its own type parameter, 
//    independent of whether the class it belongs to is generic or not. This lets a single method work with any data type.

//public class Utility
//{
//    public void Swap<T>(ref T a, ref T b)
//    {
//        T temp = a;
//        a = b;
//        b = temp;
//    }
//}

//Utility u = new Utility();

//int x = 5, y = 10;
//u.Swap<int>(ref x, ref y);
//Console.WriteLine(x + " " + y);   // 10 5

//string s1 = "Hello", s2 = "World";
//u.Swap<string>(ref s1, ref s2);
//Console.WriteLine(s1 + " " + s2); // World HellO
#endregion
#region Q05
//Since we're comparing values,
//    T must implement IComparable<T> (a constraint, which will be covered more in later questions).
//public class Utility
//{
//    public T FindMax<T>(T[] items) where T : IComparable<T>
//    {
//        T max = items[0];

//        for (int i = 1; i < items.Length; i++)
//        {
//            if (items[i].CompareTo(max) > 0)
//                max = items[i];
//        }

//        return max;
//    }
//}
//Utility u = new Utility();

//int[] numbers = { 3, 7, 2, 9, 4 };
//Console.WriteLine(u.FindMax(numbers));   // 9
//string[] names = { "Ahmed", "Zeinab", "Mona" };
//Console.WriteLine(u.FindMax(names));     // Zeinab

//Why where T : IComparable<T>? Because inside the method we call CompareTo(), which only exists on types that implement IComparable<T>.
//    Without this constraint, the compiler wouldn't know that T has a CompareTo method.
#endregion
#region Q06
//A generic interface is an interface that has a type parameter,
//    allowing it to define a contract (a set of methods) that works with any data type, 
//    while each implementing class specifies the concrete type it uses.

//csharp
//public interface IRepository<T>
//{
//    void Add(T item);
//    T GetById(int id);
//    List<T> GetAll();
//    void Delete(int id);
//}

//Example implementation:

//csharp
//public class StudentRepository : IRepository<Student>
//{
//    private List<Student> students = new List<Student>();

//    public void Add(Student item)
//    {
//        students.Add(item);
//    }

//    public Student GetById(int id)
//    {
//        return students.FirstOrDefault(s => s.Id == id);
//    }

//    public List<Student> GetAll()
//    {
//        return students;
//    }

//    public void Delete(int id)
//    {
//        Student s = GetById(id);
//        if (s != null)
//            students.Remove(s);
//    }
//}

//Why use it? So you can build a repository pattern that works generically with any entity 
//    (Student, Shipment, Customer...) without rewriting the same CRUD logic for each one.
#endregion
#region Q07
//The struct constraint restricts the generic type parameter T to be a value type only (like int, double, bool, or any custom struct).
//    It cannot be used with reference types like string or classes.

//csharp
//public class Container<T> where T : struct
//{
//    public T Value { get; set; }

//    public void Show()
//    {
//        Console.WriteLine("Value: " + Value);
//    }
//}


//Container<int> c1 = new Container<int>();
//c1.Value = 10;      

//Container<DeliveryAddress> c2 = new Container<DeliveryAddress>();  

//Container<string> c3 = new Container<string>();  

//Why use it? Useful when you specifically need value-type behavior (e.g., no null values, 
//    copy-by - value semantics), such as with numeric calculations or structs.
#endregion
#region Q08
//The class constraint restricts T to be a reference type only 
//    (like string, arrays, or any custom class). It cannot be used with value types like int or struct.

//csharp
//public class Repository<T> where T : class
//{
//    public T Item { get; set; }

//    public bool IsNull()
//    {
//        return Item == null;
//    }
//}

//Usage:

//Repository<Customer> r1 = new Repository<Customer>();
//r1.Item = null;              // ✅ Valid - reference types can be null

//Repository<int> r2 = new Repository<int>();  // ❌ Error! int is a value type, not a class

//Why use it? Useful when your logic depends on reference-type behavior,
//    such as checking for null or working with objects that live on the heap.
#endregion
#region Q09
//The new() constraint requires T to have a public parameterless constructor,
//    so you can safely create new instances of it inside the generic class/ method using new T().

//public class Factory<T> where T : new()
//{
//    public T CreateInstance()
//    {
//        return new T();
//    }
//}

//public class Student
//{
//    public string Name { get; set; } = "Unknown";
//}

//Factory<Student> factory = new Factory<Student>();
//Student s = factory.CreateInstance();
//Console.WriteLine(s.Name);   // Unknown

//If Student only has a constructor with parameters and no parameterless one, this would give a compile-time error:


//public class Student
//{
//    public Student(string name) { }   // no parameterless constructor
//}

//Factory<Student> factory = new Factory<Student>();  // ❌ Error! Student has no new()

//Why use it? 
//    Useful in factory patterns, or anywhere the generic class needs to create default instances of T internally.
#endregion
#region Q10
// What is the interface constraint? Write an example

//The interface constraint requires T to implement a specific interface. This guarantees that T has all the methods/properties defined in that interface, so you can safely call them inside the generic class or method.

//csharp
//public interface IPrintable
//{
//    void Print();
//}

//public class Printer<T> where T : IPrintable
//{
//    public void PrintItem(T item)
//    {
//        item.Print();   // safe to call because T is guaranteed to implement IPrintable
//    }
//}

//Usage:

//csharp
//public class Invoice : IPrintable
//{
//    public void Print()
//    {
//        Console.WriteLine("Printing Invoice...");
//    }
//Console.WriteLine("Printing Invoice...");
//    }
//}

//Printer<Invoice> printer = new Printer<Invoice>();
//printer.PrintItem(new Invoice());   // Printing Invoice...
//csharp
//Printer<int> p2 = new Printer<int>();  // ❌ Error! int does not implement IPrintable

//Why use it? So the generic class can call specific methods on T with confidence, without needing to know the concrete type.
#endregion
#region Q11
//What is the base class constraint? Write an example

//The base class constraint requires T to be the specified class or a class derived from it.
//                                                                                  This lets the generic class/ method use members defined in that base class.

//csharp
//public class Person
//{
//    public string Name { get; set; }

//    public void ShowName()
//    {
//        Console.WriteLine("Name: " + Name);
//    }
//}

//public class PersonProcessor<T> where T : Person
//{
//    public void Process(T person)
//    {
//        person.ShowName();   // safe because T is guaranteed to be Person or derived from it
//    }
//}

//Usage:

//csharp
//public class Student : Person
//{
//}

//PersonProcessor<Student> processor = new PersonProcessor<Student>();
//processor.Process(new Student { Name = "Ahmed" });   // Name: Ahmed
//csharp
//PersonProcessor<string> p2 = new PersonProcessor<string>(); // ❌ Error! string is not Person

//Why use it? Useful when you want the generic type to guarantee access to shared members from a specific base class hierarchy.
#endregion
#region Q12
// How do you apply multiple constraints? Write an example

//You apply multiple constraints on the same type parameter by separating them with commas after where T :. The order has rules: class/struct (if present) comes first, then base class, then interfaces, and new() must always come last.

//csharp
//public class Person
//{
//    public string Name { get; set; }
//}

//public interface IPrintable
//{
//    void Print();
//}

//public class Processor<T> where T : Person, IPrintable, new()
//{
//    public T CreateAndProcess()
//    {
//        T obj = new T();          // allowed because of new()
//        obj.Print();               // allowed because of IPrintable
//        return obj;
//    }
//}

//Usage:

//csharp
//public class Student : Person, IPrintable
//{
//    public void Print()
//    {
//        Console.WriteLine("Student: " + Name);
//    }
//}

//Processor<Student> proc = new Processor<Student>();
//proc.CreateAndProcess();   // Student:

//Why use it? Combining constraints lets you guarantee multiple capabilities on T at once (e.g., must inherit from a class, implement an interface, AND have a parameterless constructor).
#endregion
#region Q13
Q13: What does the 'default' keyword do in generics?

The default keyword returns the default value of a generic type T, since you cannot use a literal like 0 or null directly in generic code (because T could be a value type or a reference type).

csharp
public class Container<T>
{
    public T GetDefault()
    {
        return default(T);   // or simply: return default;
    }
}

Usage:

csharp
Container<int> c1 = new Container<int>();
Console.WriteLine(c1.GetDefault());     // 0

Container<string> c2 = new Container<string>();
Console.WriteLine(c2.GetDefault());     // null (prints empty line)

Container<bool> c3 = new Container<bool>();
Console.WriteLine(c3.GetDefault());     // False

Why use it? Because T could be int (default 0), bool (default false), a struct (default with all fields zeroed), or a reference type (default null) — default(T) works correctly for all of them without knowing the type in advance.

Q14: Write a SafeList < T > that returns default when the index is invalid
csharp
public class SafeList<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        if (index < 0 || index >= items.Count)
            return default(T);

        return items[index];
    }
}

Usage:

csharp
SafeList<int> list = new SafeList<int>();
list.Add(10);
list.Add(20);

Console.WriteLine(list.Get(0));   // 10
Console.WriteLine(list.Get(5));   // 0 (invalid index, returns default(int))

SafeList<string> nameList = new SafeList<string>();
nameList.Add("Ahmed");

Console.WriteLine(nameList.Get(3)); // null (invalid index, returns default(string))

Why use default(T) here? Because SafeList<T> doesn't know in advance whether T will be int, string, or a custom class, so it needs a type-safe way to return "nothing" for an invalid index regardless of the type.
#endregion
#region Q15
    Q15: What is covariance? Explain the 'out' keyword

Covariance allows you to use a more derived type than originally specified, when working with generic interfaces or delegates. It means a generic type I<Derived> can be treated as I<Base>. This only works with return types (output positions), marked using the out keyword.

csharp
public interface IProducer<out T>
{
    T GetItem();
}

public class AnimalProducer : IProducer<Animal>
{
    public Animal GetItem() { return new Animal(); }
}

public class DogProducer : IProducer<Dog>
{
    public Dog GetItem() { return new Dog(); }
}

Usage:

csharp
IProducer<Dog> dogProducer = new DogProducer();
IProducer<Animal> animalProducer = dogProducer;   // ✅ Valid because of 'out' (covariance)

Animal a = animalProducer.GetItem();   // returns a Dog, treated as Animal

Why out? It tells the compiler that T is only used in output positions (return values), never as input, so it's safe to treat IProducer<Dog> as IProducer<Animal> (since a Dog "is-an" Animal).

Q16: What is contravariance? Explain the 'in' keyword

Contravariance is the opposite of covariance: it allows you to use a less derived (more general) type than originally specified. It only works with parameter types (input positions), marked using the in keyword.

csharp
public interface IConsumer<in T>
{
    void Process(T item);
}

public class AnimalConsumer : IConsumer<Animal>
{
    public void Process(Animal item)
    {
        Console.WriteLine("Processing animal: " + item);
    }
}

Usage:

csharp
IConsumer<Animal> animalConsumer = new AnimalConsumer();
IConsumer<Dog> dogConsumer = animalConsumer;   // ✅ Valid because of 'in' (contravariance)

dogConsumer.Process(new Dog());   // works because AnimalConsumer can handle any Animal, including Dog

Why in? It tells the compiler that T is only used in input positions (method parameters), never returned, so it's safe to treat IConsumer<Animal> as IConsumer<Dog> (since anything that can process any Animal can definitely process a Dog).

Q17: What is the difference between covariance and contravariance?
	Covariance (out)	Contravariance (in)
Direction	More derived → less derived (Base)	Less derived (Base) → more derived
Used for	Return types (output)	Parameter types (input)
Keyword	out	in
Example	IProducer<Dog> can be used as IProducer<Animal>	IConsumer<Animal> can be used as IConsumer<Dog>
Real example in .NET	IEnumerable<out T>	IComparer<in T>, Action<in T>

Simple way to remember it: Covariance flows "up" the inheritance chain when producing/returning data. Contravariance flows "down" the inheritance chain when consuming/accepting data.

Q18: How do static members work in generic types?

Each closed generic type (a generic type with a specific type argument, like Container<int> or Container<string>) has its own separate copy of static members.Static fields are not shared across different type parameters.

csharp
public class Counter<T>
{
    public static int Count = 0;

    public Counter()
    {
        Count++;
    }
}

Usage:

csharp
new Counter<int>();
new Counter<int>();
new Counter<string>();

Console.WriteLine(Counter<int>.Count);      // 2
Console.WriteLine(Counter<string>.Count);   // 1

Why? Because Counter<int> and Counter<string> are treated as completely different types at runtime (this is called "closed generic types"), each with its own static state, even though they come from the same generic class definition.

Q19: How can you inherit from a generic class?

You can inherit from a generic class in two main ways:

1.Specify a concrete type (close the generic type):

csharp
public class Container<T>
{
    public T Value { get; set; }
}

public class IntContainer : Container<int>   // T is fixed to int
{
    public void PrintValue()
    {
        Console.WriteLine(Value);
    }
}

2.Keep it generic(pass the type parameter forward):

csharp
public class SpecialContainer<T> : Container<T>   // T stays generic
{
    public void Show()
    {
        Console.WriteLine("Value: " + Value);
    }
}

Usage:

csharp
IntContainer c1 = new IntContainer();
c1.Value = 10;

SpecialContainer<string> c2 = new SpecialContainer<string>();
c2.Value = "Hello";

Why two ways? Sometimes you want to lock the type to something specific (IntContainer), and sometimes you want to keep the flexibility and let the child class stay generic too(SpecialContainer<T>).

Q20: Complete Exercise -Create a generic Cache < TKey, TValue> with Add, Get, Remove, Contains, and expiration support
csharp
public class Cache<TKey, TValue>
{
    private class CacheItem
    {
        public TValue Value { get; set; }
        public DateTime ExpiryTime { get; set; }
    }

    private Dictionary<TKey, CacheItem> items = new Dictionary<TKey, CacheItem>();

    // Add: stores a value with an expiration duration
    public void Add(TKey key, TValue value, TimeSpan expiration)
    {
        CacheItem item = new CacheItem
        {
            Value = value,
            ExpiryTime = DateTime.Now.Add(expiration)
        };

        items[key] = item;
    }

    // Get: returns the value if it exists and hasn't expired, otherwise default
    public TValue Get(TKey key)
    {
        if (Contains(key))
            return items[key].Value;

        return default(TValue);
    }

    // Contains: checks if the key exists AND hasn't expired
    public bool Contains(TKey key)
    {
        if (!items.ContainsKey(key))
            return false;

        if (DateTime.Now > items[key].ExpiryTime)
        {
            items.Remove(key);   // auto-remove expired item
            return false;
        }

        return true;
    }

    // Remove: manually removes an item
    public void Remove(TKey key)
    {
        if (items.ContainsKey(key))
            items.Remove(key);
    }
}

Usage:

csharp
Cache<string, string> cache = new Cache<string, string>();

cache.Add("user1", "Ahmed", TimeSpan.FromSeconds(5));

Console.WriteLine(cache.Contains("user1"));   // True
Console.WriteLine(cache.Get("user1"));         // Ahmed

Thread.Sleep(6000);   // wait 6 seconds

Console.WriteLine(cache.Contains("user1"));   // False (expired)
Console.WriteLine(cache.Get("user1"));         // null (default(string))

Key design points:

Dictionary<TKey, CacheItem> is used internally to store both the value and its expiration time together.
Contains() automatically removes expired items when checked (a common caching technique called "lazy expiration").
Get() relies on Contains() to avoid duplicating the expiration-check logic.
default(TValue) (from Q13) is used to safely return "nothing" when the value doesn't exist or has expired.
    #endregion




