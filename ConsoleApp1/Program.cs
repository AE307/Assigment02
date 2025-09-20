namespace ConsoleApp1
{
    internal class Program
    {
        class Person
        {
            public string Name;
        }

        static void Main(string[] args)
        {
            #region Question1
            Console.WriteLine("Enter Number: ");
            int.TryParse(Console.ReadLine(), out int num);
            Console.WriteLine("The Number You Enter Is " + num);

            #endregion
            #region Question2
            string name = "ahmed";
            bool isbarsed = int.TryParse(name, out int x);
            Console.WriteLine(isbarsed);
            Console.WriteLine(x);
            //The string cannot be parsed to an integer, so isbarsed will be false and x will be 0.

            #endregion
            #region Question3
            double num1 = 10.5;
            double num2 = 3.2;

            double sum = num1 + num2;
            double diff = num1 - num2;
            double multiplay = num1 * num2;
            double divide = num1 / num2;

            console.writeline("num1 = " + num1);
            console.writeline("num2 = " + num2);
            console.writeline("sum = " + sum);
            console.writeline("difference = " + diff);
            console.writeline("product = " + multiplay);
            console.writeline("quotient = " + divide);

            // code runs without errors and performs basic arithmetic operations on two double variables.


            #endregion
            #region Question4
            string text = "Hello, World!";
            string sub = text.Substring(7, 5);  // Starts at index 7, takes 5 characters → "World"

            Console.WriteLine("string: " + text);
            Console.WriteLine("substring: " + sub);

            #endregion
            #region Question5
            int a = 10;
            int b = a;
            a = 20;

            Console.WriteLine("Before changing:");
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("After changing: ");
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            // b remains 10 because it was assigned the value of a at that time, so we change a after assigned so b is not affected.
            #endregion
            #region Question6
            Person p1 = new Person();
            p1.Name = "Ahmed";
            Person p2 = p1;

            Console.WriteLine("Before changing:");
            Console.WriteLine("p1.Name = " + p1.Name);
            Console.WriteLine("p2.Name = " + p2.Name);

            p2.Name = "Ali";

            Console.WriteLine("\nAfter changing p2:");
            Console.WriteLine("p1.Name = " + p1.Name);
            Console.WriteLine("p2.Name = " + p2.Name);
            //When you assign p2 = p1, both variables point to the same object in memory, so changing p2.Name also changes p1.Name.
            #endregion
            #region Question7
            Console.WriteLine("Enter First Name: ");
            string? firstName = Console.ReadLine();
            Console.WriteLine("Enter Last Name: ");
            string? lastName = Console.ReadLine();
            string fullName = firstName + " " + lastName;

            Console.WriteLine("Full Name: " + fullName);
            #endregion
            #region Question8
            Console.Write("Enter Principal: ");
            double.TryParse(Console.ReadLine(), out double principal);
            Console.Write("Enter Rate of Interest: ");
            double.TryParse(Console.ReadLine(), out double rate);
            Console.Write("Enter Time: ");
            double.TryParse(Console.ReadLine(), out double time);

            double interest = (principal * rate * time) / 100;

            Console.WriteLine("Simple Interest = " + interest);
            #endregion
            #region Question9   
            Console.WriteLine("Enter your weight: ");
            double.TryParse(Console.ReadLine(), out double weight);
            Console.WriteLine("Enter your height: ");
            double.TryParse(Console.ReadLine(), out double height);

            double bmi = weight / (height * height);
            Console.WriteLine("Your BMI is: " + bmi);
            #endregion
            #region Question10
            Console.Write("Enter the temperature: ");
            int.TryParse(Console.ReadLine(), out int temp);
            string result;
            if (temp < 10)
            {
                result = "Just Cold";
            }
            else if (temp > 30)
            {
                result = "Just Hot";
            }
            else
            {
                result = "Just Good";
            }

            Console.WriteLine("Temperature status: " + result);
            #endregion
            #region Question11
            Console.Write("Enter day: ");
            int.TryParse(Console.ReadLine(), out int day);
            Console.Write("Enter month: ");
            int.TryParse(Console.ReadLine(), out int month);
            Console.Write("Enter year: ");
            int.TryParse(Console.ReadLine(), out int year);

            Console.WriteLine($"Today's date : {day} , {month} , {year}");
            Console.WriteLine($"Today's date : {day} / {month} / {year}");
            Console.WriteLine($"Today's date : {day} - {month} - {year}");
            #endregion
            #region Question12
            // answer: c) The event is on 06/14/2024
            #endregion   
            #region Question13
            // answer: f) A value 1 will be assigned to d.
            #endregion   
            #region Question14
            // answer: d) 6 1
            #endregion   
            #region Question15
            // answer: d) 7 7
            #endregion   
        }
    }
}
