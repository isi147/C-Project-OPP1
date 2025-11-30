//Abstract class obyekti yaradilma bilemeyen classlardir
//Asbstract clas yaratmaq ucun abstract keyword-dan istifade edirik
//Abstract class in ininde abstract methodlar ola biler ve normal methodlar da
//abstact keywordu method qarsisinda yazildiqda virtual keyword kimi isleyir

abstract class Person
{
    public abstract void Speak();

}

class Teacher : Person
{
    public override void Speak()
    {
        Console.WriteLine("Teacher speak");
    }
}







class Program
{

}