class Program
{
    private int data;

    private static int activeObjects = 0;

    public Program()
    {
        data = 0;
        activeObjects++; 

        Console.WriteLine("Constructor Called. Active objects: " + activeObjects);
    }

    ~Program()
    {
        activeObjects--;

        Console.WriteLine("Object Destroyed. Active objects: " + activeObjects);
    }

    public void set_data(int x)
    {
        this.data = x;
    }

    public void show_data()
    {
        Console.WriteLine("Data value is: " + this.data);
    }

    public static void Main(string[] args)
    {
        CreateAndUseObjects();
    
        Console.WriteLine("\n--- Forcing Garbage Collection ---");
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        Console.WriteLine("\n--- End of Main method. ---");
        Console.WriteLine("Active objects remaining: " + activeObjects);
    }

    private static void CreateAndUseObjects()
    {
        Console.WriteLine("--- Creating 3 objects ---");

        Program obj1 = new Program();
        Program obj2 = new Program();
        Program obj3 = new Program();

        Console.WriteLine("\n--- Setting data values ---");

        obj1.set_data(10);
        obj2.set_data(20);
        obj3.set_data(30);

        Console.WriteLine("\n--- Displaying data values ---");

        obj1.show_data();
        obj2.show_data();
        obj3.show_data();
    }
}
