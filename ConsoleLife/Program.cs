using System;


namespace ConsoleLife
{
    class Program
    {
        static void Main()
        {                       
            Console.ReadKey();
            Console.CursorVisible = false;
            Console.SetCursorPosition(0, 0);

            var gameEngine = new GameEngine
            (
                rows: 168,//установить значения соответсвующие разрешению монитора(высота)
                cols: 630,//(ширина)
                density: 2//так же требуется шрифт consolas 6 pt

            );
            while (true)
            {
                Console.Title = gameEngine.CurrentGeneration.ToString();
                var field = gameEngine.GetCurrentGeneration();
                for(int y = 0; y < field.GetLength(1); y++)
                {
                    var str = new char[field.GetLength(0)];
                    for(int x = 0; x < field.GetLength(0); x++)
                    {
                        if (field[x, y])
                            str[x] = '#';
                        else
                            str[x] = ' ';
                    }
                    Console.Write(str);
                }
                Console.SetCursorPosition(0, 0);
                gameEngine.NextGeneration();
            }

        }
    }
}