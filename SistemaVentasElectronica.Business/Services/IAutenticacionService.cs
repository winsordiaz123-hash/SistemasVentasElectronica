using SistemaVentasElectronica.Entities.Models;

namespace SistemaVentasElectronica.Business.Services
{
    public interface IAutenticacionService
    {
        // Validar credenciales de usuario
        bool ValidarCredenciales(string nombreUsuario, string contraseña);

        // Obtener usuario por nombre
        Usuario? ObtenerUsuario(string nombreUsuario);

        // Registrar último acceso
        void RegistrarAcceso(int idUsuario);

        // Cambiar contraseña
        bool CambiarContrasena(string nombreUsuario, string contraseñaActual, string nuevaContraseña);

        // Verificar si el usuario está activo
        bool UsuarioActivo(string nombreUsuario);
    }
}