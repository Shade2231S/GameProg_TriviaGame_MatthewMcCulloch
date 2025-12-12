using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trivia
{
    internal class Program
    {
        static List<string> qwestions = new List<string>()
        {
            "Question1: What is the average lifespan of a cat",
            "Question2:What is the scientific name of a cat",
            "Question3:Which breed of cat is hairless",
            "Question4:What is a groupof kittins called",
            "Question5:How many toes does a cat have",
            "Question6:Which sense is most developed in cats",
            "Question7:Which ancient civilization worshipped cats",
            "Question8:What is the purpose of a cats whiskers",
            "Question9:What is the term for a cats rough tongue",
            "Question10:What is the most common coat patteran on cats"
        };
        static List<string> answers = new List<string>() 
        {
            "1. 5-7 ys\n2. 12-16 ys\n3. 20-25 ys\n4. 30-35 ys",
            "2. felis leo\n2. panthera tigeris\n3. felis lumpus\n4. felis cactus",
            "3. sphynx\n2. marin coon\n3. siamese\n4. persian",
            "4. a pack\n2. a pride\n3. a litter\n4. a clutch",
            "5. 18\n2. 16\n3. 22\n4. 20",
            "6. taste\n2. touch\n3. hearing\n4. smell",
            "7. egyptions\n2. romans\n3. greeks\n4. vikins",
            "8. to keep balence\n2. to sense surroundings and measure spaces\n3. to attract mates\n4. to store food",
            "9. follicles\n2. papillae\n3. keratin\n4. dermis",
            "10.tortoiseshell\n2. calico\n3. solid black\n4. tabby",
        };
        static List<int> corectawns = new List<int>() { 1, 4, 0, 2, 0, 2, 0, 1, 1, 4 };
        static int playerscore = 0;
        static void Main(string[] args)
        {
#region
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("this is my Cat related trivia, here are some Questions");
            for (int i = 0; i < qwestions.Count; i++) 
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Questions" + (i + 1));
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(qwestions[i]);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(answers[i]);
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("Plese write your answer: 1, 2, 3, 4");
                Console.ForegroundColor = ConsoleColor.Red;
                string correctanswers = Console.ReadLine();
                if (string.Equals(correctanswers,"1") && corectawns[i] == 0)
                {
                    playerscore++;
                }
                else if (string.Equals(correctanswers,"2") && corectawns[i] == 1)
                {
                    playerscore++;
                }
                else if (string.Equals(correctanswers,"3") && corectawns[i] == 2)
                {
                    playerscore++;
                }
                else if (string.Equals(correctanswers, "4") && corectawns[i] == 4)
                {
                    playerscore++;
                }
                else if (string.Equals(correctanswers,"nah id win"))
                {
                    Console.WriteLine("Your score is: " + playerscore + "/" + qwestions.Count + "ok you win");
                    Console.ForegroundColor = ConsoleColor.Gray;
                    Console.WriteLine("type 'q' to quit or r to restart(couddent get restart to work)");
                    string inpu = Console.ReadLine();

                    if (inpu.ToLower() == "q")
                    {
                        Environment.Exit(0);
                    }
                    //else if (inpu.ToLower() == "r")
                    //{

                    //}
                    else
                    {
                        Console.WriteLine("invalid input");
                    }
                }
                else
                {
                    Console.WriteLine("wrong Input: no score");                   
                }
            }
            #endregion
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
            Console.ForegroundColor= ConsoleColor.Gray;
            Console.WriteLine("type 'q' to quit or r to restart(couddent get restart to work)");
            string input = Console.ReadLine();

            if (input.ToLower() == "q")
            {
                Environment.Exit(0);
            }
            else if (input.ToLower() == "r")
            {
                #region
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("this is my Cat related trivia, here are some Questions");
                for (int i = 0; i < qwestions.Count; i++)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Questions" + (i + 1));
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(qwestions[i]);
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine(answers[i]);
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write("Plese write your answer: 1, 2, 3, 4");
                    Console.ForegroundColor = ConsoleColor.Red;
                    string correctanswers = Console.ReadLine();
                    if (string.Equals(correctanswers, "1") && corectawns[i] == 0)
                    {
                        playerscore++;
                    }
                    else if (string.Equals(correctanswers, "2") && corectawns[i] == 1)
                    {
                        playerscore++;
                    }
                    else if (string.Equals(correctanswers, "3") && corectawns[i] == 2)
                    {
                        playerscore++;
                    }
                    else if (string.Equals(correctanswers, "4") && corectawns[i] == 4)
                    {
                        playerscore++;
                    }
                    else if (string.Equals(correctanswers, "nah id win"))
                    {
                        Console.WriteLine("Your score is: " + playerscore + "/" + qwestions.Count + "ok you win");
                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.WriteLine("type 'q' to quit or r to restart(couddent get restart to work)");
                        string inpu = Console.ReadLine();

                        if (inpu.ToLower() == "q")
                        {
                            Environment.Exit(0);
                        }
                        //else if (inpu.ToLower() == "r")
                        //{

                        //}
                        else
                        {
                            Console.WriteLine("invalid input");
                        }
                    }
                    else
                    {
                        Console.WriteLine("wrong Input: no score");
                    }
                }
                #endregion
            }
            else
            {
                Console.WriteLine("invalid input");
            }
        }
    }
}
