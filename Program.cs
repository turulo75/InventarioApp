//================================================
// SISTEMA DE INVENTARIO - Clase 1.2
// Estado: Estructura profesional configurada
//================================================

using System.Reflection; //importar el espacio de nombres para trabajar con ensamblados

var assembly = Assembly.GetExecutingAssembly(); // Obtener información del ensamblado actual
var version = assembly.GetName().Version; // Obtener la versión del ensamblado

Console.WriteLine("█▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀█");
Console.WriteLine("█  SISTEMA DE GESTION DE INVENTARIO  █");
Console.WriteLine("█▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄█");
Console.WriteLine("");
Console.WriteLine($"Versión del ensamblado: {version}"); //Muestra la versión del ensamblado
Console.WriteLine($"Plataforma: {Environment.OSVersion}"); //Muestra la plataforma (S.O.) en la que se está ejecutando la aplicación
Console.WriteLine($".NET Version: {Environment.Version}"); //Muestra la versión de .NET
Console.WriteLine("");
Console.WriteLine("Estructura del proyecto");
Console.WriteLine("  InventarioApp");
Console.WriteLine("    |-- Program.cs");
Console.WriteLine("    |-- InventarioApp.csproj");
Console.WriteLine("    |-- gitignore");
Console.WriteLine("    |-- README.md");
Console.WriteLine("    |-- src/");
Console.WriteLine("        |--Models/ (Proxima clase)");
Console.WriteLine("Configuracion .csproj");
Console.WriteLine("Carpeta src/ Creada");
Console.WriteLine("Metadatos configurados");
Console.WriteLine("");
Console.WriteLine("Proximo paso: Checkpoint");