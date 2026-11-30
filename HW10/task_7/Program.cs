class Program
{
    static List<int> Filter(List<int> numbers, Predicate<int> condition)
    {
        List<int> list = new List<int>();

        foreach (int number in numbers)
        {
            if (condition(number))
            {
                list.Add(number);
            }
        }

        return list;
    }
    
    static void Main()
    {
        List<int> numbers = new List<int>()
        {
            1, 2, 3, 4, 5, 6, 7, 8, 9, 10
        };
        
        List<int> even = Filter(numbers, i => i % 2 == 0);
        List<int> greater = Filter(numbers, i => i > 5);
        
        Console.WriteLine(string.Join(", ", even));
        Console.WriteLine(string.Join(", ", greater));
        
        
    }
}