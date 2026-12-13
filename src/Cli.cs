// Cli.cs — interface de linha de comando do ARA 351.
using System;
using System.Globalization;

namespace Ara351
{
    public static class Cli
    {
        private static int Ajuda()
        {
            Console.Error.WriteLine("ARA 351 — Álgebras de Lie em C#");
            Console.Error.WriteLine("Uso: ./bin/ara351 <comando> [argumentos]");
            Console.Error.WriteLine("Comandos:");
            Console.Error.WriteLine("  --version              mostra a versão");
            Console.Error.WriteLine("  demo                   demonstração determinística");
            Console.Error.WriteLine("  algebra <nome>         sl2 | so3 | heisenberg | r2");
            Console.Error.WriteLine("  su2                    Pauli e geradores de su(2)");
            Console.Error.WriteLine("  raizes <tipo>          A1 | A2 | B2 | G2 (Cartan e Dynkin)");
            Console.Error.WriteLine("  exp [angulo]           exp(angulo·L3): rotação em z");
            Console.Error.WriteLine("  serve [--port 3510]    interface web em 127.0.0.1");
            return 1;
        }

        private static int ComandoAlgebra(string[] resto)
        {
            if (resto.Length != 1) return Ajuda();
            var algebra = Catalogo.Buscar(resto[0]);
            if (algebra == null)
            {
                Console.Error.WriteLine(
                    "Erro: álgebras disponíveis: sl2, so3, heisenberg, r2.");
                return 1;
            }
            Console.WriteLine("Álgebra de Lie " + algebra.Nome +
                " — dimensão " + algebra.Dim + ", " + algebra.Classificacao());
            Console.WriteLine("  base: " + string.Join(", ", algebra.Base));
            for (int i = 0; i < algebra.Dim; i++)
                for (int j = i + 1; j < algebra.Dim; j++)
                    Console.WriteLine("  [" + algebra.Base[i] + "," + algebra.Base[j] +
                        "] = " + algebra.TextoColchete(i, j));
            Console.WriteLine("  Jacobi: " + (algebra.Jacobi() ? "ok" : "FALHOU") +
                " · antissimetria: " + (algebra.Antissimetrica() ? "ok" : "FALHOU"));
            Console.WriteLine("  Killing: " + algebra.Killing() +
                " (det " + algebra.Killing().Determinante() + ")");
            Console.WriteLine("  dim centro = " + algebra.DimCentro() +
                " · dim derivada = " + algebra.DimDerivada() +
                " · ad homomorfismo: " +
                (algebra.AdjuntaHomomorfismo() ? "ok" : "FALHOU"));
            if (algebra.Nome == "sl(2)")
                Console.WriteLine("  Casimir (EF+FE)/2 + H²/4 = " +
                    Catalogo.CasimirSl2()[0, 0] + "·I");
            return 0;
        }

        private static int ComandoSu2()
        {
            Console.WriteLine("su(2) e as matrizes de Pauli");
            Console.WriteLine("  [σ1,σ2] = 2iσ3 · [σ2,σ3] = 2iσ1 · [σ3,σ1] = 2iσ2");
            Console.WriteLine("  {σi,σj} = 2δij·I · tr(σi) = 0 · σi² = I");
            Console.WriteLine("  geradores Ti = -iσi/2: [Ti,Tj] = εijk·Tk (como so(3))");
            Console.WriteLine("  su(2) ≅ so(3) como álgebras; SU(2) é o recobrimento duplo de SO(3)");
            return 0;
        }

        private static int ComandoRaizes(string[] resto)
        {
            if (resto.Length != 1) return Ajuda();
            var cartan = Raizes.Cartan(resto[0]);
            if (cartan == null)
            {
                Console.Error.WriteLine("Erro: tipos disponíveis: A1, A2, B2, G2.");
                return 1;
            }
            string tipo = resto[0].ToUpperInvariant();
            Console.WriteLine("Sistema de raízes " + tipo + " — álgebra " +
                Raizes.AlgebraDoTipo(tipo));
            Console.WriteLine("  posto = " + Raizes.Posto(tipo) +
                " · raízes = " + Raizes.NumeroRaizes(tipo) +
                " · dimensão = " + Raizes.DimensaoAlgebra(tipo));
            Console.WriteLine("  matriz de Cartan: " + cartan +
                " (det " + cartan.Determinante() + ")");
            if (Raizes.Posto(tipo) == 2)
                Console.WriteLine("  ângulo entre raízes simples: " +
                    Raizes.AnguloSimplesGraus(tipo).ToString(
                        "0.000000", CultureInfo.InvariantCulture) +
                    "° · linhas de Dynkin: " + Raizes.LinhasDynkin(tipo));
            return 0;
        }

        private static int ComandoExp(string[] resto)
        {
            double angulo = Math.PI;
            if (resto.Length == 1)
            {
                if (!double.TryParse(resto[0], NumberStyles.Float,
                        CultureInfo.InvariantCulture, out angulo))
                    return Ajuda();
            }
            else if (resto.Length > 1) return Ajuda();
            var rot = Exponencial.Rodrigues(2, angulo);
            Console.WriteLine("exp(" + angulo.ToString("0.000000",
                CultureInfo.InvariantCulture) + "·L3) — rotação em torno de z:");
            for (int i = 0; i < 3; i++)
                Console.WriteLine("  [" + rot[i, 0].ToString("0.000000",
                        CultureInfo.InvariantCulture) + " " +
                    rot[i, 1].ToString("0.000000", CultureInfo.InvariantCulture) +
                    " " + rot[i, 2].ToString("0.000000",
                        CultureInfo.InvariantCulture) + "]");
            return 0;
        }

        private static int ComandoServe(string[] resto)
        {
            if (resto.Length == 0) { Web.Servir(3510); return 0; }
            if (resto.Length == 2 && resto[0] == "--port" &&
                int.TryParse(resto[1], out int porta) &&
                porta >= 1 && porta <= 65535)
            {
                Web.Servir(porta);
                return 0;
            }
            return Ajuda();
        }

        public static int Executar(string[] args)
        {
            if (args.Length == 0) return Ajuda();
            var resto = new string[args.Length - 1];
            Array.Copy(args, 1, resto, 0, resto.Length);
            switch (args[0])
            {
                case "--version":
                    Console.WriteLine("ARA 351 1.0.0");
                    return 0;
                case "demo":
                    Console.Write(Demo.Texto());
                    return 0;
                case "algebra": return ComandoAlgebra(resto);
                case "su2": return ComandoSu2();
                case "raizes": return ComandoRaizes(resto);
                case "exp": return ComandoExp(resto);
                case "serve": return ComandoServe(resto);
                default: return Ajuda();
            }
        }
    }
}
