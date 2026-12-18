# Agenda telefónica en C# (Práctica 01 – Estructura de Datos)

Aplicación de consola que registra y consulta contactos. Práctica de la asignatura **Estructura de Datos (UEA-L-UFB-032)**, Unidad I: Tipos de datos. Universidad Estatal Amazónica.

**Autor:** _Clide Alvarado_ – trabajo individual

## Qué hace
Menú con cinco opciones:
1. **Registrar** contacto (nombres, teléfono, correo, categoría, edad, favorito).
2. **Visualizar** todos los contactos.
3. **Consultar** por un criterio: nombre, categoría o favoritos.
4. **Reporte de resumen**: matriz categoría × favorito, totales y edad promedio.
5. **Salir**.

## Estructuras de datos usadas
| Elemento | Estructura |
|---|---|
| `Contacto` | Registro (`struct`) con campos privados y propiedades que validan |
| `Contacto[]` | Vector de hasta 100 contactos |
| `int[3,2]` | Matriz de resumen (categoría × favorito) |
| `string[]` | Vector con los nombres de categoría |

No se usan `List`, `Dictionary` ni otras colecciones.

## Clases
`Agenda` (vector y matriz), `Validador` (reglas y conversiones), `Menu` (interfaz) y `Program` (entrada).

## Tipos de datos
`string` (nombres, teléfono, correo), `char` (categoría F/T/O), `int` (edad), `bool` (favorito), `double` (edad promedio). Conversiones: `int.TryParse`, `(double)` explícito, `char.ToUpperInvariant`, S/N a `bool`.

## Cómo ejecutarlo
Requisito: [.NET SDK 8](https://dotnet.microsoft.com/download) o superior.

```bash
git clone <URL-DEL-REPOSITORIO>
cd <carpeta-del-repositorio>
dotnet run
```

También se puede abrir `AgendaTelefonica.csproj` en Visual Studio o VS Code y ejecutar.

## Validaciones
Teléfono de 10 dígitos que empieza con 0 y no repetido; correo con formato válido; categoría F, T u O; edad entera entre 0 y 120; favorito S/N. Los errores se controlan con excepciones y el programa vuelve a pedir el dato.

## Capturas
Ver la carpeta `capturas/`.

## Uso de inteligencia artificial
Se utilizó un asistente de inteligencia artificial para programación guiada (*vibe coding*, instrucciones en lenguaje natural) para proponer el diseño, generar el código y las capturas. El autor revisó y probó el programa. _(Ajustar a tu realidad.)_
