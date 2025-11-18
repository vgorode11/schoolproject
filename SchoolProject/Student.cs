using System;

class Student
{
    private static readonly char[] алфавит = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
    private static int счетчикБукв = 0;

    public string Имя { get; private set; }
    public int Класс { get; private set; }
    public double СреднийБал { get; private set; }
    public string УровеньОбразования { get; private set; }

    
    public Student()
    {
        if (счетчикБукв >= алфавит.Length)
        {
 
            Имя = "Z";
        }
        else
        {
            Имя = алфавит[счетчикБукв].ToString();
            счетчикБукв++;
        }
        Класс = 1;
        СреднийБал = 5;
        ОбновитьУровень();
    }

    public Student(string имя, int класс, double среднийБал)
    {
        if (класс < 1 || класс > 11)
            throw new ArgumentException("Некорректный номер класса");
        if (среднийБал < 0 || среднийБал > 5)
            throw new ArgumentException("Некорректный средний бал");
        Имя = имя;
        Класс = класс;
        СреднийБал = среднийБал;
        ОбновитьУровень();
    }

    public void Pass()
    {
        if (Класс >= 11)
            throw new InvalidOperationException("Ученик уже в старшем классе");
        Класс++;
        ОбновитьУровень();
    }

    private void ОбновитьУровень()
    {
        if (Класс <= 4)
            УровеньОбразования = "elementary";
        else if (Класс <= 8)
            УровеньОбразования = "middle";
        else
            УровеньОбразования = "high";
    }

    public override string ToString()
    {
        return $"{Имя}, {УровеньОбразования}, {Класс} класс, {СреднийБал} балла";
    }
}