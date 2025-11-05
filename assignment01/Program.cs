using System;
using System.Diagnostics.CodeAnalysis;
using System.IO.Pipes;
using System.Security.Principal;
using System.Xml.Linq;

namespace assignment01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 01
            //Console.Write("please enter a number :");
            //int.TryParse(Console.ReadLine(),out int num);
            //Console.WriteLine($"your number is :{num}");
            #endregion

            #region 02
            //Console.Write("enter a string :");
            //string str;
            //int.TryParse(Console.ReadLine(), out int str);

            //error ,we can't convert from string to int 
            #endregion

            #region 03
            ////declare variables
            //float num1 = 1.5f, num2 = 2.8f,sum, difference, product, quotient;

            ////opirator
            //sum = num1 + num2;
            //difference = num1 - num2;
            //product= num1 * num2;
            //quotient= num1 / num2;

            ////the outputs

            //Console.WriteLine($"the sum ={sum}");//sum
            //Console.WriteLine($"the difference ={difference}");//difference
            //Console.WriteLine($"the product ={product}");//product
            //Console.WriteLine($"the Quotient ={quotient}");//quotient


            #endregion

            #region 04
            ////declare variables
            //string str = "hello joo",sub;
            //sub = str.Substring(6,3);
            ////the output
            //Console.WriteLine($"the text is({str})");
            //Console.WriteLine($"the substring is({sub})");
            #endregion

            #region 05
            ////declare variables
            //int x, y;
            //x=10;
            //y = x;
            //x = 20;

            //Console.WriteLine(x);//20
            //Console.WriteLine(y);//new value of x 20


            #endregion

            #region 06

            //person per1 = new person(25,15);
            //person per2 = per1;
            //Console.WriteLine($"per1 . x = {per1.x} and per1 . y = {per1.y}");
            //Console.WriteLine($"per2 . x = {per2.x} and per2 . y = {per2.y}");

            //per1.x = 50;
            //per1.y = 100;
            //Console.WriteLine($"per1 . x = {per1.x} and per1 . y = {per1.y}");
            //Console.WriteLine($"per2 . x = {per2.x} and per2 . y = {per2.y}");
            ////auto equal between per1 and per2 objects


            #endregion

            #region 07

            //Console.Write("enter your f_name : ");
            //string f_name = Console.ReadLine();

            //Console.Write("enter your l_name : ");
            //string l_name = Console.ReadLine();


            //Console.WriteLine($"your full name is : {f_name}_{l_name}");

            #endregion

            #region 08

            //Console.Write("enter the value you want to calculate it's Interest : ");
            //double Principal=double.Parse(Console.ReadLine());

            //Console.Write("enter the rate : ");
            //double Rate = double.Parse(Console.ReadLine());

            //Console.Write("enter the time : ");
            //double Time = double.Parse(Console.ReadLine());
            //double Interest = (Principal* Rate* Time) /100;

            //Console.WriteLine($"the Interest of your values = {Interest}");

            #endregion

            #region 09

            //Console.Write("enter your weight in KG : ");
            //double weight = double.Parse(Console.ReadLine());

            //Console.Write("enter your height in Meter : ");
            //double height = double.Parse(Console.ReadLine());

            //double BMI = (weight)/(Math.Pow(height,2));
            //Console.WriteLine($"the BMI = {BMI}");



            #endregion

            #region 10

            //Console.Write("enter the temperature value : ");
            //double temperature = double.Parse(Console.ReadLine());

            //if (temperature <= 10)
            //{
            //    Console.WriteLine($"the temperature {temperature} is too cold");
            //}
            //else if (temperature>=30)
            //{
            //    Console.WriteLine($"the temperature {temperature} is too hot");
            //}
            //else
            //{
            //    Console.WriteLine($"the temperature {temperature} is good");
            //}
            #endregion

            #region 11

            //Console.WriteLine("Enter Today's Date");

            //Console.Write("enter day value : "); 
            //int day=int.Parse(Console.ReadLine());

            //Console.Write("enter month value : ");
            //int month = int.Parse(Console.ReadLine());


            //Console.Write("enter year value : ");
            //int year = int.Parse(Console.ReadLine());


            //Console.WriteLine($"Today’s date : {day},{month},{year} ");
            //Console.WriteLine($"Today’s date : {day}/{month}/{year} ");
            //Console.WriteLine($"Today’s date : {day}-{month}-{year} ");


            #endregion

            #region 12

            //(c) The event is on 06/14/2024

            #endregion

            #region 13

            //(f) A value 1 will be assigned to d.

            #endregion

            #region 14

            //(d)	6 1

            #endregion

            #region 15

            //(d) 7 7 
            
            #endregion




        }


    }
}
