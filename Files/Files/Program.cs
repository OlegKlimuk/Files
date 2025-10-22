//13.1
/*
//1
int.TryParse(Console.ReadLine(), out int f);
Random random = new Random();
using (var fs = File.Create("file1"))
using (var bw = new BinaryWriter(fs))
    for (int i = 0; i < f; i++)
        bw.Write(random.Next(-100, 100));

using (var fs2 = File.Create("file2"))
using (var fs1 = File.OpenRead("file1"))
using (var br = new BinaryReader(fs1))
using (var bw = new BinaryWriter(fs2))
{
    for (int i = 0; i < f; i++)
    {
        int num = br.ReadInt32();
        if (num % 2 == 0)
            bw.Write(num);
    }
}

using (var fs1 = File.OpenRead("file2"))
using (var br = new BinaryReader(fs1))
    while (fs1.Position < fs1.Length)
        Console.WriteLine(br.ReadInt32());
*/

/*
//2     
using System;

int.TryParse(Console.ReadLine(), out int T);
using (var txt = File.Create("N.txt"))
using (var bin = new BinaryWriter(txt))
    for (int i = 0; i < T; i++)
        bin.Write(random.Next(-100, 100));

long result = 1;

using (var fs1 = File.OpenRead("N.txt"))
using (var br = new BinaryReader(fs1))
    while (fs1.Position < fs1.Length)
        result *= br.ReadInt32();

Console.WriteLine(result);
*/

/*
//3
using System.Runtime.Serialization.Formatters.Binary;

Console.Write("Введите колличество символов: ");
int.TryParse(Console.ReadLine(), out int count);
Console.Write("Введите m: ");
int.TryParse(Console.ReadLine(), out int m);
Console.Write("Введите n: ");
int.TryParse(Console.ReadLine(), out int n);
Random r = new Random();
using (var txtf = File.Create("f.txt"))
using (var binf = new BinaryWriter(txtf))
    for (int i = 0; i < count; i++)
    {
        binf.Write(r.Next(-100, 100));
        
    }

using (var txtg = File.Create("g.txt"))
using (var txtf = File.OpenRead("f.txt"))
using (var binf = new BinaryReader(txtf))
using (var bing = new BinaryWriter(txtg))
    for (int i = 0; i < count; i++)
    {
        int g = binf.ReadInt32();
        if (g % m == 0 && g % n != 0)
            bing.Write(g);

    }
using (var txtg = File.OpenRead("g.txt"))
using (var bing = new BinaryReader(txtg))
    while (txtg.Position < txtg.Length)
    {
        int g = bing.ReadInt32();
        Console.Write($"{g}, ");
    }
*/

/*
//4
using System;
using System.Net.NetworkInformation;

Console.Write("Введите колличество чисел: ");
int.TryParse(Console.ReadLine(), out int T);
Random random = new Random();
using (var txt = File.Create("N.txt"))
using (var bin = new BinaryWriter(txt))
    for (int i = 0; i < T; i++)
        bin.Write(random.Next(-100, 100));
long l = 0;
using (var txt = File.OpenRead("N.txt"))
using (var g = new BinaryReader(txt))
    for (int i = 0; i < T; i+=2)
    {
        int nummer = g.ReadInt32();
        int num = g.ReadInt32();
        if (nummer == -num)
        {
            l++;
        }
    };
Console.WriteLine($"Колличество противоположных пар: {l}.");
*/

/*
//5
Console.Write("Введите колличество чисел: ");
int.TryParse(Console.ReadLine(), out int f);
Random r = new Random();
using (var txtf = File.Create("f.txt"))
using (var binf = new BinaryWriter(txtf))
    for (int i = 0; i < f; i++)
        binf.Write(r.Next(-100, 100));

long l = 0;
using (var txtf = File.OpenRead("f.txt"))
using (var binf = new BinaryReader(txtf))
using (var txtg = File.Create("g.txt"))
using (var bing = new BinaryWriter(txtg))
    while (txtf.Position < txtf.Length)
    {
        int num = binf.ReadInt32();
        bing.Seek(0, SeekOrigin.Begin);
        bool exist = false;
        while (txtf.Position < txtg.Length)
        {
            if (binf.ReadInt32() == num)
            {
                exist = true;
                break;
            }
        }
        if (!exist)
            bing.Write(num);
    }

using (var txtg = File.OpenRead("g.txt"))
    Console.Write(txtg);
*/

/*
//6
using System.Net;

Console.Write("Введите колличество чисел: ");
int.TryParse(Console.ReadLine(), out int count);
Console.Write("Введите K: ");
int.TryParse(Console.ReadLine(), out int K);
Random r = new Random();

using (var N = File.Create("N.txt"))
using (var bin  = new BinaryWriter(N))
    for (int i = 0; i < count; i++)
        bin.Write(r.Next(-100, 100));

using (var N2 = File.Create("N2.txt"))
using (var N = File.OpenRead("N.txt"))
using (var bin2 = new BinaryReader(N))
using (var bin = new BinaryWriter(N2))
    for(int i = 0;i < count;i++)
    {
        int num = bin2.ReadInt32();
        if (num % K == 0 && num != 0)
            bin.Write(num);
    }

using (var N2 = File.OpenRead("N2.txt"))
using (var bin2 = new BinaryReader(N2))
{
    while (N2.Position < N2.Length)
    {
        int v = bin2.ReadInt32();
        Console.WriteLine(v);
    }
}
*/

