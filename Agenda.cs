using System;

namespace AgendaTelefonica
{
    /// <summary>
    /// Gestiona la agenda. Usa un VECTOR de registros (Contacto[]) de
    /// capacidad fija y una MATRIZ de enteros (categoría x favorito) para
    /// el reporte de resumen.
    /// </summary>
    public class Agenda
    {
        public const int Capacidad = 100;

        // Vector auxiliar con los nombres de categoría (índice 0=F, 1=T, 2=O)
        public static readonly string[] NombresCategoria = { "Familia", "Trabajo", "Otro" };

        private readonly Contacto[] _contactos;   // vector de registros
        private int _cantidad;                    // contactos registrados

        public Agenda()
        {
            _contactos = new Contacto[Capacidad];
            _cantidad = 0;
        }

        public int Cantidad => _cantidad;
        public bool EstaLlena => _cantidad == Capacidad;

        /// <summary>Convierte el carácter de categoría en índice de fila.</summary>
        public static int IndiceCategoria(char categoria)
        {
            switch (char.ToUpperInvariant(categoria))
            {
                case 'F': return 0;
                case 'T': return 1;
                default: return 2;
            }
        }

        public bool ExisteTelefono(string telefono)
        {
            for (int i = 0; i < _cantidad; i++)
            {
                if (_contactos[i].Telefono == telefono) return true;
            }
            return false;
        }

        public void Registrar(Contacto nuevo)
        {
            if (EstaLlena)
                throw new InvalidOperationException($"La agenda está llena (máximo {Capacidad} contactos).");

            if (ExisteTelefono(nuevo.Telefono))
                throw new InvalidOperationException("Ya existe un contacto con ese número telefónico.");

            _contactos[_cantidad] = nuevo;
            _cantidad++;
        }

        public Contacto Obtener(int indice)
        {
            if (indice < 0 || indice >= _cantidad)
                throw new IndexOutOfRangeException("Posición fuera del rango de la agenda.");
            return _contactos[indice];
        }

        /// <summary>Busca por fragmento del nombre. Devuelve un vector con los resultados.</summary>
        public Contacto[] BuscarPorNombre(string texto)
        {
            Contacto[] resultado = new Contacto[_cantidad];
            int n = 0;
            for (int i = 0; i < _cantidad; i++)
            {
                if (_contactos[i].Nombres.Contains(texto.Trim(), StringComparison.OrdinalIgnoreCase))
                    resultado[n++] = _contactos[i];
            }
            return Recortar(resultado, n);
        }

        public Contacto[] BuscarPorCategoria(char categoria)
        {
            char c = Validador.ValidarCategoria(categoria);
            Contacto[] resultado = new Contacto[_cantidad];
            int n = 0;
            for (int i = 0; i < _cantidad; i++)
            {
                if (_contactos[i].Categoria == c)
                    resultado[n++] = _contactos[i];
            }
            return Recortar(resultado, n);
        }

        public Contacto[] BuscarFavoritos()
        {
            Contacto[] resultado = new Contacto[_cantidad];
            int n = 0;
            for (int i = 0; i < _cantidad; i++)
            {
                if (_contactos[i].Favorito)
                    resultado[n++] = _contactos[i];
            }
            return Recortar(resultado, n);
        }

        /// <summary>
        /// Construye la matriz de resumen: 3 filas (categorías) x 2 columnas
        /// (0 = no favorito, 1 = favorito).
        /// </summary>
        public int[,] GenerarMatrizResumen()
        {
            int[,] matriz = new int[NombresCategoria.Length, 2];
            for (int i = 0; i < _cantidad; i++)
            {
                int fila = IndiceCategoria(_contactos[i].Categoria);
                int columna = _contactos[i].Favorito ? 1 : 0;
                matriz[fila, columna]++;
            }
            return matriz;
        }

        /// <summary>
        /// Edad promedio (real). Conversión explícita int -> double para
        /// evitar la división entera.
        /// </summary>
        public double EdadPromedio()
        {
            if (_cantidad == 0) return 0.0;
            int suma = 0;
            for (int i = 0; i < _cantidad; i++)
                suma += _contactos[i].Edad;
            return (double)suma / _cantidad;
        }

        private static Contacto[] Recortar(Contacto[] origen, int n)
        {
            Contacto[] r = new Contacto[n];
            for (int i = 0; i < n; i++) r[i] = origen[i];
            return r;
        }
    }
}
