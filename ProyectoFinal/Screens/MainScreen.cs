using LaundryApp.Models;
using LaundryApp.Services;
using Spectre.Console;

namespace LaundryApp.Screens;

public class MainScreen(LaundryService laundryService) {
  private readonly LaundryService _laundryService = laundryService;


  private readonly (string Text, int Value)[] choices = [
    ("1. Mostrar Lavanderias", 1),
    ("2. Eliminar Lavanderia", 2),
    ("3. Agregar una Lavanderia", 3),
    ("4. Actualizar una Lavanderia", 4),
    ("5. Salir", 0),
  ];


  public void ShowUI() {
    AnsiConsole.Clear();

    // Un banner de texto grande
    var figlet = new FigletText("Laundry @app") {
      Color = Color.Green,
      Justification = Justify.Center
    };

    AnsiConsole.Write(figlet);

    // Bucle que muestra el menú de opciones de la aplicación.
    while (true) {
      var prompt = new SelectionPrompt<(string Text, int Value)>()
      .Title("Indica una acción a realizar:")
      .AddChoices(choices)
      .HighlightStyle("Green")
      .WrapAround()
      .UseConverter(c => $"{c.Text}");

      var option = AnsiConsole.Prompt(prompt);

      List<Laundry> Laundrys = _laundryService.FindAll();

      switch (option.Value) {
        case 1:
          AnsiConsole.Clear();
          if (!_laundryService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]¡No hay Lavanderia para mostrar![/]");
            break;
          }

          var table = new Table();
          table.AddColumn("Id");
          table.AddColumn("Nombre");
          table.AddColumn("Horario");
          table.AddColumn("Direccion");

          // Inyecto valores a las filas de la tabla
          foreach (Laundry laundry in Laundrys) {
            table.AddRow(
              laundry.IdLavanderia.ToString(),
              laundry.Nombre,
              laundry.Horario,
              laundry.Direccion
            );
          }

          // Muestro la tabla
          AnsiConsole.Write(table);
          break;

        case 2:
          AnsiConsole.Clear();

          if (!_laundryService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]¡No hay Lavanderia para eliminar![/]");
            break;
          }

          int id = AnsiConsole.Ask<int>("Indica el id que quieres eliminar: ");

          AnsiConsole.WriteLine("");
          var confirmed = AnsiConsole.Confirm("¿Estás seguro?");

          if (confirmed) {
            int deleted = _laundryService.Delete(id);

            if (deleted > 0) {
              AnsiConsole.MarkupLine("\n[DarkOliveGreen1_1]Lavanderia eliminada![/]\n");
              break;
            }

            AnsiConsole.MarkupLine("\n[red]Lavanderia no encontrada![/]\n");
          }
          else {
            AnsiConsole.MarkupLine("\n[yellow]Operación cancelada![/]\n");

          }


          break;

        case 3:
          AnsiConsole.Clear();
          string nombre = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica el nombre de la lavanderia: [/]");
          string horario = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica el horario de la lavanderia: [/]");
          string direccion = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica la direccion de la lavanderia: [/]");

          AnsiConsole.WriteLine("");
          var confirmedCreate = AnsiConsole.Confirm("¿Estás seguro?");

          if (confirmedCreate) {
            var created = _laundryService.Create(nombre, horario, direccion);

            if (created > 0) {
              AnsiConsole.MarkupLine("\n[DarkOliveGreen1_1]Lavanderia creada![/]\n");
              break;
            }
          }
          else {
            AnsiConsole.MarkupLine("\n[yellow]Operación cancelada![/]\n");
          }
          break;
        case 4:
          AnsiConsole.Clear();
          if (!_laundryService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]¡No hay lavanderia para actualizar![/]");
            break;
          }

          int idUpdate = AnsiConsole.Ask<int>("Indica el id que quieres actualizar: ");
          string nombreUpdate = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica el nombre de la lavanderia: [/]");
          string horarioUpdate = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica el horario de la lavanderia: [/]");
          string direccionUpdate = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica la direccion de la lavanderia: [/]");
          
          AnsiConsole.WriteLine("");

          var confirmedUpdate = AnsiConsole.Confirm("¿Estás seguro?");

          if (confirmedUpdate) {
            var updated = _laundryService.Update(idUpdate, nombreUpdate, horarioUpdate, direccionUpdate);

            if (updated > 0) {
              AnsiConsole.MarkupLine("\n[DarkOliveGreen1_1]Lavanderia actualizado![/]\n");
              break;
            }
          }
          else {
            AnsiConsole.MarkupLine("\n[yellow]Operación cancelada![/]\n");
          }

          break;
        case 0:
          AnsiConsole.Clear();
          AnsiConsole.MarkupLine("[green]Fin de la aplicación.[/]");
          return;
      }
    }
  }
}