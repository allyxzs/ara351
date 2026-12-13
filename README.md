<p align="center">
  <img src="assets/logo.svg" alt="Logo do ARA 351" width="180">
</p>

<h1 align="center">ARA 351 — Álgebras de Lie em C#</h1>

<p align="center"><em>"A simetria infinitesimal."</em></p>

<p align="center">
  <img src="assets/print.png" alt="Terminal executando o demo do ARA 351" width="820">
</p>

<p align="center">
  <img src="assets/demo.gif" alt="Animação do demo do ARA 351" width="820">
</p>

Agente de **álgebras de Lie** da família ARA, de **allyxzs**, escrito
em **C#** (.NET 8), com **zero pacotes NuGet** — só a BCL e um harness
de testes próprio. A aritmética é **exata** (racionais próprios e
complexos gaussianos sobre Q); ponto flutuante só aparece na
exponencial de matriz, com tolerância documentada.

Um grupo de Lie é simetria contínua; sua álgebra de Lie é a versão
infinitesimal dessa simetria — o espaço tangente na identidade, com o
colchete `[X,Y] = XY − YX` medindo o quanto duas simetrias infinitesimais
não comutam. É onde moram o momento angular da mecânica quântica
(`su(2)`, Pauli), as rotações (`so(3)`) e o princípio da incerteza
(Heisenberg: `[x,p] = z` central).

## O que ele calcula

- **Colchete e Jacobi**: matrizes exatas sobre Q e Q(i), colchete de
  Lie, antissimetria e identidade de Jacobi verificadas em todos os
  triplos da base.
- **sl(2)**: base `e, f, h` com `[h,e] = 2e`, `[h,f] = −2f`,
  `[e,f] = h`; constantes de estrutura, forma de **Killing**
  (`B(e,f) = 4`, `B(h,h) = 8`, det `−128`) e **Casimir**
  `(EF+FE)/2 + H²/4 = ¾·I`, o autovalor `j(j+1)` com `j = 1/2`.
- **so(3)**: geradores de rotação com `[Li,Lj] = εijk·Lk`, Killing
  `−2·I` (det `−8`), centro trivial e derivada igual à álgebra toda —
  o isomorfismo com `(R³, ×)`.
- **su(2) e Pauli**: `[σi,σj] = 2i·εijk·σk` e `{σi,σj} = 2δij·I`
  exatos sobre Q(i); geradores `Ti = −iσi/2` com as mesmas constantes
  de so(3): `su(2) ≅ so(3)` como álgebras.
- **Heisenberg**: `[x,p] = z` com `z` central, Killing identicamente
  nula, nilpotente e solúvel; `exp` nilpotente exato
  (`exp(2x+3p+5z)` tem entrada `(0,2)` igual a `8`).
- **Representação adjunta**: matrizes `ad_X` a partir das constantes
  de estrutura e a propriedade de homomorfismo
  `ad_[x,y] = [ad_x, ad_y]` conferida exatamente.
- **Exponencial e BCH**: `exp` por série com scaling-and-squaring,
  fórmula de **Rodrigues** (`exp(π·L3) = diag(−1,−1,1)`), e o erro do
  **Baker–Campbell–Hausdorff** truncado em 2ª ordem medido
  numericamente (`≈ 8,3×10⁻⁵` para `X,Y` de norma `0,1` — ordem 3).
- **Raízes e Dynkin**: matrizes de **Cartan** de A1, A2, B2 e G2 com
  determinantes `2, 3, 2, 1`, contagem de raízes (`2, 6, 8, 12`),
  ângulos entre raízes simples (`120°`, `135°`, `150°`) e dimensões
  (`3, 8, 10, 14`).
- **Classificação**: dimensão do centro e da derivada, critério de
  **Cartan** (Killing não-degenerada ⟺ semissimples), nilpotência pela
  série central descendente.

<p align="center">
  <img src="assets/grafico.svg" alt="Raízes de A2 e diagramas de Dynkin" width="760">
</p>

## Demonstração

