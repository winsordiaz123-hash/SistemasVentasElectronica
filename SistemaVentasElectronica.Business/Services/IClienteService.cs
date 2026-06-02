using SistemaVentasElectronica.Entities.Models;
using System.Collections.Generic;

namespace SistemaVentasElectronica.Business.Services
{
    public interface IClienteService
    {
        IEnumerable<Cliente> GetAll();
        Cliente? GetById(int id);
        Cliente? GetByDocumento(string documento);
        void Add(Cliente cliente);
        void Update(Cliente cliente);
        void Delete(int id);
        IEnumerable<Cliente> SearchByName(string nombre);
        Cliente GetClienteGeneral(); // Cliente por defecto para ventas rápidas
    }
}