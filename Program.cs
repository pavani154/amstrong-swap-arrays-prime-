using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CSharpConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int num1 = 1;
            //bool isActive = true;
            //while (num1 <= 10)
            //{
            //    Console.WriteLine("Welcome" + num1);
            //    num1++;
            //}
            //string userName = "ram123";
            //string password = "ramu123";
            //if (userName != "ram" && password != "ram123")
            //{
            //    isActive = false;
            //}
            //while (isActive)
            //{
            //    Console.WriteLine("Welcome back");

            //}
            ////do -while
            // do
            //{// BL}while(condition);
            //    int opt;
            //    do
            //    {
            //        //Console.WriteLine("Welcome to do-while : "+count);
            //        //count++;
            //        Console.WriteLine("Enter your option");
            //        Console.WriteLine("1-for Deposit, 2-for Withdraw, 3-Balance, 4-for Mini, 0-for Exist");
            //        opt = int.Parse(Console.ReadLine());
            //        switch (opt)
            //        {
            //            case 1:
            //                Console.WriteLine("Deposit");
            //                break;
            //            case 2:
            //                Console.WriteLine("Withdraw");
            //                break;
            //            case 3:
            //                Console.WriteLine("Balance");
            //                break;
            //            case 4:
            //                Console.WriteLine("Mini");
            //                break;
            //            default:
            //                Console.WriteLine("Please enter any one option");
            //                break;
            //        }
            //    } while (opt != 0);

            // Array in C#
            Console.WriteLine("Array in C#");
            int[] array1 = new int[5];
            Console.WriteLine("Array Length is : " + array1.Length);
            // access the values from an array
            for (int i = 0; i < array1.Length; i++)
            {
                Console.WriteLine("Enter your number ");
                int num = int.Parse(Console.ReadLine());
                array1[i] = num;

            }

            for (int i = 0; i <= array1.Length - 1; i++)
            {
                Console.WriteLine("Array index num " + i + " array value : " + array1[i]);
            }
            Console.WriteLine("Accessing values from array by using foreach");
            foreach (int item in array1)
            {
                Console.WriteLine("Array value is : " + item);
            }
            Console.ReadLine();
            //    Console.WriteLine("enter a reverse number:");
            //    int number = int.Parse(Console.ReadLine());

            //    int digit = 0;
            //    int reverse = 0;
            //    while(number !=0)
            //    {
            //        digit = number % 10;

            //        reverse = reverse*10+digit;
            //        number=number/10;

            //    }
            //    Console.WriteLine("reverse number is :" + reverse);
            //    Console.ReadLine();
            //Console.WriteLine("enter any number");
            //int number = int.Parse(Console.ReadLine());
            //int palindrom = number;
            //int digit = 0;
            //int reverse = 0;
            //while(number !=0)
            //{
            //    digit = number % 10;
            //    reverse = reverse * 10 + digit;
            //     number = number / 10;
            //}
            //if(palindrom==reverse)
            //{
            //    Console.WriteLine("it is a palindrom number :" + palindrom);
            //}
            //else
            //{
            //    Console.WriteLine("it is not a palindrom");
            //}
            //Console.WriteLine("enter first number:");
            //int a=int.Parse(Console.ReadLine());
            //Console.WriteLine("enter second number:");
            //int b = int.Parse(Console.ReadLine());
            //int temp;
            //temp = a;
            //a = b;
            //b=temp;
            //Console.WriteLine("after swapping:");
            //Console.WriteLine("a:" + a);
            //Console.WriteLine("b:" + b);
            //Console.WriteLine("enter first number");
            //int a=int.Parse(Console.ReadLine());
            //Console.WriteLine("enter second number");
            //int b=int.Parse(Console.ReadLine());
            //a =a+ b;
            //b = a - b;
            //a = a-b;
            //Console.WriteLine("after swapping:");
            //Console.WriteLine("a:" + a);
            //Console.WriteLine("b:" + b);
            //Console.WriteLine("enter any number");
            //int number=int.Parse(Console.ReadLine());
            //int temp = number;
            //int cube = 0;
            //int digit =0;
            //int sum = 0;
            //while(number!=0)
            //{
            //    digit = number % 10;
            //    cube = digit * digit * digit;
            //    sum=sum +cube;
            //    number = number / 10;
            //}
            //if(temp==sum)
            //{
            //    Console.WriteLine("armstrong number is :" + temp);
            //}
            //else
            //{
            //    Console.WriteLine("it is not an armstrong number :" + temp);
            //}
            //Console.WriteLine("Enter a number:");
            //int num = int.Parse(Console.ReadLine());

            //int count = 0;

            //for (int i = 1; i <= num; i++)
            //{
            //    if (num % i == 0)
            //    {
            //        count++;   
            //    }
            //}

            //if (count == 2)
            //{
            //    Console.WriteLine("It is a Prime Number"+num);
            //}
            //else
            //{
            //    Console.WriteLine("It is NOT a Prime Number"+num);
            //}
            //Console.WriteLine("enter any number");
            //int a=int.Parse(Console.ReadLine());
            //int facotial = 0;
            //for(int i=0; i < a; i++)
            //{
            //    facotial = facotial + i;
            //}
            //Console.WriteLine("factorial number:" + facotial);

            int[] intArray = { 50, 20, 70, 35, 10, 5 };
            // if(),variables, first value, second vale, for-loop
            //Console.WriteLine("First time sorting");
            //for(int i = 0; i < intArray.Length-1; i++)
            //{
            //    if (intArray[i] > intArray[i+1])
            //    {
            //        int orgVal = intArray[i];
            //        intArray[i] = intArray[i+1];
            //        intArray[i + 1] = orgVal;
            //    }
            //}
            //for(int i = 0; i <= intArray.Length-1; i++)
            //{

            //    Console.WriteLine($"intArray[i]{i} value {intArray[i]}");
            //}
            //Console.WriteLine("Second time sorting");
            //for (int i = 0; i < intArray.Length - 1; i++)
            //{
            //    if (intArray[i] > intArray[i + 1])
            //    {
            //        int orgVal = intArray[i];
            //        intArray[i] = intArray[i + 1];
            //        intArray[i + 1] = orgVal;
            //    }
            //}
            //for (int i = 0; i <= intArray.Length - 1; i++)
            //{

            //    Console.WriteLine($"intArray[i]{i} value {intArray[i]}");
            //}
            //Console.WriteLine("Third time sorting");
            //for (int i = 0; i < intArray.Length - 1; i++)
            //{
            //    if (intArray[i] > intArray[i + 1])
            //    {
            //        int orgVal = intArray[i];
            //        intArray[i] = intArray[i + 1];
            //        intArray[i + 1] = orgVal;
            //    }
            //}
            //for (int i = 0; i <= intArray.Length - 1; i++)
            //{

            //    Console.WriteLine($"intArray[i]{i} value {intArray[i]}");
            //}
            //Console.WriteLine("Fourth time sorting");
            //for (int i = 0; i < intArray.Length - 1; i++)
            //{
            //    if (intArray[i] > intArray[i + 1])
            //    {
            //        int orgVal = intArray[i];
            //        intArray[i] = intArray[i + 1];
            //        intArray[i + 1] = orgVal;
            //    }
            //}
            //for (int i = 0; i <= intArray.Length - 1; i++)
            //{

            //    Console.WriteLine($"intArray[i]{i} value {intArray[i]}");
            //}

            //Console.WriteLine("Fifth time sorting");
            //for (int i = 0; i < intArray.Length - 1; i++)
            //{
            //    if (intArray[i] > intArray[i + 1])
            //    {
            //        int orgVal = intArray[i];
            //        intArray[i] = intArray[i + 1];
            //        intArray[i + 1] = orgVal;
            //    }
            //}
            //for (int i = 0; i <= intArray.Length - 1; i++)
            //{

            //    Console.WriteLine($"intArray[i]{i} value {intArray[i]}");
            //}
            //Array.Sort(intArray);
            //for(int i = 0; i <= intArray.Length-1; i++)
            //{
            //    Console.WriteLine(intArray[i]);
            //}
            //Console.WriteLine("sorting without array method");
            //for(int j = 0; j < intArray.Length-1; j++)
            //{
            //    for (int i = 0; i < intArray.Length - 1; i++)
            //    {
            //        if (intArray[i] > intArray[i + 1])
            //        {
            //            int orgVal = intArray[i];
            //            intArray[i] = intArray[i + 1];
            //            intArray[i + 1] = orgVal;
            //        }
            //    }
            //}

            //for (int i = 0; i <= intArray.Length - 1; i++)
            //{

            //    Console.WriteLine($"intArray[i]{i} value {intArray[i]}");
            //}

            //Console.WriteLine("Reverse values in array");
            //for(int i = intArray.Length-1; i >= 0; i--)
            //{
            //    Console.WriteLine(intArray[i]);
            //}

            //Console.WriteLine("Reverse values without using loop");
            //Array.Reverse(intArray);
            //for(int i = 0; i <= intArray.Length-1; i++)
            //{
            //    Console.WriteLine(intArray[i]);
            //}

            //int[] intArray1 = { 20, 30, 50, 30, 20 };
            //int[] reverArray = new int[intArray1.Length];
            //int j = 0;
            //for (int i = intArray1.Length - 1; i >= 0; i--)
            //{
            //    reverArray[j] = intArray1[i];
            //    j++;
            //}
            //for(int i = 0;  i <= intArray1.Length-1; i++)
            //{
            //    for(int k = 0; k <= reverArray.Length-1; k++)
            //    {
            //        if (intArray1[i] == reverArray[k])
            //        {
            //            Console.WriteLine("Palindrome");
            //        }
            //    }

            //}
            //string str = "Basha";
            //Console.WriteLine("String leng : "+str.Length);
            //for(int i = 0; i <= str.Length-1; i++)
            //{
            //    Console.WriteLine(str[i]);
            //}
            //Console.WriteLine("Reverse string by using loop");
            //string revStr = "";
            //for(int i = str.Length-1; i >=0; i--)
            //{
            //    Console.WriteLine(str[i]);
            //    revStr += str[i];
            //}
            //char[] charStrArray = str.ToCharArray();
            //Array.Reverse(charStrArray);
            //string reverseStr = new string(charStrArray);
            //Console.WriteLine(reverseStr);
            //// to upper case
            //Console.WriteLine(str.ToUpper());
            //Console.WriteLine(str.ToLower());
            //Console.WriteLine("Enter you password");
            //string pwd = Console.ReadLine();
            //if(pwd.ToLower() == "Basha@123".ToLower())
            //{
            //    Console.WriteLine("Welcome");
            //}
            // Trim() - method in string and in C#
            //string pwd = " Basha 123  ";
            //Console.WriteLine("Enter your password: ");
            //string inputPwd = Console.ReadLine();
            //if(inputPwd.Trim() == pwd.Trim())
            //{
            //    Console.WriteLine("Password is correct and welcome");
            //    Console.WriteLine("Original pwd :"+pwd+" and user entered pwd : "+inputPwd.Trim());
            //}
            //else
            //{
            //    Console.WriteLine("Invalid password. Please entervalid password");
            //}
            //// Contains() - method in string and in C#
            //// your application id is 1001 and it is activated and you can use it now
            string userStr1 = "9010901022 Active your application id is 1001 and it is activated and you can use it now";
            ////bool isAvailable = userStr1.Contains("activated now");
            //bool isAvailable = userStr1.Contains("your application id is 1001 and it is activated and you can use it now");
            //Console.WriteLine("Id is available : "+isAvailable);
            ////Replace()
            //string replaceStr = userStr1.Replace("activated", "inactive");
            //Console.WriteLine("Replace word is : "+replaceStr);
            //// Split() - we have to provide instruction 
            string[] strArray = userStr1.Split(' ');
            //for(int i = strArray.Length-1; i >=0; i--)
            //{
            //    Console.WriteLine(strArray[i]);
            //    if (strArray[i] == "activated")
            //    {
            //        strArray[i] = "inactive";
            //        Console.WriteLine(strArray[i]);
            //    }
            //}
            //// Substring()
            //Console.WriteLine("Original string : "+userStr1);
            //string subStrPhn = userStr1.Substring(0, 10);
            //Console.WriteLine("Substring Phn : "+subStrPhn);
            //string subStrStatus = userStr1.Substring(11, 6);
            //Console.WriteLine("Sub string status : "+subStrStatus);
            //int index = userStr1.IndexOf(subStrStatus);
            //Console.WriteLine("starting index is : : "+userStr1.LastIndexOf(subStrStatus));
            Console.WriteLine("word count in string : "+strArray.Length);
            string inputStr = "welcome";
            int count = 0;
            string revStr = "";
            foreach(char c in inputStr)
            {
                count++;
                Console.WriteLine(c);
            }
            Console.WriteLine("Length of the string is : "+count);
            for(int i = inputStr.Length-1; i >= 0; i--)
            {
                revStr += inputStr[i];
            }
            foreach(char c in revStr)
            {
                Console.WriteLine(c);
            }
            if("abcdef" == "acdef")
            {

            }
                Console.ReadLine();
        }
    }
}
