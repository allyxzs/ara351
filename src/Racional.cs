// Racional.cs — números racionais exatos (sem ponto flutuante).
using System;

namespace Ara351
{
    /// <summary>Racional exato, sempre reduzido e com denominador positivo.</summary>
    public readonly struct Racional : IEquatable<Racional>
    {
        public long Num { get; }
        public long Den { get; }

        public Racional(long num, long den)
        {
            if (den == 0) throw new ArgumentException("denominador zero");
            if (den < 0) { num = -num; den = -den; }
            long g = Mdc(Math.Abs(num), den);
            Num = num / g;
            Den = den / g;
        }

        private static long Mdc(long a, long b)
        {
            while (b != 0) { long t = a % b; a = b; b = t; }
            return a == 0 ? 1 : a;
        }

        public static Racional DeInt(long n) => new Racional(n, 1);
        public static readonly Racional Zero = new Racional(0, 1);
        public static readonly Racional Um = new Racional(1, 1);
        public bool EhZero => Num == 0;
        public double ParaDouble() => (double)Num / Den;

        public static Racional operator +(Racional a, Racional b) =>
            new Racional(a.Num * b.Den + b.Num * a.Den, a.Den * b.Den);
        public static Racional operator -(Racional a, Racional b) =>
            new Racional(a.Num * b.Den - b.Num * a.Den, a.Den * b.Den);
        public static Racional operator -(Racional a) => new Racional(-a.Num, a.Den);
        public static Racional operator *(Racional a, Racional b) =>
            new Racional(a.Num * b.Num, a.Den * b.Den);
        public static Racional operator /(Racional a, Racional b) =>
            new Racional(a.Num * b.Den, a.Den * b.Num);
        public static bool operator ==(Racional a, Racional b) =>
            a.Num == b.Num && a.Den == b.Den;
        public static bool operator !=(Racional a, Racional b) => !(a == b);

        public bool Equals(Racional outro) => this == outro;
        public override bool Equals(object obj) => obj is Racional r && Equals(r);
        public override int GetHashCode() => (Num, Den).GetHashCode();
        public override string ToString() => Den == 1 ? Num.ToString() : Num + "/" + Den;
    }
}
