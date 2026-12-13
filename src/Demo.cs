// Demo.cs — demonstração determinística do ARA 351.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Ara351
{
    public static class Demo
    {
        private static string F6(double v) =>
            v.ToString("0.000000", CultureInfo.InvariantCulture);

        public static string Texto()
        {
            var sl2 = Catalogo.Sl2();
            var so3 = Catalogo.So3();
            var heis = Catalogo.Heisenberg();
            var casimir = Catalogo.CasimirSl2();
            var rot = Exponencial.Rodrigues(2, Math.PI);
            var expSerie = Exponencial.Exp(
                Exponencial.Escala(Math.PI, Catalogo.So3L(2).ParaDouble()));
            double erroRodrigues = Exponencial.NormaMax(
                Exponencial.Somar(rot, Exponencial.Escala(-1.0, expSerie)));
            var x = Exponencial.Escala(0.1, Catalogo.So3L(0).ParaDouble());
            var y = Exponencial.Escala(0.1, Catalogo.So3L(1).ParaDouble());
            double erroBch = Exponencial.ErroBchSegundaOrdem(x, y);
            var expHeis = Exponencial.ExpHeisenberg(
                Racional.DeInt(2), Racional.DeInt(3), Racional.DeInt(5));

            var linhas = new List<string>
            {
                "ARA 351 — Álgebras de Lie em C#",
                "\"A simetria infinitesimal.\"",
                "",
                "== sl(2): a menor semissimples ==",
                "  [h,e] = " + sl2.TextoColchete(2, 0) +
                    " · [h,f] = " + sl2.TextoColchete(2, 1) +
                    " · [e,f] = " + sl2.TextoColchete(0, 1),
                "  Jacobi: " + (sl2.Jacobi() ? "ok" : "FALHOU") +
                    " · Killing det = " + sl2.Killing().Determinante() +
                    " (não-degenerada: semissimples)",
                "  Casimir (EF+FE)/2 + H²/4 = " + casimir[0, 0] +
                    "·I (autovalor j(j+1), j = 1/2)",
                "",
                "== so(3) e su(2): rotações ==",
                "  [L1,L2] = " + so3.TextoColchete(0, 1) +
                    " · [L2,L3] = " + so3.TextoColchete(1, 2) +
                    " · [L3,L1] = " + so3.TextoColchete(2, 0),
                "  Killing de so(3) = -2·I (det " + so3.Killing().Determinante() +
                    ") · centro trivial, derivada = tudo",
                "  Pauli: [σ1,σ2] = 2iσ3 · {σi,σj} = 2δij·I · su(2) ≅ so(3)",
                "",
                "== Heisenberg: o centro da mecânica quântica ==",
                "  [x,p] = " + heis.TextoColchete(0, 1) +
                    " (central) · dim centro = " + heis.DimCentro() +
                    " · Killing nula: nilpotente",
                "  exp(2x+3p+5z) = " + expHeis,
                "",
                "== Exponencial e BCH ==",
                "  exp(π·L3) = diag(" + F6(rot[0, 0]) + ", " + F6(rot[1, 1]) +
                    ", " + F6(rot[2, 2]) + ") (rotação de 180° em z)",
                "  Rodrigues vs série: erro " + erroRodrigues.ToString(
                    "0.000000", CultureInfo.InvariantCulture),
                "  BCH 2ª ordem (X=0,1·L1, Y=0,1·L2): erro " +
                    erroBch.ToString("0.000000", CultureInfo.InvariantCulture) +
                    " = O(|X|³)",
                "",
                "== Raízes e Dynkin ==",
                "  A2 (sl3): 6 raízes, Cartan [[2,-1],[-1,2]], det " +
                    Raizes.Cartan("A2").Determinante() + ", ângulo simples " +
                    F6(Raizes.AnguloSimplesGraus("A2")) + "°",
                "  B2 (so5): 8 raízes, det " + Raizes.Cartan("B2").Determinante() +
                    ", ângulo " + F6(Raizes.AnguloSimplesGraus("B2")) +
                    "° · G2: 12 raízes, det " + Raizes.Cartan("G2").Determinante() +
                    ", ângulo " + F6(Raizes.AnguloSimplesGraus("G2")) + "°",
                "  dimensões: sl2 = " + Raizes.DimensaoAlgebra("A1") +
                    ", sl3 = " + Raizes.DimensaoAlgebra("A2") +
                    ", so5 = " + Raizes.DimensaoAlgebra("B2") +
                    ", g2 = " + Raizes.DimensaoAlgebra("G2"),
            };
            return string.Join("\n", linhas) + "\n";
        }
    }
}
