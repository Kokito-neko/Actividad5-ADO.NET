using GimnasioMiembro.Database;
using GimnasioMiembro.Repository;
using GimnasioMiembro.Services;
using GimnasioMiembro.MainScreens;

class Program
{
    static void Main()
    {
        var db = new SqliteDatabase("gimnasio.db");
        var repo = new MiembroRepository(db);
        var service = new MiembroService(repo);
        var menu = new MainMenu(service);

        menu.Show();
    }
}