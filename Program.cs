internal class Program
{
    //Verificar si un num es positivo o negativo
    private static void Main(string[] args)
    {
        //Entradas
        Console.WriteLine("*****************");
        Console.WriteLine("Escriba un numero");
        Console.WriteLine("*****************");
        //Procesos
        int num;
        num = Convert.ToInt32(Console.ReadLine());
        //Salidas
        if (num >= 0)
        {
            Console.WriteLine("Su numero es positivo");
        }
        else
        {
            Console.WriteLine("Su numero es negativo");
        }
    }
}