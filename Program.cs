namespace MyFirstPro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            double value1, value2;

            Console.WriteLine("Enter first value");
            Boolean result1 = double.TryParse(Console.ReadLine(), out value1);
            if (result1)
            {
                Console.WriteLine("Enter second value");
                Boolean result2 = double.TryParse(Console.ReadLine(), out value2);
                if (result2)
                {

                    Console.WriteLine("среднее арифметическое двух чисел равна: " + (value1 + value2) / 2);

                }
                else
                {
                    Console.WriteLine("You enter invalid value2");
                }
 
                //value2 = double.Parse(Console.ReadLine());
                //value2 = Convert.ToDouble(Console.ReadLine());

            }
            else
            {
                Console.WriteLine("You enter invalid value1");
            }



        }
    }
}
