using FractionApp;

object ob = new Object();

Fraction f = new Fraction();

Fraction f2 = new Fraction(-2,-3);

Fraction f3 = new Fraction(-20);

int x = 5, k = 8;


Console.WriteLine("f");
f.ShowFrac();

f.SetChisl(4);
f.SetZnam(5);

f.ShowFrac();

Console.WriteLine("f2");

f2.ShowFrac();

f2.Chis = 5;
f2.Znam = -15;

f2.ShowFrac();


//Console.WriteLine(f2.Equals(f));
Console.WriteLine($"f2 = {f2}");
//f3 = f;
//f.Chis = 56;
Console.WriteLine($"f3 = {f3}");
Console.WriteLine(f2.GetType());


Console.WriteLine($"k = {k} x = {x}");
k = x;
x = 7;
Console.WriteLine($"k = {k} x = {x}");



//f2.Mult(new Fraction(3, 5));

//Console.WriteLine($"f2= {f2}");

//var f5 = Fraction.Mult(f, f2);

Console.WriteLine($"{f} * {f2} = {f*f2}");

Console.WriteLine(++f3);

Console.WriteLine(f3);

var k1 = new Fraction(2, 3);
var k2 = new Fraction(3, 4);

Console.WriteLine($"{k1} < {k2}: {k1<k2}");

Console.WriteLine($"{k1} == {k2}: {k1 == k2}");


//Console.WriteLine(k1.Equals(new int[] {5,6}));


Console.WriteLine(k1.CompareTo(k2));

Fraction[] arr = {new Fraction(23,7),f, k1, f2,f,f2,f3};


Console.WriteLine("****************************************");

for (int i = 0; i < arr.Length; i++)
{
    Console.WriteLine(arr[i]);
}

Console.WriteLine("****************************************");

arr.Sort();

for (int i = 0; i < arr.Length; i++)
{
    Console.WriteLine(arr[i]);
}




