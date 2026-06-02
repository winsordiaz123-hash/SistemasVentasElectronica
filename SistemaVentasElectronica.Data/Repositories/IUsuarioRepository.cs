using SistemaVentasElectronica.Entities.Models;
using System.Collections.Generic;

namespace SistemaVentasElectronica.Data.Repositories
{
    public interface IUsuarioRepository
    {
        Usuario? GetByNombreUsuario(string nombreUsuario);
        Usuario? ValidateCredentials(string nombreUsuario, string contraseña);
        void UpdateLastAccess(int idUsuario);
        IEnumerable<Usuario> GetAll();
    }
}