using System;


namespace Aulas
{
    public class Youtube
    {
        public void Executar()
        {
            Console.Write("Por gentileza, digite o primeiro valor: ");
            float a = float.Parse(Console.ReadLine());

            Console.WriteLine("O valor escrito foi {0}", a);
            Console.WriteLine("Hello World");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Youtube aula = new Youtube();
            aula.Executar();
        }
    }
}
