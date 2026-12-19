using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace LaundryApp.Models;

[Table("Lavanderia")]

public class Laundry {

    [Key]
    [Column("Id_Lavanderia")]

public int IdLavanderia { get; set; }

    [Column("nombre")]

 public required string Nombre { get; set; }

    [Column("horario")]

 public required string Horario { get; set; }

    [Column("direccion")]

 public required string Direccion { get; set; }

}