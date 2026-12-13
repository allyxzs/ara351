// Testes.cs — harness próprio do ARA 351 (sem framework externo).
// Rode com `make test`. Sai com 0 se tudo passar, 1 se algo falhar.
// Aritmética exata onde possível; double só na exponencial (tol. 1e-9).
using System;
using System.IO;
using Ara351;

namespace Ara351Testes
{
    public static class Testes
    {
        private static int total;
        private static int falhas;

        private static void Verifica(string descricao, bool condicao)
        {
            total++;
            if (!condicao)
            {
                falhas++;
                Console.WriteLine("FALHOU: " + descricao);
            }
        }

        private static void Aproximado(string descricao, double obtido,
            double esperado, double tol = 1e-9) =>
            Verifica(descricao, Math.Abs(obtido - esperado) <= tol);

        public static int Main()
        {
            // racionais e matrizes
            Verifica("1/2 + 1/3 = 5/6",
                new Racional(1, 2) + new Racional(1, 3) == new Racional(5, 6));
            Verifica("fração reduz e normaliza sinal",
                new Racional(6, -8) == new Racional(-3, 4));
            var a = Matriz.DeInts(new long[,] { { 1, 2 }, { 3, 4 } });
            var b = Matriz.DeInts(new long[,] { { 0, 1 }, { 1, 0 } });
            Verifica("det [[1,2],[3,4]] = -2",
                a.Determinante() == Racional.DeInt(-2));
            Verifica("traço [[1,2],[3,4]] = 5", a.Traco() == Racional.DeInt(5));
            Verifica("colchete antissimétrico: [A,B] = -[B,A]",
                Matriz.Colchete(a, b) == Racional.DeInt(-1) * Matriz.Colchete(b, a));
            Verifica("[A,A] = 0", Matriz.Colchete(a, a).EhZero());
            Verifica("tr([A,B]) = 0", Matriz.Colchete(a, b).Traco().EhZero);

            // sl(2)
            var sl2 = Catalogo.Sl2();
            var e = Catalogo.Sl2E(); var f = Catalogo.Sl2F(); var h = Catalogo.Sl2H();
            Verifica("[h,e] = 2e matricial",
                Matriz.Colchete(h, e) == Racional.DeInt(2) * e);
            Verifica("[h,f] = -2f matricial",
                Matriz.Colchete(h, f) == Racional.DeInt(-2) * f);
            Verifica("[e,f] = h matricial", Matriz.Colchete(e, f) == h);
            Verifica("constantes: [h,e] = 2e", sl2.TextoColchete(2, 0) == "2e");
            Verifica("constantes: [h,f] = -2f", sl2.TextoColchete(2, 1) == "-2f");
            Verifica("constantes: [e,f] = h", sl2.TextoColchete(0, 1) == "h");
            Verifica("sl2 Jacobi", sl2.Jacobi());
            Verifica("sl2 antissimetria", sl2.Antissimetrica());
            Verifica("sl2 Killing B(e,f) = 4",
                sl2.Killing()[0, 1] == Racional.DeInt(4));
            Verifica("sl2 Killing B(h,h) = 8",
                sl2.Killing()[2, 2] == Racional.DeInt(8));
            Verifica("sl2 Killing B(e,e) = 0", sl2.Killing()[0, 0].EhZero);
            Verifica("sl2 Killing det = -128",
                sl2.Killing().Determinante() == Racional.DeInt(-128));
            Verifica("sl2 semissimples (Cartan)", sl2.Semissimples());
            Verifica("sl2 centro trivial", sl2.DimCentro() == 0);
            Verifica("sl2 derivada = tudo", sl2.DimDerivada() == 3);
            Verifica("sl2 não nilpotente", !sl2.Nilpotente());
            Verifica("sl2 classificação", sl2.Classificacao() == "semissimples");
            Verifica("sl2 ad homomorfismo", sl2.AdjuntaHomomorfismo());
            Verifica("ad_h de sl2 = diag(2,-2,0)",
                sl2.Adjunta(2) == Matriz.DeInts(
                    new long[,] { { 2, 0, 0 }, { 0, -2, 0 }, { 0, 0, 0 } }));
            Verifica("ad_e de sl2 manda f em h",
                sl2.Adjunta(0)[2, 1] == Racional.Um);
            var casimir = Catalogo.CasimirSl2();
            Verifica("Casimir = 3/4 I",
                casimir == new Racional(3, 4) * Matriz.Identidade(2));
            Verifica("Casimir comuta com e", Matriz.Colchete(casimir, e).EhZero());
            Verifica("Casimir comuta com f", Matriz.Colchete(casimir, f).EhZero());
            Verifica("Casimir comuta com h", Matriz.Colchete(casimir, h).EhZero());

            // so(3)
            var so3 = Catalogo.So3();
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                {
                    var esperado = new Matriz(3);
                    for (int k = 0; k < 3; k++)
                        esperado += Racional.DeInt(Catalogo.Epsilon(i, j, k)) *
                            Catalogo.So3L(k);
                    Verifica("[L" + (i + 1) + ",L" + (j + 1) + "] = eps L matricial",
                        Matriz.Colchete(Catalogo.So3L(i), Catalogo.So3L(j)) == esperado);
                }
            Verifica("so3 Jacobi", so3.Jacobi());
            Verifica("so3 Killing = -2I",
                so3.Killing() == Racional.DeInt(-2) * Matriz.Identidade(3));
            Verifica("so3 Killing det = -8",
                so3.Killing().Determinante() == Racional.DeInt(-8));
            Verifica("so3 semissimples", so3.Semissimples());
            Verifica("so3 centro trivial", so3.DimCentro() == 0);
            Verifica("so3 derivada = tudo", so3.DimDerivada() == 3);
            Verifica("so3 ad homomorfismo", so3.AdjuntaHomomorfismo());
            Verifica("L3 antissimétrica",
                Catalogo.So3L(2).Transposta() ==
                    Racional.DeInt(-1) * Catalogo.So3L(2));
            Verifica("tr(Li) = 0", Catalogo.So3L(0).Traco().EhZero);

            // su(2) e Pauli
            for (int i = 0; i < 3; i++)
            {
                Verifica("sigma" + (i + 1) + "² = I",
                    Catalogo.Pauli(i) * Catalogo.Pauli(i) ==
                        MatrizGaussiana.Identidade(2));
                Verifica("tr(sigma" + (i + 1) + ") = 0",
                    Catalogo.Pauli(i).Traco() == Gaussiano.Zero);
                for (int j = 0; j < 3; j++)
                {
                    var colcheteEsperado = new MatrizGaussiana(2);
                    for (int k = 0; k < 3; k++)
                        colcheteEsperado +=
                            (Racional.DeInt(2 * Catalogo.Epsilon(i, j, k)) *
                                Gaussiano.I) * Catalogo.Pauli(k);
                    Verifica("[sigma" + (i + 1) + ",sigma" + (j + 1) +
                        "] = 2i eps sigma",
                        MatrizGaussiana.Colchete(Catalogo.Pauli(i),
                            Catalogo.Pauli(j)) == colcheteEsperado);
                    var antiEsperado = i == j
                        ? Racional.DeInt(2) * Gaussiano.Um *
                            MatrizGaussiana.Identidade(2)
                        : new MatrizGaussiana(2);
                    Verifica("{sigma" + (i + 1) + ",sigma" + (j + 1) +
                        "} = 2 delta I",
                        MatrizGaussiana.Anticolchete(Catalogo.Pauli(i),
                            Catalogo.Pauli(j)) == antiEsperado);
                    var su2Esperado = new MatrizGaussiana(2);
                    for (int k = 0; k < 3; k++)
                        su2Esperado += Gaussiano.DeInt(Catalogo.Epsilon(i, j, k)) *
                            Catalogo.Su2T(k);
                    Verifica("[T" + (i + 1) + ",T" + (j + 1) + "] = eps T (su2)",
                        MatrizGaussiana.Colchete(Catalogo.Su2T(i),
                            Catalogo.Su2T(j)) == su2Esperado);
                }
            }

            // Heisenberg
            var heis = Catalogo.Heisenberg();
            Verifica("[x,p] = z matricial",
                Matriz.Colchete(Catalogo.HeisenbergX(), Catalogo.HeisenbergP()) ==
                    Catalogo.HeisenbergZ());
            Verifica("z central: [x,z] = 0",
                Matriz.Colchete(Catalogo.HeisenbergX(),
                    Catalogo.HeisenbergZ()).EhZero());
            Verifica("z central: [p,z] = 0",
                Matriz.Colchete(Catalogo.HeisenbergP(),
                    Catalogo.HeisenbergZ()).EhZero());
            Verifica("heisenberg Jacobi", heis.Jacobi());
            Verifica("heisenberg Killing nula", heis.Killing().EhZero());
            Verifica("heisenberg não semissimples", !heis.Semissimples());
            Verifica("heisenberg dim centro = 1", heis.DimCentro() == 1);
            Verifica("heisenberg dim derivada = 1", heis.DimDerivada() == 1);
            Verifica("heisenberg nilpotente", heis.Nilpotente());
            Verifica("heisenberg solúvel", heis.Soluvel());
            Verifica("heisenberg classificação", heis.Classificacao() == "nilpotente");
            Verifica("ad_x nilpotente: ad_x² = 0",
                (heis.Adjunta(0) * heis.Adjunta(0)).EhZero());
            var expHeis = Exponencial.ExpHeisenberg(
                Racional.DeInt(2), Racional.DeInt(3), Racional.DeInt(5));
            Verifica("exp(2x+3p+5z) entrada (0,2) = 5 + 2·3/2 = 8",
                expHeis[0, 2] == Racional.DeInt(8));
            Verifica("exp heisenberg diagonal 1",
                expHeis[0, 0] == Racional.Um && expHeis[1, 1] == Racional.Um &&
                expHeis[2, 2] == Racional.Um);

            // abeliana
            var r2 = Catalogo.Abeliana2();
            Verifica("r2 derivada nula", r2.DimDerivada() == 0);
            Verifica("r2 centro = tudo", r2.DimCentro() == 2);
            Verifica("r2 classificação abeliana", r2.Classificacao() == "abeliana");

            // exponencial e Rodrigues
            var rotPi = Exponencial.Rodrigues(2, Math.PI);
            Aproximado("exp(pi L3)[0,0] = -1", rotPi[0, 0], -1.0);
            Aproximado("exp(pi L3)[1,1] = -1", rotPi[1, 1], -1.0);
            Aproximado("exp(pi L3)[2,2] = 1", rotPi[2, 2], 1.0);
            Aproximado("exp(pi L3) fora da diagonal ~ 0", rotPi[0, 1], 0.0);
            var rot90 = Exponencial.Rodrigues(2, Math.PI / 2);
            Aproximado("rotação 90° em z manda x em y: [1,0] = 1", rot90[1, 0], 1.0);
            Aproximado("rotação 90° em z: [0,1] = -1", rot90[0, 1], -1.0);
            var serie = Exponencial.Exp(Exponencial.Escala(Math.PI,
                Catalogo.So3L(2).ParaDouble()));
            Aproximado("Rodrigues = série exp(pi L3)",
                Exponencial.NormaMax(Exponencial.Somar(rotPi,
                    Exponencial.Escala(-1.0, serie))), 0.0);
            var rotX = Exponencial.Rodrigues(0, Math.PI);
            Aproximado("exp(pi L1)[1,1] = -1", rotX[1, 1], -1.0);
            Aproximado("exp(pi L1)[0,0] = 1", rotX[0, 0], 1.0);
            var identidade = Exponencial.Exp(new double[3, 3]);
            Aproximado("exp(0) = I", identidade[0, 0], 1.0);
            Aproximado("exp(0) fora da diagonal", identidade[0, 1], 0.0);

            // BCH
            var bx = Exponencial.Escala(0.1, Catalogo.So3L(0).ParaDouble());
            var by = Exponencial.Escala(0.1, Catalogo.So3L(1).ParaDouble());
            double erroBch = Exponencial.ErroBchSegundaOrdem(bx, by);
            Verifica("BCH 2ª ordem: erro pequeno (< 1e-3)", erroBch < 1e-3);
            Verifica("BCH 2ª ordem: erro não-nulo (há 3ª ordem)", erroBch > 1e-6);
            var bx2 = Exponencial.Escala(0.05, Catalogo.So3L(0).ParaDouble());
            var by2 = Exponencial.Escala(0.05, Catalogo.So3L(1).ParaDouble());
            Verifica("BCH erro cai ~8x ao halvar (ordem 3)",
                Exponencial.ErroBchSegundaOrdem(bx2, by2) < erroBch / 4);

            // raízes e Cartan
            Verifica("Cartan A1 det = 2",
                Raizes.Cartan("A1").Determinante() == Racional.DeInt(2));
            Verifica("Cartan A2 det = 3",
                Raizes.Cartan("A2").Determinante() == Racional.DeInt(3));
            Verifica("Cartan B2 det = 2",
                Raizes.Cartan("B2").Determinante() == Racional.DeInt(2));
            Verifica("Cartan G2 det = 1",
                Raizes.Cartan("G2").Determinante() == Racional.Um);
            Verifica("Cartan A2 = [[2,-1],[-1,2]]",
                Raizes.Cartan("A2") ==
                    Matriz.DeInts(new long[,] { { 2, -1 }, { -1, 2 } }));
            Verifica("A2 tem 6 raízes", Raizes.NumeroRaizes("A2") == 6);
            Verifica("B2 tem 8 raízes", Raizes.NumeroRaizes("B2") == 8);
            Verifica("G2 tem 12 raízes", Raizes.NumeroRaizes("G2") == 12);
            Verifica("dim sl3 = 8", Raizes.DimensaoAlgebra("A2") == 8);
            Verifica("dim so5 = 10", Raizes.DimensaoAlgebra("B2") == 10);
            Verifica("dim g2 = 14", Raizes.DimensaoAlgebra("G2") == 14);
            Verifica("dim sl2 via A1 = 3", Raizes.DimensaoAlgebra("A1") == 3);
            Aproximado("ângulo A2 = 120°", Raizes.AnguloSimplesGraus("A2"), 120.0);
            Aproximado("ângulo B2 = 135°", Raizes.AnguloSimplesGraus("B2"), 135.0);
            Aproximado("ângulo G2 = 150°", Raizes.AnguloSimplesGraus("G2"), 150.0);
            Verifica("linhas Dynkin A2 = 1", Raizes.LinhasDynkin("A2") == 1);
            Verifica("linhas Dynkin B2 = 2", Raizes.LinhasDynkin("B2") == 2);
            Verifica("linhas Dynkin G2 = 3", Raizes.LinhasDynkin("G2") == 3);
            var raizesA2 = Raizes.RaizesA2();
            Verifica("6 raízes de A2 no plano", raizesA2.Count == 6);
            foreach (var (rx, ry) in raizesA2)
                Aproximado("raiz A2 com |alfa|² = 2", rx * rx + ry * ry, 2.0);
            Aproximado("raízes opostas somam zero",
                raizesA2[0].x + raizesA2[3].x, 0.0);
            Verifica("tipo inválido: Cartan null", Raizes.Cartan("X9") == null);

            // json / svg / demo
            Verifica("JSON objeto",
                Json.Objeto(new System.Collections.Generic.List<(string, string)>
                    { ("n", Json.Numero(351)) }) == "{\"n\": 351}");
            Verifica("JSON escapa aspas", Json.Texto("a\"b") == "\"a\\\"b\"");
            string grafico = Svg.GerarGraficoSvg();
            Verifica("grafico começa com <svg", grafico.StartsWith("<svg"));
            Verifica("grafico termina com </svg> e quebra de linha",
                grafico.EndsWith("</svg>\n"));
            Verifica("grafico determinístico", grafico == Svg.GerarGraficoSvg());
            string commitado = File.Exists("assets/grafico.svg")
                ? File.ReadAllText("assets/grafico.svg") : "";
            Verifica("assets/grafico.svg é byte a byte o gerador",
                commitado == grafico);
            string demo = Demo.Texto();
            Verifica("demo menciona ARA 351", demo.Contains("ARA 351"));
            Verifica("demo menciona Casimir", demo.Contains("Casimir"));
            Verifica("demo determinístico", demo == Demo.Texto());

            Console.WriteLine((total - falhas) + "/" + total + " testes passaram");
            if (falhas > 0)
            {
                Console.WriteLine(falhas + " falha(s)!");
                return 1;
            }
            return 0;
        }
    }
}
