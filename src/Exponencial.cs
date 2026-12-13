// Exponencial.cs — exponencial de matriz e BCH (double, tol. documentada).
using System;

namespace Ara351
{
    /// <summary>
    /// Exponencial de matrizes reais 3x3 por série de Taylor com
    /// escalonamento e quadratura (scaling and squaring). Tolerância
    /// prática ~1e-12 para as normas usadas aqui; os casos exatos
    /// (nilpotente, Rodrigues) têm fórmulas fechadas conferidas à parte.
    /// </summary>
    public static class Exponencial
    {
        public static double[,] Identidade(int n)
        {
            var m = new double[n, n];
            for (int i = 0; i < n; i++) m[i, i] = 1.0;
            return m;
        }

        public static double[,] Somar(double[,] x, double[,] y)
        {
            int n = x.GetLength(0);
            var r = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    r[i, j] = x[i, j] + y[i, j];
            return r;
        }

        public static double[,] Escala(double t, double[,] x)
        {
            int n = x.GetLength(0);
            var r = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    r[i, j] = t * x[i, j];
            return r;
        }

        public static double[,] Multiplicar(double[,] x, double[,] y)
        {
            int n = x.GetLength(0);
            var r = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int k = 0; k < n; k++)
                    for (int j = 0; j < n; j++)
                        r[i, j] += x[i, k] * y[k, j];
            return r;
        }

        public static double[,] Colchete(double[,] x, double[,] y) =>
            Somar(Multiplicar(x, y), Escala(-1.0, Multiplicar(y, x)));

        public static double NormaMax(double[,] x)
        {
            double m = 0;
            foreach (double v in x) m = Math.Max(m, Math.Abs(v));
            return m;
        }

        /// <summary>exp(X) por série com scaling and squaring.</summary>
        public static double[,] Exp(double[,] x)
        {
            int n = x.GetLength(0);
            double norma = NormaMax(x) * n;
            int s = 0;
            while (norma > 0.5) { norma /= 2; s++; }
            var a = Escala(1.0 / (1 << s), x);
            var soma = Identidade(n);
            var termo = Identidade(n);
            for (int k = 1; k <= 40; k++)
            {
                termo = Escala(1.0 / k, Multiplicar(termo, a));
                soma = Somar(soma, termo);
                if (NormaMax(termo) < 1e-18) break;
            }
            for (int i = 0; i < s; i++) soma = Multiplicar(soma, soma);
            return soma;
        }

        /// <summary>log(I + Y) por série, para ||Y|| pequena (uso no BCH).</summary>
        public static double[,] LogPertoIdentidade(double[,] m)
        {
            int n = m.GetLength(0);
            var y = Somar(m, Escala(-1.0, Identidade(n)));
            var soma = new double[n, n];
            var termo = Identidade(n);
            for (int k = 1; k <= 60; k++)
            {
                termo = Multiplicar(termo, y);
                double sinal = k % 2 == 1 ? 1.0 : -1.0;
                soma = Somar(soma, Escala(sinal / k, termo));
                if (NormaMax(termo) < 1e-18) break;
            }
            return soma;
        }

        /// <summary>
        /// Rodrigues: exp(theta * L_eixo) é a rotação de ângulo theta
        /// em torno do eixo (0=x, 1=y, 2=z), pela fórmula fechada
        /// I + sen(theta) L + (1-cos(theta)) L².
        /// </summary>
        public static double[,] Rodrigues(int eixo, double theta)
        {
            var l = Catalogo.So3L(eixo).ParaDouble();
            var l2 = Multiplicar(l, l);
            return Somar(Identidade(3),
                Somar(Escala(Math.Sin(theta), l),
                      Escala(1.0 - Math.Cos(theta), l2)));
        }

        /// <summary>
        /// Erro do BCH truncado em 2ª ordem:
        /// ||log(exp X exp Y) - (X + Y + [X,Y]/2)||_max.
        /// </summary>
        public static double ErroBchSegundaOrdem(double[,] x, double[,] y)
        {
            var exato = LogPertoIdentidade(Multiplicar(Exp(x), Exp(y)));
            var aprox = Somar(Somar(x, y), Escala(0.5, Colchete(x, y)));
            return NormaMax(Somar(exato, Escala(-1.0, aprox)));
        }

        /// <summary>
        /// exp exato de aX + bP + cZ na álgebra de Heisenberg (nilpotente):
        /// [[1, a, c + ab/2], [0, 1, b], [0, 0, 1]].
        /// </summary>
        public static Matriz ExpHeisenberg(Racional a, Racional b, Racional c)
        {
            var m = Matriz.Identidade(3);
            m[0, 1] = a;
            m[1, 2] = b;
            m[0, 2] = c + a * b / Racional.DeInt(2);
            return m;
        }
    }
}
