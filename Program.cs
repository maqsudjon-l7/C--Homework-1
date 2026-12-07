
    //Misoli 1
//string text = Console.ReadLine();     //матнро менависем 
//Console.WriteLine(text + " " + text);    //ду бор такрор чоп мекунад

    //Misoli 2
// Console.Write("Ном: ");    //номро ворид мекунем
// string nom = Console.ReadLine();

// Console.Write("Насаб: ");      //насабро ворид мекунем 
// string nasab = Console.ReadLine();

// Console.WriteLine("Донишчу: " + nom + " " + nasab);     //Dar konsol mebarorad donishju: nom/nasab;



    //Misoli 3
//    //Nomi boziro megirad
// Console.Write("Nomi bozi:  ");
// string bozi = Console.ReadLine();

//  //Janrro megirad;
//  Console.Write("Janr: ");
//  string janr = Console.ReadLine();

// //Dar konsol mebarorad 
// Console.WriteLine($"Тавсия медихам ки {bozi} бози кунед - ин бозии аъло дар жанри {janr} аст!");


  //Misoli 4
// // номро ворид мекунем
// Console.Write("Номро ворид кунед: ");
// string name = Console.ReadLine();

// //натичаро мебарорад
// Console.WriteLine("*********");
// Console.WriteLine("* " + name + " *");
// Console.WriteLine("*********");




//   //Misoli 5

//   // adadro ba string megardonad
// int num = int.Parse(Console.ReadLine());

// // адади пешинаро нишон медихад 
// Console.WriteLine("Пешина: " + (num - 1));

// // адади баъдинаро нишон медихад
// Console.WriteLine("Баъдина: " + (num + 1));




// //Misoli 6;
// // Соли таваллудро мегирем
// Console.Write("Соли таваллуд: ");
// int year = int.Parse(Console.ReadLine());

// // Ҳисоб кардани синну сол
// int age = 2026 - year;

// // Натиҷаро нишон медиҳем
// Console.WriteLine($"Дар соли 2026 шумо {age}-сола мешавед.");





//    //Misoli 7;
//    // Шумораи пораҳои питса
// Console.Write("Пораҳои питса: ");
// int pizza = int.Parse(Console.ReadLine());

// // Шумораи одамон
// Console.Write("Шумораи одамон: ");
// int people = int.Parse(Console.ReadLine());

// // Ҳисоб кардани ҳиссаи ҳар як одам
// int natija = pizza / people;

// // Намоиши натиҷа
// Console.WriteLine($"Ба ҳар кас {natija} порагӣ мерасад.");





// //Misoli 8;
// // Ворид кардани соат
// Console.Write("Соат: ");
// int soat = int.Parse(Console.ReadLine());

// // Ба дакика гардондан
// int minut = soat * 60;

// // Ба сония гардондан
// int seconds = soat * 3600;

// // Натича
// Console.WriteLine($"Дар {soat} соат: {minut} дақиқа ё {seconds} сония ҳаст.");






//Misoli 9;




//Misoli 10;
Console.Write("a = ");
int a = int.Parse(Console.ReadLine());

// Ворид кардани b
Console.Write("b = ");
int b = int.Parse(Console.ReadLine());

// Иваз кардани қиматҳо
int c = a;
a = b;
b = c;

// Намоиши натиҷа
Console.WriteLine($"Акнун a = {a} ва b = {b}");