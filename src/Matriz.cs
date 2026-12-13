// Matriz.cs — matrizes quadradas exatas sobre Q e sobre Q(i).
using System;
using System.Text;

namespace Ara351
{
    /// <summary>Matriz quadrada de racionais exatos.</summary>
    public sealed class Matriz
    {
        public int N { get; }
        private readonly Racional[,] a;

        public Matriz(int n)
        {
            N = n;
            a = new Racional[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    a[i, j] = Racional.Zero;
        }

        public Racional this[int i, int j]
        {
            get => a[i, j];
            set => a[i, j] = value;
        }

        public static Matriz DeInts(long[,] valores)
        {
            int n = valores.GetLength(0);
            var m = new Matriz(n);
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    m[i, j] = Racional.DeInt(valores[i, j]);
            return m;
        }

        public static Matriz Identidade(int n)
        {
            var m = new Matriz(n);
            for (int i = 0; i < n; i++) m[i, i] = Racional.Um;
            return m;
        }

        /// <summary>Matriz elementar E_ij (1 na posição i,j; índices 0-based).</summary>
        public static Matriz Elementar(int n, int i, int j)
        {
            var m = new Matriz(n);
            m[i, j] = Racional.Um;
            return m;
        }

        public static Matriz operator +(Matriz x, Matriz y)
        {
            var r = new Matriz(x.N);
            for (int i = 0; i < x.N; i++)
                for (int j = 0; j < x.N; j++)
                    r[i, j] = x[i, j] + y[i, j];
            return r;
        }

        public static Matriz operator -(Matriz x, Matriz y)
        {
            var r = new Matriz(x.N);
            for (int i = 0; i < x.N; i++)
                for (int j = 0; j < x.N; j++)
                    r[i, j] = x[i, j] - y[i, j];
            return r;
        }

        public static Matriz operator *(Racional escalar, Matriz x)
        {
            var r = new Matriz(x.N);
            for (int i = 0; i < x.N; i++)
                for (int j = 0; j < x.N; j++)
                    r[i, j] = escalar * x[i, j];
            return r;
        }

        public static Matriz operator *(Matriz x, Matriz y)
        {
            var r = new Matriz(x.N);
            for (int i = 0; i < x.N; i++)
                for (int k = 0; k < x.N; k++)
                    if (!x[i, k].EhZero)
                        for (int j = 0; j < x.N; j++)
                            r[i, j] += x[i, k] * y[k, j];
            return r;
        }

        public static bool operator ==(Matriz x, Matriz y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x is null || y is null) return false;
            if (x.N != y.N) return false;
            for (int i = 0; i < x.N; i++)
                for (int j = 0; j < x.N; j++)
                    if (x[i, j] != y[i, j]) return false;
            return true;
        }

        public static bool operator !=(Matriz x, Matriz y) => !(x == y);
        public override bool Equals(object obj) => obj is Matriz m && this == m;
        public override int GetHashCode() => N;

        /// <summary>Colchete de Lie [X,Y] = XY - YX.</summary>
        public static Matriz Colchete(Matriz x, Matriz y) => x * y - y * x;

        public Racional Traco()
        {
            var s = Racional.Zero;
            for (int i = 0; i < N; i++) s += a[i, i];
            return s;
        }

        public Matriz Transposta()
        {
            var r = new Matriz(N);
            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                    r[i, j] = a[j, i];
            return r;
        }

        public bool EhZero()
        {
            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                    if (!a[i, j].EhZero) return false;
            return true;
        }

        /// <summary>Determinante exato por eliminação gaussiana racional.</summary>
        public Racional Determinante()
        {
            var m = new Matriz(N);
            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                    m[i, j] = a[i, j];
            var det = Racional.Um;
            for (int col = 0; col < N; col++)
            {
                int pivo = -1;
                for (int i = col; i < N; i++)
                    if (!m[i, col].EhZero) { pivo = i; break; }
                if (pivo < 0) return Racional.Zero;
                if (pivo != col)
                {
                    for (int j = 0; j < N; j++)
                    {
                        var t = m[col, j]; m[col, j] = m[pivo, j]; m[pivo, j] = t;
                    }
                    det = -det;
                }
                det *= m[col, col];
                for (int i = col + 1; i < N; i++)
                {
                    if (m[i, col].EhZero) continue;
                    var fator = m[i, col] / m[col, col];
                    for (int j = col; j < N; j++)
                        m[i, j] -= fator * m[col, j];
                }
            }
            return det;
        }

