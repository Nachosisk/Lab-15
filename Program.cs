clothes[] arr = new clothes[4];
Console.WriteLine("Введите размер футболки");
int a = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите цену футболки");
int b = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите цвет футболки");
string c = Console.ReadLine();
TShirt TShirt = new TShirt(a, b, c);
arr[0] = TShirt;
Console.WriteLine("Введите размер штанов");
int a1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите цену штанов");
int b1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите цвет штанов");
string c1 = Console.ReadLine();
shtan shtan = new shtan(a1, b1, c1);
arr[1] = shtan;
Console.WriteLine("Введите размер юбки");
int a2 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите цену юбки");
int b2 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите цвет юбки");
string c2 = Console.ReadLine();
ubca ubca = new ubca(a1, b1, c1);
arr[2] = ubca;
Console.WriteLine("Введите размер галстука");
int a3 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите цену галстука");
int b3 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите цвет галстука");
string c3 = Console.ReadLine();
galstuk galstuk = new galstuk(a3, b3, c3);
arr[3] = galstuk;
atele atele = new atele(arr);
atele.Manclothes();
atele.Womanclothes();
interface Manclothes
{
    bool odetMan();
}
interface Womanclothes
{
    bool odetWoman()
    {
        return false;
    }
}

abstract class clothes : Manclothes, Womanclothes
{
    public int rasmer = 60;
    public int money = 1000;
    public string colour = "white";
    public string name = "";
    public clothes(int rasmer, int money, string colour)
    {
        this.rasmer = rasmer;
        this.money = money;
        this.colour = colour;
    }
    public virtual bool odetMan()
    {
        return false;
    }
    public virtual bool odetWoman()
    {
        return false;
    }
}
class TShirt : clothes
{

    public TShirt(int rasmer, int money, string colour) : base(rasmer, money, colour)
    {
        this.rasmer = rasmer;
        this.money = money;
        this.colour = colour;
    }
    public override bool odetWoman()
    {
        name = "Футболка";
        return true;
    }
    public override bool odetMan()
    {
        name = "Футболка";
        return true;
    }
}
class shtan : clothes
{

    public shtan(int rasmer, int money, string colour) : base(rasmer, money, colour)
    {
        this.rasmer = rasmer;
        this.money = money;
        this.colour = colour;
    }
    public override bool odetWoman()
    {
        name = "Штаны";
        return true;
    }
    public override bool odetMan()
    {
        name = "Штаны";
        return true;
    }
}
class ubca : clothes
{

    public ubca(int rasmer, int money, string colour) : base(rasmer, money, colour)
    {
        this.rasmer = rasmer;
        this.money = money;
        this.colour = colour;
    }
    public override bool odetWoman()
    {
        name = "Юбка";
        return true;
    }
}
class galstuk : clothes
{

    public galstuk(int rasmer, int money, string colour) : base(rasmer, money, colour)
    {
        this.rasmer = rasmer;
        this.money = money;
        this.colour = colour;
    }
    public override bool odetMan()
    {
        name = "Галстук";
        return true;
    }
}
class atele
{
    public clothes[] arr;
    public atele(clothes[] arr)
    {
        this.arr = arr;
    }
    public void Manclothes()
    {
        Console.WriteLine("Мужская одежда:");
        foreach (clothes c in arr)
        {
            if (c.odetMan())
            {
                Console.WriteLine(c.name);
            }
        }
    }
    public void Womanclothes()
    {
        Console.WriteLine("Женская одежда:");
        foreach (clothes c in arr)
        {
            if (c.odetWoman())
            {
                Console.WriteLine(c.name);
            }
        }
    }
}
