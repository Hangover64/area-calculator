using System;

class AreaCalc {
  static void Main (){

    double calculateSquare()
    {
      Console.WriteLine("Side size: ");
      double side = double.Parse(Console.ReadLine());
      return side * side;
    }

    double calculateRectangle()
    {
      Console.WriteLine("Length size: ");
      double length = double.Parse(Console.ReadLine());
      Console.WriteLine("Width size: ");
      double width = double.Parse(Console.ReadLine());
      return length * width;
    }
    
    double calculateTriangle()
    {
      Console.WriteLine("Height size: ");
      double height = double.Parse(Console.ReadLine());
      Console.WriteLine("Base size: ");
      double basenum = double.Parse(Console.ReadLine());
      return (height * basenum) / 2;
    }

    double calculateCircle()
    {
      Console.WriteLine("Radius size: ");
      double radius = double.Parse(Console.ReadLine());
      return Math.PI * (radius * radius);
    }

    string input = "";
    double result = 0;
    
    while (input != "5")
    {
      Console.WriteLine("==================\nArea Calculator 📐\n==================\n");

      Console.WriteLine("1) Square");
      Console.WriteLine("2) Rectangle");
      Console.WriteLine("3) Triangle");
      Console.WriteLine("4) Circle");
      Console.WriteLine("5) Quit");
      Console.WriteLine("\nWhich shape: ");
      input = Console.ReadLine();
      if (input == "5")
      {
        break;
      }
      
      switch (input)
      {
        case "1":
          result = calculateSquare();
          break;
        case "2":
          result = calculateRectangle();
          break;
        case "3":
          result = calculateTriangle();
          break;
        case "4":
          result = calculateCircle();
          break;
        case "5":
          break;
      }
      
      Console.WriteLine("The area is " + result);

      Console.WriteLine("Calculate again? (y/n)");
      string input2 = Console.ReadLine();
      if (input2 == "n")
      {
        input = "5";
      }
      else if (input2 == "y")
      {
        input = "";
      }

    }

  }
}
