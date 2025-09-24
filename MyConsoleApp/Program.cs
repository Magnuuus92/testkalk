namespace Helloworld
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter first number:");
            double input1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Do you want to subtract:1, add:2, multiply:3, divide:4, percentage:5, Test:6");
            double inputM = Convert.ToDouble(Console.ReadLine());



            Console.WriteLine("Enter second number");
            double input2 = Convert.ToDouble(Console.ReadLine());

            if (inputM == 1)
            {

                double result = input1 - input2;
                Console.WriteLine("this is your result:" + result);
            }
            if (inputM == 2)
            {

                double result = input1 + input2;
                Console.WriteLine("this is your result:" + result);
            }
            if (inputM == 3)
            {

                double result = input1 * input2;
                Console.WriteLine("this is your result:" + result);
            }

            if (inputM == 5)
            {
                double hundred = 100;
                double result = input1 / input2 * hundred;
                Console.WriteLine("this is your result:" + result);
            }


            if (inputM == 6)
            {

                double result = input1 + input2 + 1;
                string stringResults = result.ToString();
                Console.WriteLine("this is your result:" + stringResults);
            }



            if (inputM == 4)

            {

                if (input2 == 0)
                {
                    Console.WriteLine("you cant divide by zero");
                }
                else
                {

                    double result = input1 / input2;

                    Console.WriteLine("this is your result:" + result);

                }


            }
        }


    }
}