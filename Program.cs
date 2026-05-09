

List<int>Numbers= new List<int>();
string input = string.Empty;
double sum = 0;

do {
    // strat main menu    
    Console.WriteLine("======= Main Menu ======");
    Console.WriteLine("P - print Numbers");
    Console.WriteLine("A - Add a number");
    Console.WriteLine("M - Display mean of the number");
    Console.WriteLine("S - Display the smallest number");
    Console.WriteLine("L - Display the largest number");
    Console.WriteLine("F - Find a Number"); // will find the first appernce only 
    Console.WriteLine("C - Clear the Whole list");
    Console.WriteLine("Q - Quit");
    Console.WriteLine("========================");
    input = Console.ReadLine().ToUpper();
    // end main menu
    switch (input)
    {

        case "P":
            if (Numbers.Count == 0)
            {
                Console.WriteLine("========================");
                Console.WriteLine(" the list is empty");
                Console.WriteLine("========================");
            }
            else
            {
                Console.Write("[ ");
                for (int i = 0; i < Numbers.Count; i++)
                {
                    Console.Write(Numbers[i]);
                    Console.Write(" ");
                }
                Console.WriteLine("]");
            }
            break;

        case "A":
            Console.Write("Enter a number to add: ");
            int number = Convert.ToInt32(Console.ReadLine());
            Numbers.Add(number);
            Console.WriteLine($"{number} added");
            sum+= number;
            break;

        case "M":
            if(Numbers.Count == 0)
                Console.WriteLine("The List Is empty");
            else
                Console.WriteLine($"The mean = {sum/Numbers.Count}");
            break;

        case "S":
            if (Numbers.Count == 0)
                Console.WriteLine("The List Is empty");
            else
            {
                int smallest = Numbers[0];
                for (int i = 1; i < Numbers.Count; i++)
                {
                    if (smallest > Numbers[i])
                        smallest = Numbers[i];
                }
                Console.WriteLine($"The smallest Number is : {smallest}");
            }
            break;

        case "L":
            if (Numbers.Count == 0)
                Console.WriteLine("The List Is empty");
            else
            {
                int Largest = Numbers[0];
                for (int i = 1; i < Numbers.Count; i++)
                {
                    if (Largest < Numbers[i])
                        Largest = Numbers[i];
                }
                Console.WriteLine($"The Largest Number is : {Largest}");
            }
            break;

        case "F":
            if (Numbers.Count == 0)
                Console.WriteLine("The List Is empty");
            else
            {
                Console.Write("Enter Number to search about: ");
                int num = Convert.ToInt32(Console.ReadLine());
                bool flag = false;
                for (int i = 0; i < Numbers.Count; i++)
                {
                    if (num == Numbers[i])
                    {
                        Console.WriteLine($"The number is found in index : {i}");
                        flag = true;
                        break;
                    }
                }
                if (!flag)
                    Console.WriteLine("The number Not found");
            }
            break;

        case "C":
            if (Numbers.Count == 0)
                Console.WriteLine("The List Is Already empty");
            else
            {
                Numbers.Clear();
                Console.WriteLine("The List was Cleared");
                sum = 0;
            }
            break;
        case "Q":
            Console.WriteLine("Exit");
            break;
        default:
            Console.WriteLine("Invalid Input");
            break;
    }

} while (input!="Q");
