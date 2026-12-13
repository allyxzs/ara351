// Json.cs — JSON montado à mão (sem dependências).
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Ara351
{
    public static class Json
    {
        public static string Escapar(string s)
        {
            var sb = new StringBuilder();
            foreach (char ch in s)
            {
                if (ch == '"') sb.Append("\\\"");
                else if (ch == '\\') sb.Append("\\\\");
                else if (ch == '\n') sb.Append("\\n");
                else sb.Append(ch);
            }
            return sb.ToString();
        }

        public static string Texto(string s) => "\"" + Escapar(s) + "\"";
        public static string Numero(long v) => v.ToString(CultureInfo.InvariantCulture);
        public static string Numero(double v) =>
            v.ToString("0.000000", CultureInfo.InvariantCulture);
        public static string Logico(bool b) => b ? "true" : "false";

        public static string Lista(List<string> itens) =>
            "[" + string.Join(", ", itens) + "]";

        public static string Objeto(List<(string chave, string valor)> pares)
        {
            var partes = new List<string>();
            foreach (var (chave, valor) in pares)
                partes.Add(Texto(chave) + ": " + valor);
            return "{" + string.Join(", ", partes) + "}";
        }
    }
}
