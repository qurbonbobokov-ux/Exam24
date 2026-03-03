//Task1

//An interface in C# is a reference type that defines a contract a set of methods, properties, events that a class must implement.
//Contains method declarations (without implementation).
//Cannot contain fields. A class can implement multiple interfaces.

//Interface Abstract Class Contains only declarations (normally no implementation) Can contain both abstract and implemented methods Supports multiple inheritance 
//Does not support multiple inheritance 
//No constructors Can have constructors All members are public by default 
//Can have different access modifiers



//Task2
/*
Static class  show only esential parts of (method,field, constructor)
A static class:

Cannot be instantiated.

Contains only static members.

Is used for helper methods.

Example:

public static class MathHelper
{
    public static int Square(int x)
    {
        return x * x;
    }
}

*/




//Task3

/*Generics allow creating classes, methods, or interfaces with a placeholder type.
Example:
public class Box<T>
{
    public T Value { get; set; }
}

Benefits of  generics: Code reuse, Type safety

*/




//Task4

/* Enum(Enumeration) is a value type that defines a set of named constants.

enum Days
{
    Monday,
    Tuesday,
    Wednesday
}
*/





//Task5

/*
Stack<int> intStack = new Stack<int>();

try
{
    intStack.Push(10);
    intStack.Push(20);

    Console.WriteLine(intStack.Pop());
    Console.WriteLine(intStack.Peek());
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

*/



//Task6

using Exam;


ILibrary library = new Library();

try
{
    Console.Write("Id: ");
    int id = int.Parse(Console.ReadLine());

    Console.Write("Title: ");
    string title = Console.ReadLine();

    Console.Write("Author: ");
    string author = Console.ReadLine();

    library.AddBook(id, title, author);

    library.DisplayBooks();

    Console.Write("Enter author to search: ");
    string searchAuthor = Console.ReadLine();
    library.SearchByAuthor(searchAuthor);

    Console.Write("Enter id to delete: ");
    int deleteId = int.Parse(Console.ReadLine());
    library.DeleteBook(deleteId);
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}



