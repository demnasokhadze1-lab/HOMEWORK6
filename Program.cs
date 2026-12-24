namespace HomeWork6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region #1
            Console.WriteLine("input a radius: ");
            var isRadius = int.TryParse(Console.ReadLine(), out int radius);
            var bigSquareLength = radius * 2;
            var SmallSquareDiagonal = radius * 2;
            var root = Math.Sqrt(2);
            var smallSquareLength = SmallSquareDiagonal / root;
            var substraction = Math.Round((double)(bigSquareLength * bigSquareLength - smallSquareLength * smallSquareLength));
            Console.WriteLine($"Output: {substraction}");

            #endregion 



            #region#2
            Console.WriteLine("input a number: ");
            var userInput = int.TryParse(Console.ReadLine(), out int result);
            var jackpotArray = new string[result];
            var symbols = new string[] { "@", "X", "S" };
            Random random = new Random();
            var isJackpot = false;
            for (int i = 0; i < result; i++)
            {
                int randomIndex = random.Next(symbols.Length - 1);
                jackpotArray[i] = symbols[randomIndex];
            }
            for (int i = 0; i < jackpotArray.Length; i++)
            {
                Console.WriteLine(jackpotArray[i]);
                if (jackpotArray[i] == jackpotArray[0])
                {
                    isJackpot = true;
                }
                else
                {
                    isJackpot = false;
                }
            }

            if (isJackpot)
            {
                Console.WriteLine("yes");
            }
            else
            {
                Console.WriteLine("no");
            }
            #endregion


            #region #3
            var statistic = new int[3];
            Console.WriteLine("wins: ");
            var a = int.TryParse(Console.ReadLine(), out int wins);
            Console.WriteLine("ties: ");
            var b = int.TryParse(Console.ReadLine(), out int ties);
            Console.WriteLine("loses: ");
            var c = int.TryParse(Console.ReadLine(), out int loses);
            
            Console.WriteLine($"wins - {wins}, ties - {ties}, loses - {loses}");
            var points = wins * 3 + ties * 1 + loses * 0;
            Console.WriteLine($"points: {points}");
            #endregion


            #region #4
            var hourRate = 10;
            var overTimeRate = 5;
            var weekDays = new string[] { "monday", "tuesday", "wednesday", "thursday", "friday", "saturday", "sunday" };
            var hourArray = new int[7];
            var overTimeArray = new int[7];
            var weekIncome = 0;

            for (int i = 0; i <= 6; i++)
            {
                Console.WriteLine($"how many hours did he work on {weekDays[i]}");
                var x = int.TryParse(Console.ReadLine(), out int hours);
                hourArray[i] = hours;
                if (hourArray[i] > 8)
                {
                    overTimeArray[i] = hourArray[i] - 8;
                }
                hourArray[i] -= overTimeArray[i];
                if (i <= 4)
                {
                    weekIncome += hourArray[i] * hourRate + overTimeArray[i] * overTimeRate;
                }
                else
                {
                    weekIncome += 2 * (hourArray[i] * hourRate + overTimeArray[i] * overTimeRate);
                }
            }

            Console.WriteLine($"week income: {weekIncome}");

            #endregion


            #region #5
            var kilometers = new int[7];
            var improvedIndex = -1;
            var improvedCount = 0;


            for (int i = 0; i < kilometers.Length; i++)
            {
                Console.WriteLine($"how many kms giorgi did run on {i + 1} day");
                var kms = int.TryParse(Console.ReadLine(), out int kilometer);
                kilometers[i] = kilometer;
                if (i == 1 && (kilometers[i] > kilometers[i - 1]))
                {
                    improvedIndex = 1;
                    improvedCount++;
                }
                else if ((i > 1) && (kilometers[i] > kilometers[improvedIndex]))
                {
                    improvedIndex = i;
                    improvedCount++;
                }
            }
            Console.WriteLine($"giorgi improved {improvedCount} times");

            #endregion

            #region #6
            var words = new string[] { "Hello", "world", "Programing", "Communication" };

            Console.WriteLine("N =");
            var size = int.TryParse(Console.ReadLine(), out int n);

            foreach (var word in words)
            {
                if (word.Length == n)
                {
                    Console.WriteLine(word);
                }
            }
            #endregion
        }
    }
}
