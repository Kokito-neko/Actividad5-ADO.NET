using GimnasioMiembro.Models;
using GimnasioMiembro.Repository;
using System.Collections.Generic;

namespace GimnasioMiembro.Services
{
    public class MiembroService
    {
        private readonly MiembroRepository _repository;

        public MiembroService(MiembroRepository repository)
        {
            _repository = repository;
        }

        public void RegistrarMiembro(Miembro miembro) => _repository.Insert(miembro);
        public List<Miembro> ListarMiembros() => _repository.GetAll();
        public Miembro? BuscarPorCedula(string cedula) => _repository.GetByCedula(cedula);
        public void ActualizarTelefono(string cedula, string nuevoTelefono) => _repository.UpdateTelefono(cedula, nuevoTelefono);
        public void EliminarMiembro(string cedula) => _repository.Delete(cedula);
    }
}