using Spectre.Console;
using GimnasioMiembro.Models;
using GimnasioMiembro.Services;

namespace GimnasioMiembro.MainScreens
{
    public class MainMenu
    {
        private readonly MiembroService _service;
        private bool running = true;

        public MainMenu(MiembroService service)
        {
            _service = service;
        }

        public void Show()
        {
            while (running)
            {
                var option = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[bold yellow]Menú Gimnasio - Miembros[/]")
                        .AddChoices(new[]
                        {
                            "Registrar miembro",
                            "Listar miembros",
                            "Buscar por cédula",
                            "Actualizar teléfono",
                            "Eliminar miembro",
                            "Salir"
                        }));

                switch (option)
                {
                    case "Registrar miembro": RegistrarMiembro(); break;
                    case "Listar miembros": ListarMiembros(); break;
                    case "Buscar por cédula": BuscarMiembro(); break;
                    case "Actualizar teléfono": ActualizarTelefono(); break;
                    case "Eliminar miembro": EliminarMiembro(); break;
                    case "Salir": running = false; break;
                }
            }
        }

        private void RegistrarMiembro()
        {
            var nombre = AnsiConsole.Ask<string>("Nombre completo:");
            var cedula = AnsiConsole.Ask<string>("Cédula:");
            var telefono = AnsiConsole.Ask<string>("Teléfono:");

            _service.RegistrarMiembro(new Miembro { NombreCompleto = nombre, Cedula = cedula, Telefono = telefono });
            AnsiConsole.MarkupLine("[green]Miembro registrado correctamente![/]");
        }

        private void ListarMiembros()
        {
            var miembros = _service.ListarMiembros();
            var table = new Table();
            table.AddColumn("Cédula");
            table.AddColumn("Nombre");
            table.AddColumn("Teléfono");

            foreach (var m in miembros)
                table.AddRow(m.Cedula, m.NombreCompleto, m.Telefono);

            AnsiConsole.Write(table);
        }

        private void BuscarMiembro()
        {
            var cedula = AnsiConsole.Ask<string>("Ingrese la cédula:");
            var miembro = _service.BuscarPorCedula(cedula);
            if (miembro != null)
                AnsiConsole.MarkupLine($"[yellow]Nombre:[/] {miembro.NombreCompleto} | [yellow]Teléfono:[/] {miembro.Telefono}");
            else
                AnsiConsole.MarkupLine("[red]Miembro no encontrado[/]");
        }

        private void ActualizarTelefono()
        {
            var cedula = AnsiConsole.Ask<string>("Cédula del miembro:");
            var nuevoTelefono = AnsiConsole.Ask<string>("Nuevo teléfono:");
            _service.ActualizarTelefono(cedula, nuevoTelefono);
            AnsiConsole.MarkupLine("[green]Teléfono actualizado[/]");
        }

        private void EliminarMiembro()
        {
            var cedula = AnsiConsole.Ask<string>("Cédula del miembro a eliminar:");
            _service.EliminarMiembro(cedula);
            AnsiConsole.MarkupLine("[red]Miembro eliminado[/]");
        }
    }
}