/*
//7
Console.Write("Введите колличество цифр в файле: ");
int.TryParse(Console.ReadLine(), out int Nlenght);
Random r = new Random();
using (var N = File.Create("N.txt"))
using (var bin = new BinaryWriter(N))
    for (int i = 0; i < Nlenght; i++)
        bin.Write(r.Next(-100, 100));

int Max = -101;
int Min = 101;

using (var N = File.OpenRead("N.txt"))
using (var bin = new BinaryReader(N))
{
    for (int i = 0; i < Nlenght; i++)
    {
        int num = bin.ReadInt32();
        if (Max < num)
            Max = num;

        if (Min > num)
            Min = num;
    }
    Console.WriteLine($"SummMinMax = {Min + Max}");
}
*/

/*
//8
Console.Write("Введите колличество цифр в файле: ");
int.TryParse(Console.ReadLine(), out int Nlenght);
Random r = new Random();
using (var N = File.Create("N.txt"))
using (var bin = new BinaryWriter(N))
    for (int i = 0; i < Nlenght; i++)
        bin.Write(r.Next(-100, 100));

int count = 1;

using (var N = File.OpenRead("N.txt"))
using (var num = File.Create("Num"))
using (var binum = new BinaryWriter(num))
using (var bin = new BinaryReader(N))
using (var binread = new BinaryReader(num))
{
    for (int i = 0; i < Nlenght; i++)
    {
        int nummer = bin.ReadInt32();
        count *= nummer;
        binum.Write(count);

    }
}

using (var N = File.OpenRead("Num"))
using (var bin = new BinaryReader(N))
{
    for (int i = 0; i < Nlenght; i++)
    {
        int nummer = bin.ReadInt32();
        Console.WriteLine(nummer);
    }
}
*/

/*
//9
Console.Write("Введите колличество чисел: ");
int.TryParse(Console.ReadLine(), out int N);
Console.Write("Введите K: ");
int.TryParse(Console.ReadLine(), out int K);
Random r = new Random();

using (var f = File.Create("f"))
using (var bin = new BinaryWriter(f))
    for (int i = 0; i < N; i++)
        bin.Write(r.Next(-100, 100));

using (var f2 = File.Create("f2"))
using (var f = File.OpenRead("f"))
using (var bin2 = new BinaryReader(f))
using (var bin = new BinaryWriter(f2))
    for (int i = 0; i < N; i++)
    {
        int num = bin2.ReadInt32();
        if (num % K != 0 && num != 0)
            bin.Write(num);
    }

using (var f2 = File.OpenRead("f2"))
using (var bin2 = new BinaryReader(f2))
{
    while (f2.Position < f2.Length)
    {
        int v = bin2.ReadInt32();
        Console.WriteLine(v);
    }
}
*/

/*
//10
Console.Write("Введите колличество чисел: ");
int.TryParse(Console.ReadLine(), out int flenght);
Random r = new Random();

using (var f = File.Create("f"))
using (var bin = new BinaryWriter(f))
    for (int i = 0; i < flenght; i++)
        bin.Write(r.Next(-100, 100));

using (var f = File.OpenRead("f"))
using (var bin = new BinaryReader(f))
    for (int i = 0; i < flenght; i++)
    {
        int num = bin.ReadInt32();
        if (num % 2 == 0 && (num / 2) % 2 != 0)
            Console.WriteLine(num);
    }
*/

/*
//11
using System.Text.RegularExpressions;

Console.Write("Введите колличество чисел: ");
int.TryParse(Console.ReadLine(), out int flenght);
Random r = new Random();

using (var f = File.Create("f"))
using (var bin = new BinaryWriter(f))
    for (int i = 0; i < flenght; i++)
        bin.Write(r.Next(-100, 100));

using (var f = File.OpenRead("f"))
using (var bin = new BinaryReader(f))
    for (int i = 0; i < flenght; i++)
    {
        int num = bin.ReadInt32();
        if ( (int)Math.Sqrt(num) % 2 != 0)
            Console.WriteLine(num);
    }
*/

/*
//12
Console.Write("Введите колличество чисел: ");
int.TryParse(Console.ReadLine(), out int Nlenght);
Random r = new Random();

using (var N = File.Create("N"))
using (var bin = new BinaryWriter(N))
    for (int i = 0; i < Nlenght; i++)
        bin.Write(r.Next(-100, 100));

int Max = -101;

using (var N = File.OpenRead("N"))
using (var bin = new BinaryReader(N))
    for (int i = 1; i <= Nlenght; i++)
    {

        int num = bin.ReadInt32(); 
        if (i % 2 != 0 && Max < Math.Abs(num))
            Console.WriteLine(Math.Abs(num));
    }
*/

