# Descripción del proyecto
LaundryApp es una aplicación de consola en C# (.NET) que gestiona un catálogo de lavanderías mediante una arquitectura por capas (Screens, Services, Repository, Connection y Program.cs). En esta versión se migró el acceso a datos hacia Entity Framework Core con SQLite (Database/clothes.db) y consultas LINQ para operaciones CRUD (FindAll, ExistOne, Create, Update, Delete), manteniendo una interfaz interactiva en consola con Spectre.Console.

# Tecnologías utilizadas
C# (.NET) (con top-level statements y constructores primarios)
Entity Framework Core (DbContext, DbSet<T>, LINQ)
SQLite (persistencia local en Database/clothes.db)
Spectre.Console (menús interactivos, FigletText, tablas y confirmaciones)

# Instrucciones para ejecutar
1.Clonar o abrir el repositorio en tu entorno de desarrollo

2.Restaurar dependencias desde la raíz del proyecto:
dotnet restore

3.Verificar la base de datos, asegurándote de que exista el esquema/archivo esperado en Database/clothes.db

5.Compilar y ejecutar la aplicación:
dotnet run
