using System;

namespace AgendaTelefonica
{
    /// <summary>
    /// Clase utilitaria con las reglas de validación. Lanza excepciones
    /// (ArgumentException / FormatException) cuando un dato no es válido.
    /// </summary>
    public static class Validador
    {
        public const int EdadMinima = 0;
        public const int EdadMaxima = 120;

        public static string ValidarNombres(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException("El nombre no puede estar vacío.");

            valor = valor.Trim();
            if (valor.Length < 3 || valor.Length > 40)
                throw new ArgumentException("El nombre debe tener entre 3 y 40 caracteres.");

            for (int i = 0; i < valor.Length; i++)
            {
                char c = valor[i];
                if (!char.IsLetter(c) && c != ' ')
                    throw new ArgumentException("El nombre solo puede contener letras y espacios.");
            }
            return valor;
        }

        public static string ValidarTelefono(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException("El teléfono no puede estar vacío.");

            valor = valor.Trim();
            if (valor.Length != 10)
                throw new ArgumentException("El teléfono debe tener exactamente 10 dígitos.");

            for (int i = 0; i < valor.Length; i++)
            {
                if (!char.IsDigit(valor[i]))
                    throw new ArgumentException("El teléfono solo puede contener dígitos.");
            }

            if (valor[0] != '0')
                throw new ArgumentException("El teléfono debe empezar con 0 (formato ecuatoriano).");

            return valor;
        }

        public static string ValidarCorreo(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException("El correo no puede estar vacío.");

            valor = valor.Trim();
            int arroba = valor.IndexOf('@');
            int punto = valor.LastIndexOf('.');

            bool valido = arroba > 0                    // algo antes de @
                          && arroba == valor.LastIndexOf('@')   // una sola @
                          && punto > arroba + 1         // punto después de @
                          && punto < valor.Length - 1   // algo después del punto
                          && valor.IndexOf(' ') < 0;    // sin espacios
            if (!valido)
                throw new ArgumentException("El correo no tiene un formato válido (ej.: nombre@dominio.com).");

            return valor.ToLowerInvariant();
        }

        public static char ValidarCategoria(char valor)
        {
            // Conversión de tipos: normaliza a mayúscula
            char c = char.ToUpperInvariant(valor);
            if (c != 'F' && c != 'T' && c != 'O')
                throw new ArgumentException("La categoría debe ser F (familia), T (trabajo) u O (otro).");
            return c;
        }

        public static int ValidarEdad(int valor)
        {
            if (valor < EdadMinima || valor > EdadMaxima)
                throw new ArgumentException($"La edad debe estar entre {EdadMinima} y {EdadMaxima}.");
            return valor;
        }

        /// <summary>
        /// Conversión de tipos: texto (string) a entero (int). Lanza
        /// FormatException si el texto no es un número entero.
        /// </summary>
        public static int ConvertirAEntero(string texto)
        {
            if (!int.TryParse(texto?.Trim(), out int numero))
                throw new FormatException("Debe ingresar un número entero (sin letras ni decimales).");
            return numero;
        }

        /// <summary>Convierte S/N en bool.</summary>
        public static bool ConvertirSiNo(string texto)
        {
            string t = (texto ?? string.Empty).Trim().ToUpperInvariant();
            if (t == "S" || t == "SI" || t == "SÍ") return true;
            if (t == "N" || t == "NO") return false;
            throw new FormatException("Responda S (sí) o N (no).");
        }

        /// <summary>Convierte el texto de la categoría a un único carácter.</summary>
        public static char ConvertirACaracter(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto) || texto.Trim().Length != 1)
                throw new FormatException("Ingrese un único carácter.");
            return texto.Trim()[0];
        }
    }
}
