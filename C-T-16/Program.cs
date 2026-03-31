//CLASS TASK// //CLASS TASK// //CLASS TASK//

// //1
// try
// {
//        int a = Convert.ToInt32(Console.ReadLine());
//        int b = Convert.ToInt32(Console.ReadLine());
//        Console.WriteLine(a / b);
// }
// catch (System.Exception)
// {
//        Console.WriteLine("Erorr!!!");
// }
// finally
// {
//        Console.WriteLine("Finishhim!!!");
// }


// //2
// DateTime now = DateTime.Now;

// string format = now.ToString("yyyy-MM-dd HH:mm:ss");
// Console.WriteLine(format);


// //3
// Console.Write("Enter a date (YYYY-MM-DD): ");
// string? inp = Console.ReadLine();
// if (DateTime.TryParse(inp, out DateTime usDate))
// {
//        DateTime today = DateTime.Today;
//        TimeSpan differen = today - usDate;
//        Console.WriteLine("A number days of: " + differen.Days);
// }
// else
// {
//        Console.WriteLine("Invalid date format!");
// }


// //4
// Console.WriteLine("Nomi mohro vorid kuned: ");
// string? input = Console.ReadLine();
// if (Enum.TryParse(input, out Month month))
// {
//     Console.WriteLine($"Month: {month}");
// }
// else
// {
//     Console.WriteLine("Nomi mohro khato naviwted!");
// }
// enum Month
// {
//     January = 1,
//     February,
//     March,
//     April,
//     May,
//     June,
//     July,
//     August,
//     September,
//     October,
//     November,
//     December
// }


// //5
// Console.Write("Rangro doxil kuned: (red, green, blue): ");
// string color1 = Console.ReadLine().ToLower();

// if (Enum.TryParse(color1, true, out Color color))
// {
//     switch (color)
//     {
//         case Color.Red:
//             Console.WriteLine("RGB: (255, 0, 0)");
//             break;

//         case Color.Green:
//             Console.WriteLine("RGB: (0, 255, 0)");
//             break;

//         case Color.Blue:
//             Console.WriteLine("RGB: (0, 0, 255)");
//             break;

//         default:
//         Console.WriteLine("Inxel rang vujud nadorad!");
//         break;
//     }
// }
// else
// {
//     Console.WriteLine("In rang vujud nadorad!");
// }
// enum Color
// {
//     Red,
//     Green,
//     Blue
// }



//HOME TASK// //HOME TASK// //HOME TASK//

// //1
// DateTime now = DateTime.Now;

// Console.WriteLine("year = " + now.Year);
// Console.WriteLine("month = " + now.Month);
// Console.WriteLine("day = " + now.Day);
// Console.WriteLine("hour = " + now.Hour);
// Console.WriteLine("minute = " + now.Minute);
// Console.WriteLine("second = " + now.Second);
// Console.WriteLine("millisecond = " + now.Millisecond);


// //2
// int cnt = 0;
// while (true)
// {
//        string? str = Console.ReadLine();
//        if (str == "end")
//        {
//               break;
//        }
//        cnt++;
// }
// Console.WriteLine(cnt);


// //3
// using C_T_16;
// Gauge gauge1 = new Gauge();

// gauge1.Increase(); 
// gauge1.Increase(); 
// gauge1.Increase(); 
// gauge1.Increase(); 
// gauge1.Increase(); 
// gauge1.Increase(); 
// Console.WriteLine("Value: " + gauge1.value);   
// Console.WriteLine("Full: " + gauge1.Full());  

// gauge1.Decrease();
// gauge1.Decrease();
// gauge1.Decrease();
// gauge1.Decrease();
// gauge1.Decrease();
// gauge1.Decrease();
// Console.WriteLine("Value after decrease: " + gauge1.value); 
// Console.WriteLine("Full: " + gauge1.Full());


// //4
// using C_T_16;
// Counter count1 = new Counter(5);

// count1.Increase();  
// count1.Increase(2); 
// count1.Decrease();  
// count1.Decrease(3); 

// Console.WriteLine(count1.value); 


// //5
// using C_T_16;
// PaymentCard paycard1 = new PaymentCard(10);
// PaymentTerminal terminal = new PaymentTerminal();

// terminal.EatLunch(paycard1);
// Console.WriteLine("Card balance: " + paycard1.balance); 

// terminal.AddMoneyToCard(paycard1, 50);
// Console.WriteLine("Card balance: " + paycard1.balance); 

// double change1 = terminal.EatLunch(15);
// Console.WriteLine("Change: " + change1); 

// Console.WriteLine("Terminal money: " + terminal.money);
// Console.WriteLine("Lunches sold: " + terminal.lunches);