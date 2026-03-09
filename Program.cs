// // Task1
// int n = Convert.ToInt32(Console.ReadLine());
// int[] numbers = new int [n];
// for (int i = 0; i < n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }
// System.Console.WriteLine(numbers[0]);



// // // Task2
// int n = Convert.ToInt32(Console.ReadLine());
// int[] numbers = new int [n];
// for (int i = 0; i < n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }
// System.Console.WriteLine(numbers[n-1]);


// // Task3
// int n = Convert.ToInt32(Console.ReadLine());
// int[] numbers = new int [n];
// int sum = 0;
// for (int i = 0; i < n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }
// for ( int i = 0; i < n; i++ )
// {
//     sum += numbers[i];
// }
//     System.Console.WriteLine($"Otvet: {sum}");   

// Task4
// int n = Convert.ToInt32(Console.ReadLine());
// int[] numbers = new int [n];
// for (int i = 0; i < n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }
// for ( int i = 0; i < n; i++ )
// {
//     if ( numbers[i] % 2 ==0)
//     System.Console.WriteLine($"Otvet{numbers[i]}");   
// }

// Task5
// int n = Convert.ToInt32(Console.ReadLine());
// int[] numbers = new int [n];
// for (int i = 0; i < n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// } 
// System.Console.WriteLine($"Max:{numbers.Max()}");



// Task6
// int n = Convert.ToInt32(Console.ReadLine());
// int[] numbers = new int [n];
// for (int i = 0; i < n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }
// for ( int i = 0; i < n; i++ )
// {
//     if ( numbers[i]%2==0 )
//     System.Console.WriteLine($"Odd numbers: {numbers[i]}");   
// }

// Task7
// int n = Convert.ToInt32(Console.ReadLine());
// int[] numbers = new int [n];
// for (int i = 0; i < n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }
// System.Console.WriteLine($"Otvet: {numbers.Min()}"); 



// Task8
// int n = Convert.ToInt32(Console.ReadLine());
// int[] numbers = new int [n];
// for (int i = 0; i < n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }
// for ( int i = 0; i < n; i++ )
// {
//     if (numbers[i] > 0)
//     numbers[i] = 0; 
//     System.Console.WriteLine($"Otvet: {numbers[i]}");   
// }



// Task9
// int n = Convert.ToInt32(Console.ReadLine());
// int[] numbers = new int [n];
// for (int i = 0; i < n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }
// Array.Reverse(numbers);
// for (int i = 0; i < n; i++)
// {   
//     System.Console.WriteLine($"Answer :{numbers[i]}");
// }


// Task9
// int n = Convert.ToInt32(Console.ReadLine());
// int[] numbers = new int [n];
// int cnt = 0;
// int R = Convert.ToInt32(Console.ReadLine());
// for (int i = 0; i < n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < n; i++)
// {   
//     if ( R == numbers[i] ) cnt++;
// }
//  System.Console.WriteLine($"Answer : {cnt}");


// Task10
// int n = Convert.ToInt32(Console.ReadLine());
// int[] numbers = new int [n];
// int mult = 1;
// for (int i = 0; i < n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < n; i++)
// {
//     mult *= numbers[i];
// }
// System.Console.WriteLine($"The answer: {mult}");


// Task11
// int n = Convert.ToInt32(Console.ReadLine());
// int[] numbers = new int [n];
// int tak = 0;
// for (int i = 0; i < n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < n-1; i++)
// {
//     if ( numbers[i] > 0 && numbers[i + 1] > 0 || numbers[i] < 0 && numbers[i + 1] < 0) tak = tak+1;
// }
// if (tak > 0)
// {
//     System.Console.WriteLine("Yes");
// }
// else System.Console.WriteLine("No");

// Task12
// int n = Convert.ToInt32(Console.ReadLine());
// int[] numbers = new int [n];

// int sum = 0;
// for (int i = 0; i < n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < n; i++)
// {
//     sum += numbers[i];
// }
// System.Console.WriteLine($"The answer: {sum}");


// int FindMinimum(int a, int b, int c, int d)
// {
//     if ( a<b && a<c && a<d )
//     return a;
//     else if ( a>b && c>b && d>b )
//     return b;
//     else if ( c<a && c<b && c<d )
//     return c;
//     else return d;
// }
// int a = 4;
// int b = 2;
// int c = 6;
// int d = 7;
// System.Console.WriteLine(FindMinimum(a,b,c,d));


// float AverageOfNumbers(float a, float b, float c, float d)
// {

//     return (a+b+c+d)/4;
// }
// System.Console.WriteLine(AverageOfNumbers(2,3,3,2));



// int ConvertToSeconds(int a)
// {
//     return a * 60;
// }
// System.Console.WriteLine($"Seconds: {ConvertToSeconds(8)}");



// char CheckGrade(int grade)
// {
//     int bal = Convert.ToInt32(Console.ReadLine());
//     if ( bal>= 90 && bal <= 100) {
//         return 'A';
//     } 
//     else if (bal >= 80 && bal <= 89) {
//         return 'B';
//     } 
//     else if (bal >= 70 && bal <= 79) {
//         return 'C';
//     } 
//     else if (bal >= 60 && bal <= 69) {
//         return 'D';
//     } 
//     else {
//         return 'F';
//     }
// }
// System.Console.WriteLine(CheckGrade(100));




