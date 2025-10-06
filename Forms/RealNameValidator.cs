using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace SistemaEscolarModerno.Forms
{
    internal static class RealNameValidator
    {
        // Palabras permitidas cortas (partículas comunes en nombres en español)
        private static readonly HashSet<string> Particulas = new(StringComparer.OrdinalIgnoreCase)
        { "de","del","la","las","los","y","san","santa","da","do","dos","das" };

        // Lista pequeña de ofensivos y pseudónimos típicos (puedes ampliarla)
        private static readonly string[] BanList =
        {
            "xxx","puto","puta","pendejo","pendeja","idiota","imbecil","cabron","mierda","pito","verga","ching",
            "anonimo","anónimo","desconocido","no aplica","na","n/a","admin","root","prueba","test","usuario","default",
            "none","null","fake","falso"
        };

        private static readonly Regex RxLettersSpaces = new(@"^[\p{L}\p{M}\s\-'’]+$");
        private static readonly Regex RxMultiSpaces = new(@"\s{2,}");
        private static readonly Regex RxDigits = new(@"\d");
        private static readonly Regex RxWeird = new(@"[^\p{L}\p{M}\s\-'’]"); // símbolos raros
        private static readonly Regex RxRepeatChar = new(@"(.)\1{3,}", RegexOptions.IgnoreCase); // aaaa o !!!! etc.

        public static bool IsLikelyRealSpanishName(string? name, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                error = "El nombre es obligatorio.";
                return false;
            }

            // Normalización básica
            name = RxMultiSpaces.Replace(name.Trim(), " ");

            // Longitud mínima razonable
            if (name.Length < 3)
            {
                error = "El nombre es demasiado corto.";
                return false;
            }

            // Solo letras/espacios/apóstrofo/guión
            if (!RxLettersSpaces.IsMatch(name) || RxDigits.IsMatch(name) || RxWeird.IsMatch(name))
            {
                error = "El nombre contiene caracteres no permitidos.";
                return false;
            }

            // Repeticiones obvias (aaaa, zzzzz)
            if (RxRepeatChar.IsMatch(name))
            {
                error = "El nombre no parece real (repeticiones anómalas).";
                return false;
            }

            // Tokens
            var tokens = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // No se acepta un único token de 1 letra
            if (tokens.Length == 1 && tokens[0].Length == 1)
            {
                error = "El nombre no puede ser solo una letra.";
                return false;
            }

            // Requiere al menos 2 tokens útiles (nombre y apellido),
            // salvo que el nombre único sea largo (>= 3) y no esté en la banlist.
            int utiles = tokens.Count(t => t.Length >= 2 || Particulas.Contains(t));
            if (tokens.Length < 2 || utiles < 2)
            {
                // permitimos casos como "María-José" si tiene guión y es largo
                if (!(tokens.Length == 1 && tokens[0].Length >= 3 && tokens[0].Contains('-')))
                {
                    error = "Incluye nombre y apellido reales.";
                    return false;
                }
            }

            // Capitalización razonable (primera en mayúscula en tokens no partícula)
            foreach (var t in tokens)
            {
                if (Particulas.Contains(t)) continue;
                if (t.Length >= 2)
                {
                    var first = t[0].ToString();
                    var rest = t.Substring(1);
                    if (first != first.ToUpper(new CultureInfo("es-ES")) ||
                        rest != rest.ToLower(new CultureInfo("es-ES")))
                    {
                        // No bloqueamos por capitalización, solo un aviso suave (omitido aquí)
                        // Preferimos permitir y corregir en UI si quieres.
                    }
                }
            }

            // Pseudónimos u ofensivos
            string norm = name.ToLowerInvariant();
            if (BanList.Any(b => norm.Contains(b)))
            {
                error = "El nombre ingresado no es apropiado para un registro.";
                return false;
            }

            // Densidad de letras (por si alguien mete demasiados símbolos válidos)
            int letters = name.Count(char.IsLetter);
            if (letters < (int)Math.Ceiling(name.Length * 0.7))
            {
                error = "El nombre no parece real.";
                return false;
            }

            // Tokens de una sola letra NO permitidos salvo partículas “y” o inicial con punto (no aceptamos punto aquí)
            foreach (var t in tokens)
            {
                if (t.Length == 1 && !Particulas.Contains(t))
                {
                    error = "Usa nombres reales, evita iniciales sueltas.";
                    return false;
                }
            }

            return true;
        }
    }
}
