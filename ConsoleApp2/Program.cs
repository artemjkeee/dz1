//1
//Console.Write("Vvedit chislo vid 1 do 100: ");
//int number = Convert.ToInt32(Console.ReadLine());

//if (number < 1 || number > 100)
//{
//    Console.WriteLine("Pomylka: chislo povynno buty vid 1 do 100.");
//}
//else
//{
//    if (number % 3 == 0 && number % 5 == 0)
//    {
//        Console.WriteLine();
//    }
//    else if (number % 3 == 0)
//    {
//        Console.WriteLine("Fizz");
//    }
//    else if (number % 5 == 0)
//    {
//        Console.WriteLine("Buzz");
//    }
//    else
//    {
//        Console.WriteLine(number);
//    }
//}

//2

//Console.Write("Vvedit chislo: ");
//double number = Convert.ToDouble(Console.ReadLine());
//Console.Write("Vvedit vidsotok: ");
//double percent = Convert.ToDouble(Console.ReadLine());
//double result = number * percent / 100;
//Console.WriteLine($"{percent}% vid {number} = {result}");


//3

//Console.Write("Vvedit pershu cyfru: ");
//string d1 = Console.ReadLine();

//Console.Write("Vvedit drugu cyfru: ");
//string d2 = Console.ReadLine();

//Console.Write("Vvedit tretyu cyfru: ");
//string d3 = Console.ReadLine();

//Console.Write("Vvedit chetvertu cyfru: ");
//string d4 = Console.ReadLine();

//string number = d1 + d2 + d3 + d4;

//Console.WriteLine("Sformovane chislo: " + number);



//4


//Console.Write("Vvedit 6-znachne chislo: ");
//string number = Console.ReadLine();

//if (number.Length != 6)
//{
//    Console.WriteLine("Pomylka! Treba vvesty rivno 6 cyfr.");
//    return;
//}

//Console.Write("Vvedit pershyi nomer (1-6): ");
//int pos1 = Convert.ToInt32(Console.ReadLine());

//Console.Write("Vvedit drugyi nomer (1-6): ");
//int pos2 = Convert.ToInt32(Console.ReadLine());

//char[] digits = number.ToCharArray();

//char temp = digits[pos1 - 1];
//digits[pos1 - 1] = digits[pos2 - 1];
//digits[pos2 - 1] = temp;

//Console.WriteLine("Rezultat: " + new string(digits));


//5

//Console.Write("Vvedit datu (dd.MM.yyyy): ");
//string input = Console.ReadLine();

//DateTime date = Convert.ToDateTime(input);

//int month = date.Month;
//string season;

//if (month == 12 || month == 1 || month == 2)
//season = "Winter";
//else if (month >= 3 && month <= 5)
//season = "Spring";
//else if (month >= 6 && month <= 8)
//season = "Summer";
//else
//season = "Autumn";

//Console.WriteLine(season  + date.DayOfWeek);


//6

Console.Write("Vvedit pershe chislo: ");
int num1 = Convert.ToInt32(Console.ReadLine());
Console.Write("Vvedit druhe chislo: ");
int num2 = Convert.ToInt32(Console.ReadLine());
int start = Math.Min(num1, num2);
int end = Math.Max(num1, num2);

Console.WriteLine("Parni chisla vid 0 do 1:", start, end);

for (int i = start; i <= end; i++)
{
if (i % 2 == 0)
{
Console.Write(i + " ");
}
}
