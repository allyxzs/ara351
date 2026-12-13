// Program.cs — ponto de entrada do ARA 351.
// Linguagem principal: C#.
using System;
using System.Text;

namespace Ara351
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            return Cli.Executar(args);
        }
    }
}
