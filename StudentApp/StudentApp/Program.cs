using StudentApp;

var lst = new List<Person>();
lst.Add(new Student("Иванов", 18, "11-607", 2000m));
lst.Add(new Teacher("Петров", 38, "Информатика", 1000m));
lst.Add(new Person("Сидоров", 28, 100m));

foreach (var pers in lst)
{
    Console.WriteLine(pers.GetType());
    pers.PrintInfo();
    pers.PrintPersonInfo();

    if (pers is Student)
    {
        Console.WriteLine("студент");

    }
    else if (pers is Teacher)
    {
        Console.WriteLine("учитель");
    }
    else
    {
        Console.WriteLine("остальные");
    }
}

Console.WriteLine("************************");
foreach (object ob in lst)
{
    Console.WriteLine(ob.GetType());
    Console.WriteLine(ob);
    Student s = ob as Student;
    if (s == null)
        continue;
    s.PrintInfo();

}


//Person p3 = new Student("ff", 1, "gg", 0m);





return;
var st = new Student("Иванов", 18,"11-607",2000m);

var tc = new Teacher("Петров", 38, "Информатика",1000m);

var p = new Person("Сидоров",28, 100m);
//var p2 = new Person();

st.PrintInfo();
st.PrintPersonInfo();

tc.PrintInfo();
tc.PrintPersonInfo();

p.PrintInfo();
p.PrintPersonInfo();
//p2.PrintPersonInfo();


