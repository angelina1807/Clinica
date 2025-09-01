using ClinicaVet.Models;
using ClinicaVet.Repositories;
using System.Collections.Generic;

namespace ClinicaVet.Services
{
    public class DonoService
    {
        private readonly DonoRepository _repo = new DonoRepository();

        public void CadastrarDono(string nome, string telefone)
        {
            _repo.Add(new Dono { Nome = nome, Telefone = telefone });
        }

        public List<Dono> ListarDonos() => _repo.GetAll();

        public Dono? ObterPorId(int id) => _repo.GetById(id);
    }
}
