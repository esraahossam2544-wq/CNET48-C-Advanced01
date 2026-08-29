// See https://aka.ms/new-console-template for more information
#region Q01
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