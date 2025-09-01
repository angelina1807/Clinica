using ClinicaVet.Models;
using ClinicaVet.Repositories;
using System;
using System.Collections.Generic;

namespace ClinicaVet.Services
{
    public class ConsultaService
    {
        private readonly ConsultaRepository _repo = new ConsultaRepository();
        private readonly AnimalRepository _animalRepo = new AnimalRepository();

        public void MarcarConsulta(int idAnimal, DateTime data, string descricao)
        {
            var animal = _animalRepo.GetById(idAnimal);
            if (animal == null) throw new Exception("Animal não encontrado.");
            _repo.Add(new Consulta { IdAnimal = idAnimal, Data = data, Descricao = descricao });
        }

        public List<Consulta> ListarPorAnimal(int idAnimal) => _repo.GetByAnimalId(idAnimal);
    }
}
