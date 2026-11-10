//------------------------------------SUAL1
// Console.Write("Mehsulun qiymetini daxil edin: ");
// int price = int.Parse(Console.ReadLine());

// Console.Write("Musterinin verdiyi pul: ");
// int balance = int.Parse(Console.ReadLine());
// int customers_m = 0;//musteriye qaytarilan pul

// if(price>0 && balance>0){
// if (price < balance)
// {
//     customers_m=balance-price;
//     Console.WriteLine($"Musteriye qaytarilan pul: {customers_m }");
// }
// else
// {
//     customers_m=price-balance;
//     Console.WriteLine($"{customers_m} manat pulunuz catmir");
// }
// }
// else
// {
//     Console.WriteLine("Musbet eded daxil edin");
// }


//------------------------------------SUAL2

// Console.Write("Yashinizi daxil edin: ");
// int age=int.Parse(Console.ReadLine());
// int ticket_price=0;

// if(age>0){
// if (age < 12)
// {
//     ticket_price=5;
//     Console.WriteLine($"Biletinizin qiymeti {ticket_price}");
// }
// else
// {
//     ticket_price=8;
//     Console.WriteLine($"Biletinizin qiymeti {ticket_price}");
// }
// }
// else
// {
//     Console.WriteLine("Musbet eded daxil edin");
// }

//------------------------------------SUAL3

// Console.Write("Imtahan balinizi daxil edin: ");
// int score = int.Parse(Console.ReadLine());

// if(score>=0 && score <= 100)
// {
//     if(score>51){
//     Console.WriteLine("Kechdi");
//     }
//     else
//     {
//         Console.WriteLine("Kesildi");
//     }
// }
// else
// {
//     Console.WriteLine("0-100 arasinda daxil edin");
// }


//------------------------------------SUAL4

// Console.Write("Sifarisin meblegini daxil edin: ");
// int price = int.Parse(Console.ReadLine());

// if(price>0){
// if (price > 50)
// {
//     Console.WriteLine("Chatdirilma pulsuzdur");
// }
// else
// {
//     Console.WriteLine($"Chatdirilma: {price+5}");
// }
// }
// else
// {
//     Console.WriteLine("Musbet eded daxil edin");
// }

//------------------------------------SUAL5


// Console.Write("Tam eded daxil edin: ");
// int number = int.Parse(Console.ReadLine());

// if (number > 0)
// {
//     Console.WriteLine("Eded musbet edin");
// }
// else if (number < 0)
// {
//     Console.WriteLine("Eded menfidir");
// }
// else
// {
//     Console.WriteLine("Eded sifirdir");
// }


//------------------------------------SUAL6

// Console.Write("Musbet eded daxil edin: ");
// int n = int.Parse(Console.ReadLine());

// if(n>0){
// for(int i = 1; i <= n; i++)
// {
//  Console.WriteLine(i);
// }
// }
// else
// {
//     Console.WriteLine("Musbet eded daxil edin: ");
// }


//------------------------------------SUAL7


// Console.Write("Musbet n ededini daxil edin: ");
// int n = int.Parse(Console.ReadLine());
// int sum = 0;
// if (n > 0)
// {
//     for (int i = 1; i <= n; i++)
//     {
//         sum += i;
//     }
//         Console.WriteLine($"1-den {n}-e kimi ededlerin cemi: {sum}");
// }
// else
// {
// Console.WriteLine("Musbet eded daxil edin");
// }


//------------------------------------SUAL8


// Console.Write("n tam ededi daxil edin: ");
// int n = int.Parse(Console.ReadLine());
// int hasil = 1;
// for(int i = 1; i <= 10; i++)
// {
//     hasil=n*i;
// Console.WriteLine($"{n} * {i} = {hasil}");
// }


//------------------------------------SUAL9


// int sum = 0;
// for (int i = 1; i <= 7; i++)
// {
//     Console.Write($"{i}-ci gun oxunan sehifeni daxil edin: ");
//     int page = int.Parse(Console.ReadLine());
//     sum += page;

// }
// Console.WriteLine($"7 gunluk oxunan sehifelerin cemi: {sum}");

//------------------------------------SUAL10


// Console.Write("n-ededini daxil edin: ");
// int n = int.Parse(Console.ReadLine());

// if (n > 0)
// {
//     for (int i = n; i >= 1; i--)
//     {
//         Console.WriteLine(i);
//     }

// }
// else
// {
//     Console.WriteLine("Musbet eded daxil edin");
// }


//------------------------------------SUAL11

// Console.Write("telebe sayini daxil edin: ");
// int n = int.Parse(Console.ReadLine());
// int success = 0;
// int fail = 0;


// for (int i = 1; i <= n; i++)
// {
//     Console.Write($"{i}-ci telebenin balini daxil edin: ");
//     int score = int.Parse(Console.ReadLine());

//     while (score < 0 || score > 100)
//     {
//         Console.Write($"{i}-ci telebenin balini musbet daxil edin: ");
//         score = int.Parse(Console.ReadLine());
//     }

//     if (score > 51)
//     {
//         success++;
//     }
//     else
//     {
//         fail++;
//     }

// }
// Console.WriteLine($"Kecenlerin sayi: {success},Kesilenlerin sayi {fail}");


//------------------------------------SUAL12


// Console.Write("say daxil edin: ");
// int count = int.Parse(Console.ReadLine());
// int sum = 0;
// if (count > 0)
// {
//     for (int i = 1; i <= count; i++)
//     {
//         Console.Write($"{i}-ci ededi daxil edin: ");
//         int number = int.Parse(Console.ReadLine());
//         if (number > 0 && number % 2 == 0)
//         {
//             sum += number;
//         }
//     }
//     Console.WriteLine($"Musbet ededlerin cemi: {sum}");
// }
// else
// {
//     Console.WriteLine($"{count} Musbet eded olmalidir");
// }
