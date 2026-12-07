class Program
{
    static void Main()
    {
        MyList<int> list = new MyList<int>();

        list.Add(10);
        list.Add(20);
        list.Add(30);
        list.Add(40);
        list.Add(50);

        Console.WriteLine(list.Size);
        Console.WriteLine(list.Capacity);

        list.Erase(1);

        for (int i = 0; i < list.Size; i++)
        {
            Console.WriteLine(list[i]);
        }
    }
}