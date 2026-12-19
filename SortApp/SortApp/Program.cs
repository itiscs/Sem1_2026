
using SortApp;

var arr = new SortArray(10);

Console.WriteLine(arr);

//arr.SelectionSort();

arr.BubbleSort();
Console.WriteLine(arr);


//int k = int.Parse(Console.ReadLine());
//Console.WriteLine(arr.BinarySearch(k));



//bool fl = true;
//for (int i = 0; i < 1000; i++)
//{
//    arr.FillArray();
//    arr.SelectionSort();
//    if(!arr.ArrayIsSorted())
//        fl = false;
//}
//Console.WriteLine(fl);

Recursive r = new Recursive();

Console.WriteLine(r.Fact(6));

Console.WriteLine(r.Fibonacсi(20));