/*
//13
Console.Write("Введите колличество чисел: ");
int.TryParse(Console.ReadLine(), out int flenght);
Random r = new Random();

using (var f = File.Create("f"))
using (var bin = new BinaryWriter(f))
    for (int i = 0; i < flenght; i++)
        bin.Write(r.Next(-100, 100));


using (var f = File.OpenRead("f"))
using (var bin = new BinaryReader(f))
using (var g = File.Create("g"))
using (var bing = new BinaryWriter(g))
using (var binread = new BinaryReader(g))
    for (int i = 0; i < flenght; i++)
    {

        int num = bin.ReadInt32();
        int count = 0;
        g.Position = 0;
        while (g.Position < g.Length)
        {
            int gread = binread.ReadInt32();
            if (num == gread)
                count++;

        }
        if (count == 0)
        {
            bing.Write(num);
            Console.WriteLine(num);
        }
    }
*/

/*
//13,2
//2

using (var Bibl = File.OpenRead("Bibl"))
using (var bin = new BinaryReader(Bibl))
{
    while (Bibl.Position < Bibl.Length)
    {
        string avtor1 = bin.ReadString();
        string NameBook = bin.ReadString();
        int year = bin.ReadInt32();
        Console.WriteLine($"{avtor1}, {NameBook}, {year}.");
    }
}
//a)
Console.WriteLine("а)");
Console.Write("Укажите автора: ");
string avtor = Console.ReadLine();
using (var Bibl = File.OpenRead("Bibl"))
using (var bin = new BinaryReader(Bibl))
{
    while (Bibl.Position < Bibl.Length)
    {
        string avtor1 = bin.ReadString();
        string NameBook = bin.ReadString();
        int year = bin.ReadInt32();
        if (avtor == avtor1 && year >= 1960)
            Console.WriteLine($"{avtor1}, {NameBook}, {year}.");
    }
}
Console.WriteLine(" ");
//б)
Console.WriteLine("б)");
using (var Bibl = File.OpenRead("Bibl"))
using (var bin = new BinaryReader(Bibl))
{
    while (Bibl.Position < Bibl.Length)
    {
        string avtor1 = bin.ReadString();
        string NameBook = bin.ReadString();
        int year = bin.ReadInt32();
        if (NameBook == "Информатика")
            Console.WriteLine($"{avtor1}, {NameBook}, {year}.");
    }
}
*/

/*
//3
using (var T = File.OpenRead("T"))
using (var bin = new BinaryReader(T))
{
    while (T.Position < T.Length)
    {
        string Tbin = bin.ReadString();
        string Numerbin = bin.ReadString();
        Console.WriteLine($"{Numerbin}.");
    }
}



Console.Write("Фамилия Инициалы: ");
string HomoHabilis = Console.ReadLine();
using (var T = File.OpenRead("T"))
using (var bin = new BinaryReader(T))
{
    while (T.Position < T.Length)
    {
        string NumberPhone = bin.ReadString();
        string HomoSapiens = bin.ReadString();
        var split = HomoSapiens.Split();
        string Homo = $"{split[0]} {split[1][0]}.{split[2][0]}";
        if (HomoSapiens == HomoHabilis)
            Console.WriteLine($"{HomoSapiens}, {NumberPhone}.");
    }
}
*/

/*
//4
//using (var dates = File.OpenRead("dates"))
//using (var reader = new BinaryReader(dates))
//{

//    while (dates.Position < dates.Length)
//    {
//        int day = reader.ReadInt32();
//        int month = reader.ReadInt32();
//        int year = reader.ReadInt32();
//        Console.WriteLine($"{year}.{month}.{day}");
//    }
//}

//a)
//Console.WriteLine("a)");
//using (var dates = File.OpenRead("dates"))
//using (var reader = new BinaryReader(dates))
//{
//    int Max = 2025;
//    while (dates.Position < dates.Length)
//    {
//        int day = reader.ReadInt32();
//        int month = reader.ReadInt32();
//        int year = reader.ReadInt32();
//        if (year == Max)
//            Console.WriteLine($"{year}.{month}.{day}");
//        Max--;
//    }
//}

//б)
//Console.WriteLine("б)");
//using (var dates = File.OpenRead("dates"))
//using (var reader = new BinaryReader(dates))
//{
//    while (dates.Position < dates.Length)
//    {
//        int day = reader.ReadInt32();
//        int month = reader.ReadInt32();
//        int year = reader.ReadInt32();
//        if (month >= 3 && month <= 5)
//            Console.WriteLine($"{year}.{month}.{day}");
//    }
//}

//в)
Console.WriteLine("в)");
using (var dates = File.OpenRead("dates"))
using (var reader = new BinaryReader(dates))
{
    int Min = 0;
    while (dates.Position < dates.Length)
    {
        int day = reader.ReadInt32();
        int month = reader.ReadInt32();
        int year = reader.ReadInt32();
        if (year > Min)
            Min = year;
    }
    Console.WriteLine($"{Min}г");
}
*/



