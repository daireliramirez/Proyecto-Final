using LaundryApp.Connection;
using LaundryApp.Models;

namespace LaundryApp.Repository;
//CLASE Y CAMPO PRIVADO
public class LaundryRepository(AppDbContext dbContext) {
 
 //Campo privado al cual se le inyecta una referencia dela conexion a la base de datos
  private readonly AppDbContext _dbContext = dbContext;

//Este metodo consulta la base de datos para traer una coleccion de lavanderias
  public List<Laundry> FindAll() {
   List<Laundry> laundry = _dbContext.Laundry.ToList();

   return laundry;
  }
//Comprobar si al menos existe un registro
  public bool ExistOne() {
    return _dbContext.Laundry.Any();
  }
//Eliminar por ID
  public int Delete(int id) {
    var laundry = _dbContext.Laundry.FirstOrDefault( b => b.IdLavanderia == id);

    if(laundry is null) return 0;

    _dbContext.Laundry.Remove(laundry);
    _dbContext.SaveChanges();

    return 1;
  }
//INSERTAR UNA LAVANDERIA
  public int Create(string nombre, string horario, string direccion) {
    Laundry laundry = new(){Nombre = nombre, Horario = horario, Direccion = direccion};
  
  _dbContext.Add(laundry);

  return _dbContext.SaveChanges();
  }
//ACTUALIZAR UN REGISTRO EXISTENTE
  public int Update(int id, string nombre, string horario, string direccion) {
   var laundry = _dbContext.Laundry.FirstOrDefault( b => b.IdLavanderia == id);

    if(laundry is null) return 0;

    laundry.Nombre = nombre;
    laundry.Horario = horario;
    laundry.Direccion = direccion;

    return _dbContext.SaveChanges();

  }
 }