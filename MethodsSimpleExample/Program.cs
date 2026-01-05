using System;

class Program
{
    /*method synatx:
    accessmodifier qualifier returntype methodname()
    {
    //statements
    }
    */
  
    //create a method called "City" in "Program" class
  // accessmodifier qualifier returntype methodname()
    public static void City()
    {//method is a collection of statements
     //void doesn't return any value from the method.
        System.Console.WriteLine("Hyderabad");
        System.Console.WriteLine("chenni");
        System.Console.WriteLine("banglore");
        System.Console.WriteLine("delhi");
        //if you are using void in ur method we can't use return keyword.
    }
  // accessmodifier qualifier returntype methodname()
    public static string DispalyName()
    {
        string result = "hello hyd";
        Console.WriteLine(result);
        return result;
    }
    // accessmodifier qualifier returntype methodname()
    public static int sumcalucalations(int a,int b)
    {
        int result = a + b;
        return result;
    }
    public static bool isValid()
    {
        int a = 10;
        int b = 10;
        if (a == b)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    //syntaxof method:
    //public static ReturnType Methodname(DataType1 ArgumentVariable1, DataType2 ArgumentVariable2, …)
    //{
    //    // Your code here
    //    return (value);
    //}
        static void Main()
        {
        //call "City" method of "Program" class
        //synatx:methodname();//calling the method this way
        City();

        //call "City" method of "Program" class
        City();

        //call "City" method of "Program" class
        City();



        string result = DispalyName();
        Console.WriteLine(result);
        bool isvalid = isValid();
        Console.WriteLine(isvalid);
        Console.WriteLine(result);

        System.Console.ReadKey();
        }
    }

