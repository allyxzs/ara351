// GerarSvg.cs — regenera assets/grafico.svg a partir do código.
// Rode com `make grafico`; o CI regenera e confere com git diff.
using System;
using System.IO;

namespace Ara351
{
    public static class GerarSvg
    {
        public static int Main()
        {
            File.WriteAllText("assets/grafico.svg", Svg.GerarGraficoSvg());
            Console.WriteLine("assets/grafico.svg regenerado.");
            return 0;
        }
    }
}
