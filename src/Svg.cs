// Svg.cs — grafico.svg gerado à mão, determinístico byte a byte.
//
// À esquerda, as 6 raízes de A2 (sl3) como vetores no plano, a cada 60°.
// À direita, os diagramas de Dynkin de posto 2: A2 (linha simples),
// B2 (linha dupla com seta) e G2 (linha tripla com seta).
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Ara351
{
    public static class Svg
    {
        private static string F(double v) =>
            v.ToString("0.00", CultureInfo.InvariantCulture);

        private static string Texto(double x, double y, string conteudo,
            string cor, int tamanho, bool negrito = false)
        {
            return "  <text x=\"" + F(x) + "\" y=\"" + F(y) + "\" fill=\"" + cor +
                "\" font-family=\"monospace\" font-size=\"" + tamanho + "\"" +
                (negrito ? " font-weight=\"bold\"" : "") +
                " text-anchor=\"middle\">" + conteudo + "</text>";
        }

        private static string Circulo(double x, double y, double r, string cor) =>
            "  <circle cx=\"" + F(x) + "\" cy=\"" + F(y) + "\" r=\"" + F(r) +
            "\" fill=\"" + cor + "\"/>";

        private static string Linha(double x1, double y1, double x2, double y2,
            string cor, double largura = 2)
        {
            return "  <line x1=\"" + F(x1) + "\" y1=\"" + F(y1) + "\" x2=\"" + F(x2) +
                "\" y2=\"" + F(y2) + "\" stroke=\"" + cor +
                "\" stroke-width=\"" + F(largura) + "\"/>";
        }

        /// <summary>Diagrama de Dynkin de posto 2 centrado em (cx, cy).</summary>
        private static List<string> Dynkin(double cx, double cy, string tipo,
            string rotulo)
        {
            var linhas = new List<string>();
            double x1 = cx - 55, x2 = cx + 55;
            int n = Raizes.LinhasDynkin(tipo);
            if (n == 1)
            {
                linhas.Add(Linha(x1, cy, x2, cy, "#8b949e"));
            }
            else
            {
                double desloc = n == 2 ? 5 : 7;
                for (int i = 0; i < n; i++)
                {
                    double dy = -desloc + 2 * desloc * i / (n - 1);
                    linhas.Add(Linha(x1, cy + dy, x2, cy + dy, "#8b949e"));
                }
                // seta apontando para a raiz curta (nó da direita)
                linhas.Add("  <polygon points=\"" + F(x2 - 16) + "," + F(cy - 9) +
                    " " + F(x2 - 16) + "," + F(cy + 9) + " " + F(x2 - 2) + "," +
                    F(cy) + "\" fill=\"#8b949e\"/>");
            }
            linhas.Add(Circulo(x1, cy, 13, "#161b22"));
            linhas.Add("  <circle cx=\"" + F(x1) + "\" cy=\"" + F(cy) +
                "\" r=\"13\" fill=\"none\" stroke=\"#58a6ff\" stroke-width=\"2\"/>");
            linhas.Add(Circulo(x2, cy, 13, "#161b22"));
            linhas.Add("  <circle cx=\"" + F(x2) + "\" cy=\"" + F(cy) +
                "\" r=\"13\" fill=\"none\" stroke=\"#3fb950\" stroke-width=\"2\"/>");
            linhas.Add(Texto(cx, cy + 38, rotulo, "#8b949e", 14));
            return linhas;
        }

        public static string GerarGraficoSvg()
        {
            var linhas = new List<string>
            {
                "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"760\" height=\"420\" viewBox=\"0 0 760 420\">",
                "  <rect width=\"760\" height=\"420\" fill=\"#0d1117\"/>",
                Texto(380, 38, "A simetria infinitesimal", "#e6edf3", 22, true),
                Texto(380, 62, "raízes de A2 (sl3) e diagramas de Dynkin de posto 2",
                    "#8b949e", 14),
                Texto(195, 92, "raízes de A2", "#e6edf3", 16),
                Texto(565, 92, "Dynkin: A2 · B2 · G2", "#e6edf3", 16),
            };

            // Painel esquerdo: raízes de A2, centro (195, 240), raio 105.
            double cx = 195, cy = 240, escala = 105 / Math.Sqrt(2);
            linhas.Add(Linha(cx - 125, cy, cx + 125, cy, "#30363d", 1));
            linhas.Add(Linha(cx, cy - 125, cx, cy + 125, "#30363d", 1));
            linhas.Add("  <circle cx=\"" + F(cx) + "\" cy=\"" + F(cy) +
                "\" r=\"105\" fill=\"none\" stroke=\"#30363d\" stroke-width=\"1\"/>");
            var raizes = Raizes.RaizesA2();
            string[] cores = { "#3fb950", "#58a6ff", "#d29922",
                               "#3fb950", "#58a6ff", "#d29922" };
            for (int i = 0; i < raizes.Count; i++)
            {
                double px = cx + raizes[i].x * escala;
                double py = cy - raizes[i].y * escala;
                linhas.Add(Linha(cx, cy, px, py, cores[i]));
                linhas.Add(Circulo(px, py, 6, cores[i]));
            }
            linhas.Add(Circulo(cx, cy, 4, "#e6edf3"));
            linhas.Add(Texto(cx, cy + 152, "6 raízes · ângulo de 60° · |α|² = 2",
                "#8b949e", 13));

            // Painel direito: diagramas de Dynkin.
            linhas.AddRange(Dynkin(565, 140, "A2", "A2 — sl(3), dim 8"));
            linhas.AddRange(Dynkin(565, 225, "B2", "B2 — so(5), dim 10"));
            linhas.AddRange(Dynkin(565, 310, "G2", "G2 — dim 14"));

            linhas.Add(Texto(380, 408, "ARA 351 — Álgebras de Lie em C#",
                "#8b949e", 13));
            linhas.Add("</svg>");
            return string.Join("\n", linhas) + "\n";
        }
    }
}
