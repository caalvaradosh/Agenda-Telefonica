using System;

namespace AgendaTelefonica
{
    /// <summary>
    /// Registro (struct) que representa un contacto de la agenda.
    /// Es un tipo por valor: cada elemento del vector guarda sus datos
    /// directamente. Todos los atributos son privados (encapsulamiento) y
    /// se validan al asignarlos.
    /// </summary>
    public struct Contacto
    {
        private string _nombres;    // texto
        private string _telefono;   // texto (conserva el 0 inicial)
        private string _correo;     // texto
        private char _categoria;    // carácter: 'F', 'T' u 'O'
        private int _edad;          // entero
        private bool _favorito;     // lógico

        public Contacto(string nombres, string telefono, string correo,
                        char categoria, int edad, bool favorito)
        {
            // Se inicializan los campos para poder usar las propiedades
            _nombres = string.Empty;
            _telefono = string.Empty;
            _correo = string.Empty;
            _categoria = 'O';
            _edad = 0;
            _favorito = false;

            Nombres = nombres;
            Telefono = telefono;
            Correo = correo;
            Categoria = categoria;
            Edad = edad;
            Favorito = favorito;
        }

        public string Nombres
        {
            get => _nombres;
            set => _nombres = Validador.ValidarNombres(value);
        }

        public string Telefono
        {
            get => _telefono;
            set => _telefono = Validador.ValidarTelefono(value);
        }

        public string Correo
        {
            get => _correo;
            set => _correo = Validador.ValidarCorreo(value);
        }

        public char Categoria
        {
            get => _categoria;
            set => _categoria = Validador.ValidarCategoria(value);
        }

        public int Edad
        {
            get => _edad;
            set => _edad = Validador.ValidarEdad(value);
        }

        public bool Favorito
        {
            get => _favorito;
            set => _favorito = value;
        }

        /// <summary>Nombre completo de la categoría a partir del carácter.</summary>
        public string NombreCategoria => Agenda.NombresCategoria[Agenda.IndiceCategoria(_categoria)];

        public override string ToString() =>
            $"{Nombres,-24} {Telefono,-11} {Correo,-26} {NombreCategoria,-8} {Edad,3}  {(Favorito ? "Sí" : "No")}";
    }
}
