class Program
{
    static void Main()
    {
        GameTimer timer = new GameTimer(3);
        
        static void showMessage()
        {
            Console.WriteLine("Время вышло!");
        }

        timer.TimeUp += showMessage;
        
        timer.Tick();
        timer.Tick();
        timer.Tick();
    }
}