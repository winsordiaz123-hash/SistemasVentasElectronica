using SistemaVentasElectronica.Data.Repositories;
using SistemaVentasElectronica.Entities.Models;
using System;

namespace SistemaVentasElectronica.Business.Services
{
    public class AutenticacionService : IAutenticacionService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public AutenticacionService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public bool ValidarCredenciales(string nombreUsuario, string contraseña)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(contraseña))
                return false;

            var usuario = _usuarioRepository.ValidateCredentials(nombreUsuario, contraseña);

            if (usuario != null)
            {
                // Registrar el último acceso
                RegistrarAcceso(usuario.IdUsuario);
                return true;
            }

            return false;
        }

        public Usuario? ObtenerUsuario(string nombreUsuario)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                return null;

            return _usuarioRepository.GetByNombreUsuario(nombreUsuario);
        }

        public void RegistrarAcceso(int idUsuario)
        {
            if (idUsuario <= 0)
                throw new ArgumentException("ID de usuario inválido");

            _usuarioRepository.UpdateLastAccess(idUsuario);
        }

        public bool CambiarContrasena(string nombreUsuario, string contraseñaActual, string nuevaContraseña)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                string.IsNullOrWhiteSpace(contraseñaActual) ||
                string.IsNullOrWhiteSpace(nuevaContraseña))
                return false;

            if (nuevaContraseña.Length < 3)
                throw new Exception("La nueva contraseña debe tener al menos 3 caracteres");

            // Validar credenciales actuales
            var valido = ValidarCredenciales(nombreUsuario, contraseñaActual);
            if (!valido)
                return false;

            // Aquí se actualizaría la contraseña en la base de datos
            // Por simplicidad, no implementamos el UPDATE en el repositorio
            // En producción, usar hash de contraseñas (BCrypt, SHA256, etc.)
            return true;
        }

        public bool UsuarioActivo(string nombreUsuario)
        {
            var usuario = ObtenerUsuario(nombreUsuario);
            return usuario != null && usuario.Activo;
        }
    }
}