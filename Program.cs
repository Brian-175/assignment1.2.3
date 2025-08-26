//Write a menu driven application to perform calculation functions like addition, subtraction, multiplication, and division. Call them appropriately when user selects the option. Give the user the option to continue or exit the program.
Console.WriteLine("Menu Driven Calculator Application");
bool continueProgram = true;
while (continueProgram)
{
    Console.WriteLine("Input number 1:");
    double num1 = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Input number 2:");
    double num2 = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Enter menu option to do addition, subtraction, multiplication, or division:");
    Console.WriteLine("1. Addition");
    Console.WriteLine("2. Subtraction");
    Console.WriteLine("3. Multiplication");
    Console.WriteLine("4. Division");
    int? userInput1 = Convert.ToInt32(Console.ReadLine());

    switch (userInput1)
    {
        case 1:
            double sum = num1 + num2;
            Console.WriteLine($"The sum of {num1} and {num2} equals {sum}");
            break;
        case 2:
            double sub = num1 - num2;
            Console.WriteLine($"The subtraction of {num1} and {num2} equals {sub}");
            break;
        case 3:
            double mul = num1 * num2;
            Console.WriteLine($"The multiplication of {num1} and {num2} equals {mul}");
            break;
        case 4:
            double div = num1 * num2;
            Console.WriteLine($"The divison of {num1} and {num2} equals {div}");
            break;
        default:
            Console.WriteLine("That is not a menu option.");
            break;
    }
    Console.WriteLine("Would you like to continue:");
    Console.WriteLine("1. Yes");
    Console.WriteLine("2. No");
    int userInput2 = Convert.ToInt32(Console.ReadLine());
      
    switch (userInput2)
    {
        case 1:
            continueProgram = true;
            break;
        case 2:
            continueProgram = false;
            break;
        default:
            Console.WriteLine("That is not a menu option.");
            break;
    }
    

}