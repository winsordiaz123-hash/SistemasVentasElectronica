using SistemaVentasElectronica.Data.Repositories;
using SistemaVentasElectronica.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaVentasElectronica.Business.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public IEnumerable<Cliente> GetAll()
        {
            return _clienteRepository.GetAll();
        }

        public Cliente? GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID de cliente inválido");

            return _clienteRepository.GetById(id);
        }

        public Cliente? GetByDocumento(string documento)
        {
            if (string.IsNullOrWhiteSpace(documento))
                return null;

            return _clienteRepository.GetByDocumento(documento);
        }

        public void Add(Cliente cliente)
        {
            if (cliente == null)
                throw new ArgumentNullException(nameof(cliente));

            if (string.IsNullOrWhiteSpace(cliente.Nombre))
                throw new Exception("El nombre del cliente es obligatorio");

            if (string.IsNullOrWhiteSpace(cliente.Apellido))
                throw new Exception("El apellido del cliente es obligatorio");

            if (string.IsNullOrWhiteSpace(cliente.Documento))
                throw new Exception("El documento del cliente es obligatorio");

            // Verificar si ya existe un cliente con el mismo documento
            var existente = _clienteRepository.GetByDocumento(cliente.Documento);
            if (existente != null)
                throw new Exception($"Ya existe un cliente con el documento {cliente.Documento}");

            _clienteRepository.Add(cliente);
        }

        public void Update(Cliente cliente)
        {
            if (cliente == null)
                throw new ArgumentNullException(nameof(cliente));

            if (cliente.IdCliente <= 0)
                throw new Exception("ID de cliente inválido");

            var existente = _clienteRepository.GetById(cliente.IdCliente);
            if (existente == null)
                throw new Exception("El cliente no existe");

            _clienteRepository.Update(cliente);
        }

        public void Delete(int id)
        {
            if (id <= 0)
                throw new Exception("ID de cliente inválido");

            var cliente = _clienteRepository.GetById(id);
            if (cliente == null)
                throw new Exception("El cliente no existe");

            _clienteRepository.Delete(id);
        }

        public IEnumerable<Cliente> SearchByName(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return GetAll();

            return _clienteRepository.SearchByName(nombre);
        }

        public Cliente GetClienteGeneral()
        {
            // El cliente general tiene documento "00000000"
            var clienteGeneral = _clienteRepository.GetByDocumento("00000000");
            if (clienteGeneral == null)
                throw new Exception("No se encontró el cliente general. Verifique los datos iniciales.");

            return clienteGeneral;
        }
    }
}