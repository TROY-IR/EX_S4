using System;

namespace chart
    {
    class Program
    {
        static void Main()
        {
            while (true)
            {

                bool b = true;


                Console.WriteLine("enter x one ");
                string? t = Console.ReadLine();

                Console.WriteLine("enter y one");
                string? ty = Console.ReadLine();

                Console.WriteLine("enter x two");
                string? n = Console.ReadLine();

                Console.WriteLine("enter y two ");
                string? ny = Console.ReadLine();

                Console.WriteLine("enter x three");
                string? n1 = Console.ReadLine();

                Console.WriteLine("enter y three");
                string? n1y = Console.ReadLine();

                while (b)
                {


                    if (n.All(char.IsDigit) && n1.All(char.IsDigit) && t.All(char.IsDigit) & ny.All(char.IsDigit) && n1y.All(char.IsDigit) && ty.All(char.IsDigit))
                    {
                        b = false;
                    }

                    if (!t.All(char.IsDigit))
                    {
                        Console.WriteLine("plese enter one nomber?");
                        t = Console.ReadLine();
                    }

                    if (!n.All(char.IsDigit))
                    {

                        Console.WriteLine("plese enter two nomber?");
                        n = Console.ReadLine();
                    }

                    if (!n1.All(char.IsDigit))
                    {
                        Console.WriteLine("plese enter three nomber?");
                        n1 = Console.ReadLine();
                    }

                    if (!ty.All(char.IsDigit))
                    {
                        Console.WriteLine("plese enter one nomber y?");
                        ty = Console.ReadLine();
                    }

                    if (!ny.All(char.IsDigit))
                    {

                        Console.WriteLine("plese enter two nomber y?");
                        ny = Console.ReadLine();
                    }

                    if (!n1y.All(char.IsDigit))
                    {
                        Console.WriteLine("plese enter three nomber y?");
                        n1y = Console.ReadLine();
                    }


                }

                Dictionary<string,float> x = new Dictionary<string,float>();
                Dictionary<string, float> y = new Dictionary<string, float>();


                float nn = Convert.ToInt32(n);
                float nn1 = Convert.ToInt32(n1);
                float t1 = Convert.ToInt32(t);

                float nny = Convert.ToInt32(n);
                float nn1y = Convert.ToInt32(n1);
                float t1y = Convert.ToInt32(t);

                x.Add("a", nn);
                x.Add("b", nn1);
                x.Add("c", t1);

                y.Add("a", nny);
                y.Add("b", nn1y);
                y.Add("c", t1y);


                float xx = x["c"];

                float yy = ((y["a"] - y["b"]) / (x["a"] - x["b"])) * (xx - x["a"]) + y["a"] ;



                if (yy == y["c"])
                {
                    Console.WriteLine("true");
                }
                else
                {
                    Console.WriteLine("false");
                }
            }
        }
    }
}
