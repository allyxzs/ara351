// Raizes.cs — sistemas de raízes, matrizes de Cartan e Dynkin.
using System;
using System.Collections.Generic;

namespace Ara351
{
    /// <summary>
    /// Sistemas de raízes de posto 1 e 2: A1 (sl2), A2 (sl3), B2 (so5)
    /// e G2. Matriz de Cartan exata, determinante, raízes de A2 no plano
    /// e ângulos entre raízes simples.
    /// </summary>
    public static class Raizes
    {
        public static string[] Tipos => new[] { "A1", "A2", "B2", "G2" };

        /// <summary>Matriz de Cartan A_ij = 2(alfa_i,alfa_j)/(alfa_j,alfa_j).</summary>
        public static Matriz Cartan(string tipo)
        {
            switch ((tipo ?? "").ToUpperInvariant())
            {
                case "A1":
                    return Matriz.DeInts(new long[,] { { 2 } });
                case "A2":
                    return Matriz.DeInts(new long[,] { { 2, -1 }, { -1, 2 } });
                case "B2":
                    return Matriz.DeInts(new long[,] { { 2, -2 }, { -1, 2 } });
                case "G2":
                    return Matriz.DeInts(new long[,] { { 2, -1 }, { -3, 2 } });
                default:
                    return null;
            }
        }

        public static int Posto(string tipo) => Cartan(tipo)?.N ?? 0;

        /// <summary>Número de raízes: A1=2, A2=6, B2=8, G2=12.</summary>
        public static int NumeroRaizes(string tipo)
        {
            switch ((tipo ?? "").ToUpperInvariant())
            {
                case "A1": return 2;
                case "A2": return 6;
                case "B2": return 8;
                case "G2": return 12;
                default: return 0;
            }
        }

        /// <summary>Dimensão da álgebra: posto + nº de raízes.</summary>
        public static int DimensaoAlgebra(string tipo) =>
            Posto(tipo) + NumeroRaizes(tipo);

        public static string AlgebraDoTipo(string tipo)
        {
            switch ((tipo ?? "").ToUpperInvariant())
            {
                case "A1": return "sl(2)";
                case "A2": return "sl(3)";
                case "B2": return "so(5)";
                case "G2": return "g2";
                default: return null;
            }
        }

        /// <summary>
        /// Raízes de A2 no plano: 6 vetores de comprimento sqrt(2) a cada
        /// 60 graus, começando em (sqrt2, 0). As simples são alfa1 e alfa2
        /// a 120 graus uma da outra.
        /// </summary>
        public static List<(double x, double y)> RaizesA2()
        {
            var lista = new List<(double, double)>();
            for (int k = 0; k < 6; k++)
            {
                double ang = k * Math.PI / 3.0;
                lista.Add((Math.Sqrt(2) * Math.Cos(ang),
                           Math.Sqrt(2) * Math.Sin(ang)));
            }
            return lista;
        }

        /// <summary>Ângulo (graus) entre as raízes simples, via Cartan.</summary>
        public static double AnguloSimplesGraus(string tipo)
        {
            var a = Cartan(tipo);
            if (a == null || a.N < 2) return 0;
            // A12*A21 = 4 cos²(theta); o sinal de A12 dá o quadrante.
            double produto = (a[0, 1] * a[1, 0]).ParaDouble();
            double cos = -Math.Sqrt(produto) / 2.0;
            return Math.Acos(cos) * 180.0 / Math.PI;
        }

        /// <summary>
        /// Razão de comprimentos ao quadrado |alfa_longa|²/|alfa_curta|²:
        /// A2=1, B2=2, G2=3 (o nº de linhas do diagrama de Dynkin).
        /// </summary>
        public static int LinhasDynkin(string tipo)
        {
            var a = Cartan(tipo);
            if (a == null || a.N < 2) return 0;
            return (int)(a[0, 1] * a[1, 0]).Num;
        }
    }
}
