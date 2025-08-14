namespace SheetOne
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GetData();
        }
        public static void GetData()
        {
            Console.WriteLine("Hello, This Is A Basic Calculator");
            Console.WriteLine("Please Enter The First Number : ");
            double numberOne = double.Parse(Console.ReadLine());
            Console.WriteLine("Please Enter The Second Number : ");
            double numberTwo = double.Parse(Console.ReadLine());
            Console.WriteLine("Please Enter The Number Of The Operation You Need : \n" +
                "1 => Summation (+)\n" +
                "2 => Subtraction (-)\n" +
                "3 => Multiplication (*)\n" +
                "4 => Divition (/)");
            int operationChoice = int.Parse(Console.ReadLine());
            double result = 0;
            switch (operationChoice)
            {
                case 1:
                    result = Summation(numberOne, numberTwo);
                    break;
                case 2:
                    result = Subtraction(numberOne, numberTwo);
                    break;
                case 3:
                    result = Multiplication(numberOne, numberTwo);
                    break;
                case 4:
                    result = Division(numberOne, numberTwo);
                    break;
                default:
                    Console.WriteLine("Choose One Of The List");
                    break;
            }
            Console.WriteLine($"The Result Is : {result} ");
        }
        public static double Summation(double numberOne, double numberTwo)
        {
            return numberOne + numberTwo;
        }
        public static double Subtraction(double numberOne, double numberTwo)
        {
            return numberOne - numberTwo;
        }
        public static double Multiplication(double numberOne, double numberTwo)
        {
            return numberOne * numberTwo;
        }
        public static double Division(double numberOne, double numberTwo)
        {
            double number2 = 0;
            if (numberTwo == 0)
            {
                Console.WriteLine("Number Two can not be Zero \nPlease Enter another Number");
                number2 = double.Parse(Console.ReadLine());
                numberTwo = number2;
            }
            return numberOne / numberTwo;
        }
    }
}
