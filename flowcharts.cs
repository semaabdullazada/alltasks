// ------------------------------------1
// #region SUAL1

// int a = 5;
// int b = 12;
// int sum = a + b;
// Console.WriteLine($"İki ədədin cəmi: {sum}");

// #endregion


// ------------------------------------2


// #region SUAL2

// int width = 8;
// int height = 12;
// int P = 2 * (width + height);
// int S = width * height;

// Console.WriteLine($"Duzbucaglinin perimetri: {P} ve Sahesi {S}-dir");
// #endregion


// ------------------------------------3

// #region SUAL3
//  Console.Write("Musbet ededi daxil edin:");
//  string input = Console.ReadLine();
//  int number = int.Parse(input);
//  int sum=0;

// if (number > 0)
// {
//     while (number > 0)
//     {
//         int qaliq= number%10;
//         sum+=qaliq;
//         number/=10;
//     }
//     Console.WriteLine($"Ededin reqemlerinin cemi {sum} - dir");
// }
// else
// {
//     Console.WriteLine("Musbet eded daxil edin!");
// }
// #endregion

// ------------------------------------4

// #region SUAL4

// Console.Write("Musbet n ededini daxil edin :");
// string input = Console.ReadLine();
// int n = int.Parse(input);
// if (n > 0 && n % 3 == 0)
// {

//     if (n % 7 == 0)
//     {
//         Console.WriteLine("Eded hem 3-e hemde 7-e qaliqsiz bolunur");
//     }

//     else
//     {
//         Console.WriteLine("Eded tekce 3-e qaliqsiz bolunur");
//     }
// }
// else
// {
//         Console.WriteLine("Eded musbet deyil");
// }
// #endregion

// ------------------------------------5

// #region SUAL5 

// Console.Write("n tam ededi daxil edin: ");
// int n = int.Parse(Console.ReadLine());

// Console.Write("m ededini daxil edin: ");
// int m = int.Parse(Console.ReadLine());
// int sum = 0;

// if (n % 2 == 0 && m % 2 == 0)
// {
//     sum = n + m;
//     Console.WriteLine($"Iki ededin cemi {sum} -dir");
// }
// else
// {
//     Console.WriteLine("Hər iki ədəd cüt deyil");
// }
// #endregion

// ------------------------------------6

// #region SUAL6  


// Console.Write("n musbet ededi daxil edin: ");
// int n = int.Parse(Console.ReadLine());

// Console.Write("m musbet ededi daxil edin: ");
// int m = int.Parse(Console.ReadLine());
// int count = 0;

// if (n < m)
// {
//     for (int i = n + 1; i < m; i++)
//     {
//         if (i % 2 != 0)
//         {
//             count++;
//         }
//     }
//     Console.WriteLine($"Tek ededlerin sayi {count}");
// }
// else
// {
//     Console.WriteLine("n ededi mden kicik olmalidir");
// }

// #endregion

// ------------------------------------7

// #region SUAL7 

// Console.Write("n tam ededi daxil edin: ");
// int n = int.Parse(Console.ReadLine());

// if (n > 0)
// {
//     if (n % 2 == 0 && n % 5 == 0)
//     {
//         Console.WriteLine("Eded hem 2-e hemde 5-e qaliqsiz bolunur");
//     }
//     else
//     {
//         Console.WriteLine("Eded qaliqsiz bolunmur");
//     }
// }
// else
// {
//     Console.WriteLine("Musbet eded daxil edin");
// }

// #endregion

// ------------------------------------8

// #region SUAL8

// Console.Write("n ededini daxil edin: ");
// int n=int.Parse(Console.ReadLine());

// Console.Write("m ededini daxil edin: ");
// int m=int.Parse(Console.ReadLine());
// int hasil=0;

// if(n>0 && m > 0)
// {
//     if(n%2!=0 && m % 2 != 0)
//     {
//         hasil=n*m;
//         Console.WriteLine($"Iki ededin hasili: {hasil}");
//     }
//     else
//     {
//         Console.WriteLine("Her iki eded tek deyil");        
//     }
// }
// else
// {
//     Console.WriteLine("Musbet eded daxil edin");
// }
// #endregion

// ------------------------------------9

// #region SUAL9

// int n=12;
// int m=17;
// int sum=0;
// if (n < m)
// {
//     for(int i = n + 1; i < m; i++)
//     {
//         if(i%2==0){sum+=i;}
//     }
// }
// Console.WriteLine($"ededlerin cemi { sum} -dir");

// #endregion