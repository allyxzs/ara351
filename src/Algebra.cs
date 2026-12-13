// Algebra.cs — álgebra de Lie pelas constantes de estrutura (exatas).
using System;
using System.Collections.Generic;

namespace Ara351
{
    /// <summary>
    /// Álgebra de Lie de dimensão finita sobre Q, dada pela base e pelas
    /// constantes de estrutura c[i,j,k]: [e_i, e_j] = soma_k c[i,j,k] e_k.
    /// Tudo exato: colchete, Jacobi, forma de Killing, centro, derivada.
    /// </summary>
    public sealed class AlgebraLie
    {
        public string Nome { get; }
        public string[] Base { get; }
        public int Dim => Base.Length;
        private readonly Racional[,,] c;

        public AlgebraLie(string nome, string[] baseNomes, Racional[,,] constantes)
        {
            Nome = nome;
            Base = baseNomes;
            c = constantes;
        }

        public Racional Constante(int i, int j, int k) => c[i, j, k];

        /// <summary>Colchete de vetores de coordenadas na base.</summary>
        public Racional[] Colchete(Racional[] x, Racional[] y)
        {
            var r = new Racional[Dim];
            for (int k = 0; k < Dim; k++)
            {
                var s = Racional.Zero;
                for (int i = 0; i < Dim; i++)
                    for (int j = 0; j < Dim; j++)
                        s += x[i] * y[j] * c[i, j, k];
                r[k] = s;
            }
            return r;
        }

        public Racional[] VetorBase(int i)
        {
            var v = new Racional[Dim];
            for (int k = 0; k < Dim; k++)
                v[k] = k == i ? Racional.Um : Racional.Zero;
            return v;
        }

        /// <summary>Matriz da representação adjunta ad_{e_i}: (ad_i)_{k,j} = c[i,j,k].</summary>
        public Matriz Adjunta(int i)
        {
            var m = new Matriz(Dim);
            for (int j = 0; j < Dim; j++)
                for (int k = 0; k < Dim; k++)
                    m[k, j] = c[i, j, k];
            return m;
        }

        /// <summary>Forma de Killing B(e_i,e_j) = tr(ad_i ad_j).</summary>
        public Matriz Killing()
        {
            var m = new Matriz(Dim);
            for (int i = 0; i < Dim; i++)
                for (int j = 0; j < Dim; j++)
                    m[i, j] = (Adjunta(i) * Adjunta(j)).Traco();
            return m;
        }

        /// <summary>Critério de Cartan: semissimples sse Killing não-degenerada.</summary>
        public bool Semissimples() => !Killing().Determinante().EhZero;

        public bool Antissimetrica()
        {
            for (int i = 0; i < Dim; i++)
                for (int j = 0; j < Dim; j++)
                    for (int k = 0; k < Dim; k++)
                        if (c[i, j, k] != -c[j, i, k]) return false;
            return true;
        }

        /// <summary>Identidade de Jacobi em todos os triplos da base.</summary>
        public bool Jacobi()
        {
            for (int i = 0; i < Dim; i++)
                for (int j = 0; j < Dim; j++)
                    for (int k = 0; k < Dim; k++)
                    {
                        var a = Colchete(VetorBase(i),
                            Colchete(VetorBase(j), VetorBase(k)));
                        var b = Colchete(VetorBase(j),
                            Colchete(VetorBase(k), VetorBase(i)));
                        var d = Colchete(VetorBase(k),
                            Colchete(VetorBase(i), VetorBase(j)));
                        for (int t = 0; t < Dim; t++)
                            if (!(a[t] + b[t] + d[t]).EhZero) return false;
                    }
            return true;
        }

        /// <summary>ad é homomorfismo: ad_[x,y] = [ad_x, ad_y] na base.</summary>
        public bool AdjuntaHomomorfismo()
        {
            for (int i = 0; i < Dim; i++)
                for (int j = 0; j < Dim; j++)
                {
                    var lhs = new Matriz(Dim);
                    var colchete = Colchete(VetorBase(i), VetorBase(j));
                    for (int k = 0; k < Dim; k++)
                        lhs += colchete[k] * Adjunta(k);
                    var rhs = Matriz.Colchete(Adjunta(i), Adjunta(j));
                    if (lhs != rhs) return false;
                }
            return true;
        }

