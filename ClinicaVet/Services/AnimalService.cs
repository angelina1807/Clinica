using ClinicaVet.Models;
using ClinicaVet.Repositories;
using System.Collections.Generic;

namespace ClinicaVet.Services
{
    public class AnimalService
    {
        private readonly AnimalRepository _repo = new AnimalRepository();

        public void CadastrarAnimal(string nome, int idDono)
        {
            _repo.Add(new Animal { Nome = nome, IdDono = idDono });
        }

        public Animal? ObterPorId(int id) => _repo.GetById(id);

        public List<Animal> ListarPorDono(int idDono) => _repo.GetByDonoId(idDono);
    }
}
