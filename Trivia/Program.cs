using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trivia
{
    internal class Program
    {
        static List<string> qwestions = new List<string>()
        {
            "qwes1",
            "qwes2",
            "qwes3",
            "qwes4",
            "qwes5",
            "qwes6",
            "qwes7",
            "qwes8",
            "qwes9",
            "qwes10"
        };
        static List<string> answers = new List<string>() 
        {
            "1. awns1\n2. awns2\n3. awns3\n. awns4",
            "2. awns1\n2. awns2\n3. awns3\n. awns4",
            "3. awns1\n2. awns2\n3. awns3\n. awns4",
            "4. awns1\n2. awns2\n3. awns3\n. awns4",
            "5. awns1\n2. awns2\n3. awns3\n. awns4",
            "6. awns1\n2. awns2\n3. awns3\n. awns4",
            "7. awns1\n2. awns2\n3. awns3\n. awns4",
            "8. awns1\n2. awns2\n3. awns3\n. awns4",
            "9. awns1\n2. awns2\n3. awns3\n. awns4",
            "10.awns1\n2. awns2\n3. awns3\n. awns4",
        };
        static List<int> corectawns = new List<int>() { 1, 1, 1, 2, 0, 2, 0, 1, 1, 2 };
        static int playerscore = 0;
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("this is my trivia, here are some qwestions");
            for (int i = 0; i < qwestions.Count; i++) 
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Questions" + (i + 1));
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(qwestions[i]);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(answers[i]);
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("Plese write your answer: 1, 2, 3");
                Console.ForegroundColor = ConsoleColor.Red;
                string correctans = Console.ReadLine();
                if (string.Equals(correctans,"1") && corectawns[i] == 0)
                {
                    playerscore++;
                }
                else if (string.Equals(correctans,"2") && corectawns[i] == 1)
                {
                    playerscore++;
                }
                else if (string.Equals(correctans,"3") && corectawns[i] == 2)
                {
                    playerscore++;
                }
            }
            Console.ForegroundColor = ConsoleColor.White;
            if (playerscore <= 3)
            {
                Console.WriteLine("Your score is: " + playerscore + "/" + qwestions.Count + "Mabey Next Time:(");
            }
            else if (playerscore <= 5)
            {
                Console.WriteLine("Your score is: " + playerscore + "/" + qwestions.Count + "Good Shot:)");
            }
            else if (playerscore <= 9)
            {
                Console.WriteLine("Your score is: " + playerscore + "/" + qwestions.Count + "Good Awnsers:}");
            }
            else if (playerscore == 10)
            {
                Console.WriteLine("Your score is: " + playerscore + "/" + qwestions.Count + "!WOW! Perfect Score:O");
            }
            Console.ForegroundColor= ConsoleColor.DarkGray;
            Console.WriteLine("Press 'q' to quit.");
            string input = Console.ReadLine();

            if (input.ToLower() == "q")
            {
                Environment.Exit(0); 
            }
        }
    }
}
