using SistemaVentasElectronica.Data.Repositories;
using SistemaVentasElectronica.Entities.Models;
using System.Collections.Generic;

namespace SistemaVentasElectronica.Business.Services
{
    public class CategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public IEnumerable<Categoria> GetAll()
        {
            return _categoriaRepository.GetAll();
        }

        public Categoria? GetById(int id)
        {
            return _categoriaRepository.GetById(id);
        }
    }
}