```
$ ./bin/ara351 demo
ARA 351 — Álgebras de Lie em C#
"A simetria infinitesimal."

== sl(2): a menor semissimples ==
  [h,e] = 2e · [h,f] = -2f · [e,f] = h
  Jacobi: ok · Killing det = -128 (não-degenerada: semissimples)
  Casimir (EF+FE)/2 + H²/4 = 3/4·I (autovalor j(j+1), j = 1/2)

== so(3) e su(2): rotações ==
  [L1,L2] = L3 · [L2,L3] = L1 · [L3,L1] = L2
  Killing de so(3) = -2·I (det -8) · centro trivial, derivada = tudo
  Pauli: [σ1,σ2] = 2iσ3 · {σi,σj} = 2δij·I · su(2) ≅ so(3)

== Heisenberg: o centro da mecânica quântica ==
  [x,p] = z (central) · dim centro = 1 · Killing nula: nilpotente
  exp(2x+3p+5z) = [1 2 8] [0 1 3] [0 0 1]

== Exponencial e BCH ==
  exp(π·L3) = diag(-1.000000, -1.000000, 1.000000) (rotação de 180° em z)
  Rodrigues vs série: erro 0.000000
  BCH 2ª ordem (X=0,1·L1, Y=0,1·L2): erro 0.000083 = O(|X|³)

== Raízes e Dynkin ==
  A2 (sl3): 6 raízes, Cartan [[2,-1],[-1,2]], det 3, ângulo simples 120.000000°
  B2 (so5): 8 raízes, det 2, ângulo 135.000000° · G2: 12 raízes, det 1, ângulo 150.000000°
  dimensões: sl2 = 3, sl3 = 8, so5 = 10, g2 = 14
```

## Comandos

```
./bin/ara351 --version        # ARA 351 1.0.0
./bin/ara351 demo             # demonstração completa
./bin/ara351 algebra sl2      # sl2 | so3 | heisenberg | r2
./bin/ara351 su2              # Pauli e geradores de su(2)
./bin/ara351 raizes A2        # A1 | A2 | B2 | G2 (Cartan e Dynkin)
./bin/ara351 exp 1.570796     # exp(angulo·L3): rotação em z
./bin/ara351 serve            # web local em http://127.0.0.1:3510/
```

## Interface web

`./bin/ara351 serve [--port 3510]` sobe um servidor mínimo
(TcpListener cru) ouvindo **só em 127.0.0.1**:

- `/` — página inicial com o gráfico;
- `/api/algebra?nome=sl2` — dimensão, classificação, centro,
  derivada, determinante de Killing e colchetes
  (também `so3`, `heisenberg`, `r2`);
- `/api/raizes?tipo=A2` — posto, raízes, dimensão, matriz de Cartan
  e ângulo entre raízes simples (`A1`, `A2`, `B2`, `G2`);
- `/api/exp?angulo=3.141593` — rotação `exp(angulo·L3)` em torno de z;
- `/api/grafico.svg` — o gráfico acima.

Parâmetros inválidos respondem **400**, rotas desconhecidas **404**
e métodos diferentes de GET **405**. O JSON é montado à mão.

## Como rodar

Requer o **.NET SDK 8**. O lançador procura `DOTNET` no ambiente,
`dotnet` no PATH ou `~/dotnet/dotnet`, e compila na primeira execução:

```
./bin/ara351 demo
make test      # compila e roda os testes
make grafico   # regenera assets/grafico.svg
make clean
```

## Estrutura

```
bin/ara351                  lançador (compila na 1ª execução)
src/Racional.cs             racionais exatos
src/Matriz.cs               matrizes sobre Q e Q(i), colchete
src/Algebra.cs              constantes de estrutura, Killing, catálogo
src/Exponencial.cs          exp, Rodrigues, BCH, exp de Heisenberg
src/Raizes.cs               Cartan, raízes de A2, Dynkin
src/Json.cs                 JSON montado à mão
src/Svg.cs                  grafico.svg gerado à mão pelo código
src/Demo.cs                 demonstração determinística
src/Web.cs                  servidor local e API JSON
src/Cli.cs                  comandos da linha de comando
src/Program.cs              ponto de entrada
tests/Testes.cs             harness próprio de testes
tools/GerarSvg.cs           regenera assets/grafico.svg
tools/make_gifs.py          gera assets/demo.gif e assets/print.png
assets/                     logo.svg, grafico.svg, demo.gif, print.png
```

## Licença

MIT — veja [LICENSE](LICENSE). Projeto de **allyxzs**, família ARA.