        public double[,] ParaDouble()
        {
            var r = new double[N, N];
            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                    r[i, j] = a[i, j].ParaDouble();
            return r;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < N; i++)
            {
                sb.Append("[");
                for (int j = 0; j < N; j++)
                {
                    if (j > 0) sb.Append(" ");
                    sb.Append(a[i, j]);
                }
                sb.Append("]");
                if (i + 1 < N) sb.Append(" ");
            }
            return sb.ToString();
        }
    }

    /// <summary>Complexo gaussiano exato: parte real e imaginária racionais.</summary>
    public readonly struct Gaussiano : IEquatable<Gaussiano>
    {
        public Racional Re { get; }
        public Racional Im { get; }

        public Gaussiano(Racional re, Racional im) { Re = re; Im = im; }
        public static Gaussiano DeInt(long n) => new Gaussiano(Racional.DeInt(n), Racional.Zero);
        public static readonly Gaussiano Zero = new Gaussiano(Racional.Zero, Racional.Zero);
        public static readonly Gaussiano Um = new Gaussiano(Racional.Um, Racional.Zero);
        public static readonly Gaussiano I = new Gaussiano(Racional.Zero, Racional.Um);

        public static Gaussiano operator +(Gaussiano x, Gaussiano y) =>
            new Gaussiano(x.Re + y.Re, x.Im + y.Im);
        public static Gaussiano operator -(Gaussiano x, Gaussiano y) =>
            new Gaussiano(x.Re - y.Re, x.Im - y.Im);
        public static Gaussiano operator -(Gaussiano x) => new Gaussiano(-x.Re, -x.Im);
        public static Gaussiano operator *(Gaussiano x, Gaussiano y) =>
            new Gaussiano(x.Re * y.Re - x.Im * y.Im, x.Re * y.Im + x.Im * y.Re);
        public static Gaussiano operator *(Racional r, Gaussiano x) =>
            new Gaussiano(r * x.Re, r * x.Im);
        public static bool operator ==(Gaussiano x, Gaussiano y) =>
            x.Re == y.Re && x.Im == y.Im;
        public static bool operator !=(Gaussiano x, Gaussiano y) => !(x == y);
        public bool Equals(Gaussiano outro) => this == outro;
        public override bool Equals(object obj) => obj is Gaussiano g && Equals(g);
        public override int GetHashCode() => (Re, Im).GetHashCode();

        public override string ToString()
        {
            if (Im.EhZero) return Re.ToString();
            if (Re.EhZero) return Im + "i";
            return Re + (Im.Num < 0 ? "" : "+") + Im + "i";
        }
    }

    /// <summary>Matriz quadrada sobre Q(i) — para su(2) e Pauli.</summary>
    public sealed class MatrizGaussiana
    {
        public int N { get; }
        private readonly Gaussiano[,] a;

        public MatrizGaussiana(int n)
        {
            N = n;
            a = new Gaussiano[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    a[i, j] = Gaussiano.Zero;
        }

        public Gaussiano this[int i, int j]
        {
            get => a[i, j];
            set => a[i, j] = value;
        }

        public static MatrizGaussiana Identidade(int n)
        {
            var m = new MatrizGaussiana(n);
            for (int i = 0; i < n; i++) m[i, i] = Gaussiano.Um;
            return m;
        }

        public static MatrizGaussiana operator +(MatrizGaussiana x, MatrizGaussiana y)
        {
            var r = new MatrizGaussiana(x.N);
            for (int i = 0; i < x.N; i++)
                for (int j = 0; j < x.N; j++)
                    r[i, j] = x[i, j] + y[i, j];
            return r;
        }

        public static MatrizGaussiana operator -(MatrizGaussiana x, MatrizGaussiana y)
        {
            var r = new MatrizGaussiana(x.N);
            for (int i = 0; i < x.N; i++)
                for (int j = 0; j < x.N; j++)
                    r[i, j] = x[i, j] - y[i, j];
            return r;
        }

        public static MatrizGaussiana operator *(Gaussiano escalar, MatrizGaussiana x)
        {
            var r = new MatrizGaussiana(x.N);
            for (int i = 0; i < x.N; i++)
                for (int j = 0; j < x.N; j++)
                    r[i, j] = escalar * x[i, j];
            return r;
        }

        public static MatrizGaussiana operator *(MatrizGaussiana x, MatrizGaussiana y)
        {
            var r = new MatrizGaussiana(x.N);
            for (int i = 0; i < x.N; i++)
                for (int j = 0; j < x.N; j++)
                {
                    var s = Gaussiano.Zero;
                    for (int k = 0; k < x.N; k++) s += x[i, k] * y[k, j];
                    r[i, j] = s;
                }
            return r;
        }

        public static bool operator ==(MatrizGaussiana x, MatrizGaussiana y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x is null || y is null) return false;
            if (x.N != y.N) return false;
            for (int i = 0; i < x.N; i++)
                for (int j = 0; j < x.N; j++)
                    if (x[i, j] != y[i, j]) return false;
            return true;
        }

        public static bool operator !=(MatrizGaussiana x, MatrizGaussiana y) => !(x == y);
        public override bool Equals(object obj) => obj is MatrizGaussiana m && this == m;
        public override int GetHashCode() => N;

        public static MatrizGaussiana Colchete(MatrizGaussiana x, MatrizGaussiana y) =>
            x * y - y * x;

        /// <summary>Anticolchete {X,Y} = XY + YX.</summary>
        public static MatrizGaussiana Anticolchete(MatrizGaussiana x, MatrizGaussiana y) =>
            x * y + y * x;

        public Gaussiano Traco()
        {
            var s = Gaussiano.Zero;
            for (int i = 0; i < N; i++) s += a[i, i];
            return s;
        }
    }
}