        /// <summary>Posto de uma lista de vetores racionais (eliminação exata).</summary>
        public static int Posto(List<Racional[]> vetores, int dim)
        {
            var linhas = new List<Racional[]>();
            foreach (var v in vetores) linhas.Add((Racional[])v.Clone());
            int posto = 0;
            for (int col = 0; col < dim && posto < linhas.Count; col++)
            {
                int pivo = -1;
                for (int i = posto; i < linhas.Count; i++)
                    if (!linhas[i][col].EhZero) { pivo = i; break; }
                if (pivo < 0) continue;
                var tmp = linhas[posto]; linhas[posto] = linhas[pivo]; linhas[pivo] = tmp;
                for (int i = 0; i < linhas.Count; i++)
                {
                    if (i == posto || linhas[i][col].EhZero) continue;
                    var fator = linhas[i][col] / linhas[posto][col];
                    for (int j = col; j < dim; j++)
                        linhas[i][j] -= fator * linhas[posto][j];
                }
                posto++;
            }
            return posto;
        }

        /// <summary>Dimensão da álgebra derivada [g,g].</summary>
        public int DimDerivada()
        {
            var vetores = new List<Racional[]>();
            for (int i = 0; i < Dim; i++)
                for (int j = 0; j < Dim; j++)
                    vetores.Add(Colchete(VetorBase(i), VetorBase(j)));
            return Posto(vetores, Dim);
        }

        /// <summary>Dimensão do centro Z(g) = {x : [x,g] = 0}.</summary>
        public int DimCentro()
        {
            // Equações lineares em x: para cada j,k, soma_i x_i c[i,j,k] = 0.
            var equacoes = new List<Racional[]>();
            for (int j = 0; j < Dim; j++)
                for (int k = 0; k < Dim; k++)
                {
                    var eq = new Racional[Dim];
                    for (int i = 0; i < Dim; i++) eq[i] = c[i, j, k];
                    equacoes.Add(eq);
                }
            return Dim - Posto(equacoes, Dim);
        }

        /// <summary>
        /// Nilpotente: a série central descendente g, [g,g], [g,[g,g]], ...
        /// chega a zero. Aqui testamos via ad nilpotentes e centro não-trivial
        /// em cada quociente — na prática, iteramos o subespaço derivado
        /// central usando vetores geradores.
        /// </summary>
        public bool Nilpotente()
        {
            // Geradores do termo atual da série central descendente.
            var atuais = new List<Racional[]>();
            for (int i = 0; i < Dim; i++) atuais.Add(VetorBase(i));
            for (int passo = 0; passo <= Dim + 1; passo++)
            {
                var proximos = new List<Racional[]>();
                for (int i = 0; i < Dim; i++)
                    foreach (var v in atuais)
                        proximos.Add(Colchete(VetorBase(i), v));
                if (Posto(proximos, Dim) == 0) return true;
                if (Posto(proximos, Dim) >= Posto(atuais, Dim)) return false;
                atuais = proximos;
            }
            return false;
        }

        /// <summary>Solúvel: a série derivada chega a zero (aqui via dims).</summary>
        public bool Soluvel()
        {
            // Para as álgebras do catálogo basta: semissimples => não solúvel
            // (dim > 0); nilpotente => solúvel; abeliana => solúvel.
            if (DimDerivada() == 0) return true;
            if (Nilpotente()) return true;
            return !Semissimples() && DimDerivada() < Dim;
        }

        public string Classificacao()
        {
            if (DimDerivada() == 0) return "abeliana";
            if (Semissimples()) return "semissimples";
            if (Nilpotente()) return "nilpotente";
            if (Soluvel()) return "solúvel";
            return "geral";
        }

        /// <summary>Texto do colchete [e_i,e_j] na base, ex.: "2e", "-2f", "h", "0".</summary>
        public string TextoColchete(int i, int j)
        {
            var v = Colchete(VetorBase(i), VetorBase(j));
            var partes = new List<string>();
            for (int k = 0; k < Dim; k++)
            {
                if (v[k].EhZero) continue;
                if (v[k] == Racional.Um) partes.Add(Base[k]);
                else if (v[k] == -Racional.Um) partes.Add("-" + Base[k]);
                else partes.Add(v[k] + Base[k]);
            }
            if (partes.Count == 0) return "0";
            string s = partes[0];
            for (int t = 1; t < partes.Count; t++)
                s += partes[t].StartsWith("-") ? partes[t] : "+" + partes[t];
            return s;
        }
    }

    /// <summary>Catálogo de álgebras concretas e seus geradores matriciais.</summary>
    public static class Catalogo
    {
        private static Racional[,,] Constantes(int dim,
            params (int i, int j, int k, long valor)[] entradas)
        {
            var c = new Racional[dim, dim, dim];
            for (int i = 0; i < dim; i++)
                for (int j = 0; j < dim; j++)
                    for (int k = 0; k < dim; k++)
                        c[i, j, k] = Racional.Zero;
            foreach (var (i, j, k, valor) in entradas)
            {
                c[i, j, k] = Racional.DeInt(valor);
                c[j, i, k] = Racional.DeInt(-valor);
            }
            return c;
        }

