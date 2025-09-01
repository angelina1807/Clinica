using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using ClinicaVet.Data;
using ClinicaVet.Models;

namespace ClinicaVet.Repositories
{
    public class ConsultaRepository
    {
        public void Add(Consulta consulta)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                using var cmd = new SqlCommand("INSERT INTO Consultas (IdAnimal, Data, Descricao) VALUES (@idAnimal, @data, @descricao)", conn);
                cmd.Parameters.AddWithValue("@idAnimal", consulta.IdAnimal);
                cmd.Parameters.AddWithValue("@data", consulta.Data);
                cmd.Parameters.AddWithValue("@descricao", consulta.Descricao ?? "");
                cmd.ExecuteNonQuery();
            }
        }

        public List<Consulta> GetByAnimalId(int idAnimal)
        {
            var lista = new List<Consulta>();
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                using var cmd = new SqlCommand("SELECT * FROM Consultas WHERE IdAnimal=@idAnimal", conn);
                cmd.Parameters.AddWithValue("@idAnimal", idAnimal);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Consulta
                    {
                        Id = (int)reader["Id"],
                        IdAnimal = (int)reader["IdAnimal"],
                        Data = (DateTime)reader["Data"],
                        Descricao = reader["Descricao"].ToString()
                    });
                }
            }
            return lista;
        }
    }
}