// int Sum(int n) {
//     int first = n / 100;
//     int second = (n / 10) % 10;
//     int third = n % 10; 

//     return first + second + third;
// }
// System.Console.WriteLine(Sum(123));


// int Sum(int n) {
//     int first = n / 1000;
//     int second = (n / 100) % 10;
//     int third = (n / 10) % 10; 
//     int fourth = n%10;

//     return first + second + third + fourth;
// }
// System.Console.WriteLine(Sum(124));




// int GetCube(int a) {
//     return a * a * a;
// }
// int  GetSquare(int a) {
//     return a * a;
// }
// int GetFinal()
// {
//     return GetCube(2) / GetSquare(2);
// }
// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(GetFinal());


// int EvenCount(int n)
// {
//     int count = 0;
//     for (int i = n; i > 0; i/=10)
//     {
//         if ( i%2==0 ) count++;
//     }
//     return count;
// }
// int b = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(EvenCount(22));




// HomeTask
// /task1
//int EvenCount(int n)
//{
//    int cnt=0;
//    for(int i=n; i>0; i/=10)
//    {
//        if(i%10 % 2 == 0)
//        {
//            cnt++;
//        }
//    }
//    return cnt;
//}
//int OddCount(int n)
//{
//    int cnt=0;
//    for(int i=n; i>0; i/=10)
//    {
//        if( i%10 % 2!=0)
//        {
//            cnt++;
//        }
//    }
//    return cnt;
//}
//int DigitCount(int n)
//{
//    int cnt=0;
//    for(int i=n; i>0; i/=10)
//    {
//        cnt++;
//    }
//    return cnt;
//}
//
//int SumDigit(int n)
//{
//    int sum=0;
//    for(int i=n; i>0; i/=10)
//    {
//        sum +=i%10;
//    }
//    return sum;
//}
//
//
//int n = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine($"Even:{EvenCount(n)}");
//Console.WriteLine($"Odd:{OddCount(n)}");
//Console.WriteLine($"Digit:{DigitCount(n)}");
//Console.WriteLine($"Sum:{SumDigit(n)}");



//task2
//int Add(int a, int b)
//{
//  return a+b;
//}
//
//int Subtract(int a, int b)
//{
//    return a-b;
//}
//
//int Multiply(int a, int b)
//{
//    return a*b;
//}
//int Division(int a, int b)
//{
//    return a/b;
//}
//int a = Convert.ToInt32(Console.ReadLine());
//int b = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine($"Add:{Add( a,b)}");
//Console.WriteLine($"Subtract:{Subtract ( a,b)}");
//Console.WriteLine($"Multiply:{Multiply ( a,b)}");
//Console.WriteLine($"Division:{Division ( a,b)}");

//task4
//int Pow(int x, int y)
//{
//    int result = 1;
//
//    for (int i = 0; i < y; i++)
//    {
//        result = result * x;
//    }
//
//    return result;
//}
//int x = Convert.ToInt32(Console.ReadLine());
//int y = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine(Pow(x,y));


//task5
//void Swap(ref int a, ref int b)
//{
//    int temp = a;
//    a = b;
//    b = temp;
//}
//System.Console.Write($"x = ");
//int x = Convert.ToInt32(Console.ReadLine());
//System.Console.Write($"y = ");
//int y = Convert.ToInt32(Console.ReadLine());
//
//Swap(ref x, ref y);
//
// Console.WriteLine($"x = {y} y = {x}");


//task6
// int  Divisors(int x)
//    {
//      
//        for (int i = 1; i <= x; i++)
//        {
//            if (x % i == 0)
//            {
//              Console.WriteLine(i);
//            }
//        }
//        return x;
//    }
//    int x = Convert.ToInt32(Console.ReadLine());
//
//       Console.WriteLine(Divisors(x));
//


// 8
//     int MinNumber(int a, int b, int c, int d)
// {
//     int min =a;
// 
//     if(b<min) min=b;
//     if(c<min) min=c;
//     if(d<min) min=d;
// 
//     return min;
// }
//  int a = Convert.ToInt32(Console.ReadLine());
//  int b = Convert.ToInt32(Console.ReadLine());
//  int c = Convert.ToInt32(Console.ReadLine());
//  int d = Convert.ToInt32(Console.ReadLine());
// 
//  Console.WriteLine(MinNumber(a, b, c, d));
   
//9
//int Min(int val1, int val2)
//{
//    if(val1<val2) return val1;
//
//    else return val2;
//}
//int val1 = Convert.ToInt32(Console.ReadLine());
//int val2 = Convert.ToInt32(Console.ReadLine());
//
//Console.WriteLine(Min(val1, val2));
 
 //10
 // int Max(int val1, int val2)
 // {
 //     if(val1<val2) return val2;
 // 
 //     else return val1;
 // }
 // int val1 = Convert.ToInt32(Console.ReadLine());
 // int val2 = Convert.ToInt32(Console.ReadLine());
 // 
 // Console.WriteLine(Max(val1, val2));