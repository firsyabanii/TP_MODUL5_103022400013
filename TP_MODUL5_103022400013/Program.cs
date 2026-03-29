using System;

public class HaloGeneric
{
    public void SapaUser<T>(T input)
    {
        Console.WriteLine($"Halo user {input}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        HaloGeneric halo = new HaloGeneric();
        string namaPraktikan = "Ezra"; 
        halo.SapaUser(namaPraktikan);

    }
}
public class DataGeneric<T>
{
    private T data;

    public DataGeneric(T data)
    {
        this.data = data;
    }

    public void PrintData()
    {
        Console.WriteLine($"Data yang tersimpan adalah: {data}");
    }
}