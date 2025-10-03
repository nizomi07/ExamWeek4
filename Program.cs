
Console.BackgroundColor = ConsoleColor.DarkBlue;
Console.Clear();
/*--------------------------1----------------------------*/
//a) Define encapsulation in your own words and give a C# example. 

/*
      zashitat mekna infora qati methodo daruni classda bo yorii modifiers private, public, protected

*/

//b) Inheritance and abstraction? 


/*
      Inheritance - yane meros giri, class mesozem baroi yak tipi chizo misol moshino, yo hayvono, frukti, da darunsh properties yo methodoera menavisem ki hama namudi amu tipi doshta metona
      misol moshino - hamash marka doran brand model max speed da yak class menavisem va agar yagon class soxtem ba ami tip misol classi BMW , Mers, Audi etc hamash yakxel chizora girifta metonan
      metonem da hamash nanavisem inherit knem ay classi moshin, ay klase ki inherit meknan parents megansh klasoe ki ay u inherit meknan children meganshon

      abstraction namudi klase mebosha ki faqat baroi inherit kadan istifoda meshava ay u object soxta namesha a vaqte ki daruni abstract classoda method mesozem abizatelniyay ki da classe ki inherit kadesem amu methodo navisem
*/


//c) Explain the term polymorphism and describe how it is achieved in C#.


/*
      polymorphism asosan virtual / override meshava / bo yorii virtual / override metonem yakdona method bsozem va dar digar klasoe ki inherit meknem harxel istifodash knem bo yorii override
      misol mo classi Shape dorem mo ay i klas metonem metonem chand namudi figura bsozem ki har figura formulai area and perimeter diga diga doran da classi Shape virtual method mesozem daruni classoeda ki inherit meknem 
      override meknem darunshda formulahoi xdshona menavisem
*/





/*--------------------------2----------------------------*/
//a) What is the purpose of a try-catch block? 
/*

      try/catch baroi kantrol kardani xatogiho darkor mesha daruni catch mo usloviyaera menavisem ki metona xatog bosha yane boyad raqam vorid knan misol neki string roi meknan xato meshava yane agar ehtimoliyati xato shidan doshta bosha 
      try/catch istifoda meshava daruni try coda menavisem va daruni catch amu codera menavisem ki vaqte xatogi shid daruni catch kor kna

*/


//b) Can you have multiple catch blocks in C#? Give an example. 

/*
      bale meshava ki chand namudi catch bsozem 
      try
      {
            int[] numbers = {1, 2, 3};
            Console.WriteLine(numbers[5]);
      }
      catch (IndexOutOfRangeException ex)
      {
            Console.WriteLine(ex.Type);
      }
      catch (Exception ex)
      {
            Console.WriteLine(ex.Type);
      }

*/




//c) What is the role of the finally block?

/*
      Finally block faqat baroi nishon dodanay ki try / catch kor kades
      vaqte try kor kna catch kor nakna finally kor mekna yo naabarot
      finally kor mekna faqat baroi ki nishon bta kor mekna try/catch
*/



/*--------------------------3----------------------------*/
//a) What is an enum in C# and why do we use it? 

/*
      enum yak type meboshad ki daruni uda chizoi vazmozhnira menavisem ki metona amu chiz doshta bosha
      misol mo agar enumi Car sozem darunshda chandta variant monem da vaqti kod amu variantoe ki daruni enumi Carda navisondagiyay omada metonan tamom
      enum Car
      {
            "BMW",
            "Audi",
            "Tesla"
      }
      begarzi ami 3 chiz diga chiz omada nametona
      Mercedes agar omad xatogi mesha  

*/


//b) Can an enum store string values directly? Why or why not? 

/*
      enum nametona string xranit kna baroi ki enumda faqat ba tipi raqamo kor kada mesha (int, bool);
*/



//c) Write an enum for the days of the week.

// enum WeekDays
// {
//       Monday,
//       Tuesday,
//       Wednesday,
//       Thursday,
//       Friday,
//       Saturday,
//       Sunday
// }


/*--------------------------4----------------------------*/


// Car car1 = new Car("Mercedes", "CLS", 2018);
// Car car2 = new Car("BMW", "X7", 2020);

// car1.Drive();
// car2.Drive();

// public class Car
// {
//       public string? Brand { get; set; }
//       public string? Model { get; set; }
//       public int Year { get; set; }

//       public Car() { }
//       public Car(string brand, string model, int year)
//       {
//             Brand = brand;
//             Model = model;
//             Year = year;
//       }
//       public void Drive()
//       {
//             System.Console.WriteLine($"{Brand} {Model} is driving.");
//       }

// }



/*--------------------------5----------------------------*/


// Circle c1 = new Circle(2);
// Rectangle r1 = new Rectangle(4, 5);

// List<Shape> shapes = new List<Shape>() { c1, r1 };

// foreach (var item in shapes)
// {
//       item.Area();
// }


// public class Shape
// {
//       public virtual void Area() { }
// }

// public class Circle : Shape
// {
//       public double Radius { get; set; }

//       public Circle() { }
//       public Circle(double radius) => Radius = radius;

//       public override void Area()
//       {
//             System.Console.WriteLine(3.14 * Radius * Radius);
//       }
// }

// public class Rectangle : Shape
// {
//       public double Width { get; set; }     
//       public double Height { get; set; }

//       public Rectangle() { }
//       public Rectangle(double width, double height)
//       {
//             Width = width;
//             Height = height;
//       }

//       public override void Area()
//       {
//             System.Console.WriteLine(Width * Height);
//       }
// }



/*--------------------------6----------------------------*/
// System.Console.WriteLine("Enter two Numbers!");
// try
// {
//       double x = Convert.ToDouble(Console.ReadLine());
//       double y = Convert.ToDouble(Console.ReadLine());
// }
// catch
// {
//       System.Console.WriteLine("Invalid input, please enter a number!");
// }



/*--------------------------7----------------------------*/

// OrderStatus status = OrderStatus.Processing;

// switch (status)
// {
//       case OrderStatus.Pending:
//       Console.WriteLine("Your order is pending.");
//       break;
//       case OrderStatus.Processing:
//       Console.WriteLine("Your order is being processed.");
//       break;
//       case OrderStatus.Shipped:
//       Console.WriteLine("Your order has been shipped.");
//       break;
//       case OrderStatus.Delivered:
//       Console.WriteLine("Your order has been delivered.");
//       break;
// }

// enum OrderStatus
// {
//     Pending,
//     Processing,
//     Shipped,
//     Delivered
// }


/*--------------------------8----------------------------*/

BankAccount b1 = new BankAccount("A1", 1000);
b1.Withdraw(2000);




enum AccountType
{
      Saving,
      Checing
}

public class BankAccount
{
      public string? AccountNumber { get; set; }
      public decimal Balance { get; set; }
      // public AccountType Type { get; set; }

      public BankAccount() { }
      public BankAccount(string number, decimal balance)
      {
            AccountNumber = number;
            Balance = balance;
            // Type = type;
      }

      public void Withdraw(decimal ammount)
      {
            try
            {
                  if (ammount > Balance)
                  {
                        int b = 0;
                        System.Console.WriteLine(1 / b);
                  }
                  Balance -= ammount;
                  System.Console.WriteLine("Withdrawal successful");
            }
            catch
            {
                  System.Console.WriteLine("Insufficient funds");
            }
      }
}