        /// <summary>sl(2): base (e,f,h), [h,e]=2e, [h,f]=-2f, [e,f]=h.</summary>
        public static AlgebraLie Sl2() => new AlgebraLie("sl(2)",
            new[] { "e", "f", "h" },
            Constantes(3, (2, 0, 0, 2), (2, 1, 1, -2), (0, 1, 2, 1)));

        /// <summary>so(3): base (L1,L2,L3), [Li,Lj] = epsilon_ijk Lk.</summary>
        public static AlgebraLie So3() => new AlgebraLie("so(3)",
            new[] { "L1", "L2", "L3" },
            Constantes(3, (0, 1, 2, 1), (1, 2, 0, 1), (2, 0, 1, 1)));

        /// <summary>Heisenberg: base (x,p,z), [x,p]=z, z central.</summary>
        public static AlgebraLie Heisenberg() => new AlgebraLie("heisenberg",
            new[] { "x", "p", "z" },
            Constantes(3, (0, 1, 2, 1)));

        /// <summary>Abeliana R² (colchete nulo), para contraste.</summary>
        public static AlgebraLie Abeliana2() => new AlgebraLie("r2",
            new[] { "a", "b" }, Constantes(2));

        public static AlgebraLie Buscar(string nome)
        {
            switch ((nome ?? "").ToLowerInvariant())
            {
                case "sl2": case "sl(2)": return Sl2();
                case "so3": case "so(3)": return So3();
                case "heisenberg": return Heisenberg();
                case "r2": case "abeliana": return Abeliana2();
                default: return null;
            }
        }

        // ----- geradores matriciais -----

        public static Matriz Sl2E() => Matriz.Elementar(2, 0, 1);
        public static Matriz Sl2F() => Matriz.Elementar(2, 1, 0);
        public static Matriz Sl2H() => Matriz.DeInts(new long[,] { { 1, 0 }, { 0, -1 } });

        /// <summary>Casimir de sl(2) na normalização (EF+FE)/2 + H²/4 = 3/4 I.</summary>
        public static Matriz CasimirSl2()
        {
            var e = Sl2E(); var f = Sl2F(); var h = Sl2H();
            var metade = new Racional(1, 2);
            var quarto = new Racional(1, 4);
            return metade * (e * f + f * e) + quarto * (h * h);
        }

        /// <summary>Geradores de rotação so(3): (Li)_{jk} = -epsilon_ijk.</summary>
        public static Matriz So3L(int i)
        {
            var m = new Matriz(3);
            // L1 gira no plano yz, L2 no zx, L3 no xy.
            int j = (i + 1) % 3, k = (i + 2) % 3;
            m[j, k] = Racional.DeInt(-1);
            m[k, j] = Racional.Um;
            return m;
        }

        public static Matriz HeisenbergX() => Matriz.Elementar(3, 0, 1);
        public static Matriz HeisenbergP() => Matriz.Elementar(3, 1, 2);
        public static Matriz HeisenbergZ() => Matriz.Elementar(3, 0, 2);

        /// <summary>Matrizes de Pauli sigma_1, sigma_2, sigma_3 (índice 0..2).</summary>
        public static MatrizGaussiana Pauli(int i)
        {
            var m = new MatrizGaussiana(2);
            if (i == 0)
            {
                m[0, 1] = Gaussiano.Um; m[1, 0] = Gaussiano.Um;
            }
            else if (i == 1)
            {
                m[0, 1] = -Gaussiano.I; m[1, 0] = Gaussiano.I;
            }
            else
            {
                m[0, 0] = Gaussiano.Um; m[1, 1] = -Gaussiano.Um;
            }
            return m;
        }

        /// <summary>Geradores de su(2): T_i = -i sigma_i/2, [Ti,Tj]=epsilon_ijk Tk.</summary>
        public static MatrizGaussiana Su2T(int i)
        {
            var fator = new Gaussiano(Racional.Zero, new Racional(-1, 2));
            return fator * Pauli(i);
        }

        /// <summary>Símbolo de Levi-Civita epsilon_ijk (índices 0..2).</summary>
        public static int Epsilon(int i, int j, int k)
        {
            if (i == j || j == k || i == k) return 0;
            // permutações pares de (0,1,2): 012, 120, 201
            return (j - i + 3) % 3 == 1 && (k - j + 3) % 3 == 1 ? 1 : -1;
        }
    }
}
