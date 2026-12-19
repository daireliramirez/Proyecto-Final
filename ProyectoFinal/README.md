<<<<<<< HEAD
using Microsoft.Data.Sqlite;
using LaundryApp.Database;

var db =  new Database("./laundry.db");
var connection = db.Getconnection();

//CONSULTA A LA BASE DE DATOS
var sql = "SELECT * FROM cliente";

using var command = new SqliteCommand(sql, connection);
var reader = command.ExecuteReader();

// while (reader.Read()) {
//    var id = reader.GetInt32(0);
//    var firstName = reader.GetString(1);
//    var lastName = reader.GetString(2);
//    var telefono = reader.GetInt32(3);
//  Console.WriteLine($"El cliente con id {id} se llama {firstName} {lastName} y su telefono es {telefono}");
// } 

Inserta registro en la base de datos
var sql = "INSERT INTO cliente(nombre, apellido, telefono) VALUES(@nombre, @apellido, @telefono)RETURNING id_cliente;";

command.Parameters.AddWithValues("@nombre", "Daireli");
command.Parameters.AddWithValues("@apellido", "Ramirez");
command.Parameters.AddWithValues("@telefono", "809-123-1234");

var lasId = commandId.ExecuteScalar();
//var rowInserted = command.ExecuteNonQuery();

// Recuperar el id generado

Console.WriteLine($"El ultimo registro insertado es: {lastIdInserted}");

//ELIMINAR
//  var sql = "DELETE FROM cliente WHERE id_cliente = @id_cliente";
//  int id = 2;

//  using var command = new SqliteCommand(sql, connection);
//  command.Parameters.AddWithValues("@id_cliente", id);

// var rowDeleted = command.ExecuteNonQuery();
// Console.WriteLine($"El cliente con el id {id} fue eliminado");

//ACTUALIZAR
var sql = """
UPDATE cliente SET nombre = @nombre, apellido = @apellido, telefono = @telefono
WHERE id_cliente = @id;

""";
int id = 2;

using var command = nre SqliteCommand(sql, connection);

command.Parameters.AddWithValues("@nombre", "Daireli");
command.Parameters.AddWithValues("@apellido", "Ramirez");
command.Parameters.AddWithValues("@nombre", "809-123-1234");
command.Parameters.AddWithValues("@id", "2");

var rowUpdate = command.ExecuteNonQuery();
Console.WriteLine($"El cliente con el id {id} ha sido actualizado.");
=======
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
>>>>>>> 3ed08dc73b780eae6e723f0e4fcf9a16d568d470
