using System;

namespace CleanCodeWay.Sample;

public class Classes
{
    public class InnerClass
    {
        public void LinesTest()
        {
            Console.WriteLine(new string('-', 50));
            Console.WriteLine(new string('-', 50));
            Console.WriteLine(new string('-', 50));

            foreach (var x in (int[])[0, 1, 2, 3, 5])
            {
                Console.WriteLine(x);

                if (x > 0) break;

                if (x == 5)
                {
                    Console.WriteLine(x * 3);
                }
            }

            Console.WriteLine("Good method");
            Console.WriteLine("Very big method");
        }
    }
}

// public class OneMoreClass
// {
//     
// }