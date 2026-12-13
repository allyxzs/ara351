// Web.cs — servidor HTTP próprio via TcpListener, só 127.0.0.1.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Ara351
{
    public static class Web
    {
        private static string Resposta(int codigo, string motivo, string tipo,
            string corpo)
        {
            int bytes = Encoding.UTF8.GetByteCount(corpo);
            return "HTTP/1.1 " + codigo + " " + motivo +
                "\r\nContent-Type: " + tipo +
                "\r\nContent-Length: " + bytes +
                "\r\nConnection: close\r\n\r\n" + corpo;
        }

        private static string JsonResposta(string corpo) =>
            Resposta(200, "OK", "application/json; charset=utf-8", corpo + "\n");

        private static string Erro(int codigo, string motivo, string mensagem) =>
            Resposta(codigo, motivo, "application/json; charset=utf-8",
                Json.Objeto(new List<(string, string)>
                    { ("erro", Json.Texto(mensagem)) }) + "\n");

        private static string PaginaInicial()
        {
            var linhas = new List<string>
            {
                "<!DOCTYPE html>",
                "<html lang=\"pt-BR\">",
                "<head><meta charset=\"utf-8\"><title>ARA 351 — Álgebras de Lie</title></head>",
                "<body style=\"background:#0d1117;color:#e6edf3;font-family:monospace;text-align:center\">",
                "<h1>ARA 351 — Álgebras de Lie em C#</h1>",
                "<p><em>\"A simetria infinitesimal.\"</em></p>",
                "<img src=\"/api/grafico.svg\" alt=\"Raízes de A2 e diagramas de Dynkin\" width=\"760\">",
                "<p>API: /api/algebra?nome=sl2 · /api/raizes?tipo=A2 · /api/exp?angulo=3.141593</p>",
                "</body></html>",
            };
            return string.Join("\n", linhas) + "\n";
        }

        private static string ApiAlgebra(Dictionary<string, string> parms)
        {
            if (!parms.TryGetValue("nome", out string nome))
                return Erro(400, "Bad Request", "parâmetro nome ausente (use ?nome=sl2)");
            var algebra = Catalogo.Buscar(nome);
            if (algebra == null)
                return Erro(400, "Bad Request",
                    "álgebra desconhecida: " + nome + " (use sl2, so3, heisenberg, r2)");
            var colchetes = new List<string>();
            for (int i = 0; i < algebra.Dim; i++)
                for (int j = i + 1; j < algebra.Dim; j++)
                    colchetes.Add(Json.Texto("[" + algebra.Base[i] + "," +
                        algebra.Base[j] + "]=" + algebra.TextoColchete(i, j)));
            return JsonResposta(Json.Objeto(new List<(string, string)>
            {
                ("nome", Json.Texto(algebra.Nome)),
                ("dimensao", Json.Numero(algebra.Dim)),
                ("classificacao", Json.Texto(algebra.Classificacao())),
                ("dim_centro", Json.Numero(algebra.DimCentro())),
                ("dim_derivada", Json.Numero(algebra.DimDerivada())),
                ("killing_determinante",
                    Json.Texto(algebra.Killing().Determinante().ToString())),
                ("jacobi", Json.Logico(algebra.Jacobi())),
                ("colchetes", Json.Lista(colchetes)),
            }));
        }

        private static string ApiRaizes(Dictionary<string, string> parms)
        {
            if (!parms.TryGetValue("tipo", out string tipo))
                return Erro(400, "Bad Request", "parâmetro tipo ausente (use ?tipo=A2)");
            var cartan = Raizes.Cartan(tipo);
            if (cartan == null)
                return Erro(400, "Bad Request",
                    "tipo desconhecido: " + tipo + " (use A1, A2, B2, G2)");
            var linhasCartan = new List<string>();
            for (int i = 0; i < cartan.N; i++)
            {
                var celulas = new List<string>();
                for (int j = 0; j < cartan.N; j++)
                    celulas.Add(Json.Numero(cartan[i, j].Num));
                linhasCartan.Add(Json.Lista(celulas));
            }
            return JsonResposta(Json.Objeto(new List<(string, string)>
            {
                ("tipo", Json.Texto(tipo.ToUpperInvariant())),
                ("algebra", Json.Texto(Raizes.AlgebraDoTipo(tipo))),
                ("posto", Json.Numero(Raizes.Posto(tipo))),
                ("raizes", Json.Numero(Raizes.NumeroRaizes(tipo))),
                ("dimensao", Json.Numero(Raizes.DimensaoAlgebra(tipo))),
                ("cartan", Json.Lista(linhasCartan)),
                ("cartan_determinante", Json.Texto(cartan.Determinante().ToString())),
                ("angulo_simples_graus", Json.Numero(Raizes.AnguloSimplesGraus(tipo))),
            }));
        }

        private static string ApiExp(Dictionary<string, string> parms)
        {
            if (!parms.TryGetValue("angulo", out string texto) ||
                !double.TryParse(texto, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double angulo) ||
                double.IsNaN(angulo) || double.IsInfinity(angulo))
                return Erro(400, "Bad Request",
                    "parâmetro angulo inválido (use ?angulo=3.141593)");
            var rot = Exponencial.Rodrigues(2, angulo);
            var linhas = new List<string>();
            for (int i = 0; i < 3; i++)
            {
                var celulas = new List<string>();
                for (int j = 0; j < 3; j++) celulas.Add(Json.Numero(rot[i, j]));
                linhas.Add(Json.Lista(celulas));
            }
            return JsonResposta(Json.Objeto(new List<(string, string)>
            {
                ("eixo", Json.Texto("z")),
                ("angulo", Json.Numero(angulo)),
                ("rotacao", Json.Lista(linhas)),
            }));
        }

        private static string Rotear(string caminho)
        {
            string rota = caminho;
            var parms = new Dictionary<string, string>();
            int q = caminho.IndexOf('?');
            if (q >= 0)
            {
                rota = caminho.Substring(0, q);
                foreach (string par in caminho.Substring(q + 1).Split('&'))
                {
                    if (par.Length == 0) continue;
                    int eq = par.IndexOf('=');
                    if (eq < 0) parms[par] = "";
                    else parms[par.Substring(0, eq)] = par.Substring(eq + 1);
                }
            }
            switch (rota)
            {
                case "/":
                    return Resposta(200, "OK", "text/html; charset=utf-8",
                        PaginaInicial());
                case "/api/algebra": return ApiAlgebra(parms);
                case "/api/raizes": return ApiRaizes(parms);
                case "/api/exp": return ApiExp(parms);
                case "/api/grafico.svg":
                    return Resposta(200, "OK", "image/svg+xml; charset=utf-8",
                        Svg.GerarGraficoSvg());
                default:
                    return Erro(404, "Not Found", "rota não encontrada: " + rota);
            }
        }

        private static string Responder(string requisicao)
        {
            string[] linhas = requisicao.Split('\n');
            if (linhas.Length == 0)
                return Erro(400, "Bad Request", "requisição vazia");
            string[] partes = linhas[0].Trim().Split(' ');
            if (partes.Length < 2)
                return Erro(400, "Bad Request", "requisição malformada");
            if (partes[0] != "GET")
                return Erro(405, "Method Not Allowed", "método não permitido");
            return Rotear(partes[1]);
        }

        public static void Servir(int porta)
        {
            var listener = new TcpListener(IPAddress.Parse("127.0.0.1"), porta);
            listener.Start();
            Console.WriteLine(
                "ARA 351 ouvindo em http://127.0.0.1:" + porta + "/ (Ctrl+C para parar)");
            Console.Out.Flush();
            while (true)
            {
                using (var cliente = listener.AcceptTcpClient())
                using (var stream = cliente.GetStream())
                {
                    var buffer = new byte[8192];
                    int lidos = stream.Read(buffer, 0, buffer.Length);
                    if (lidos > 0)
                    {
                        string requisicao = Encoding.UTF8.GetString(buffer, 0, lidos);
                        byte[] bytes = Encoding.UTF8.GetBytes(Responder(requisicao));
                        stream.Write(bytes, 0, bytes.Length);
                    }
                }
            }
        }
    }
}
