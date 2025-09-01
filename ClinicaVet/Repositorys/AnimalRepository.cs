using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using ClinicaVet.Data;
using ClinicaVet.Models;

namespace ClinicaVet.Repositories
{
    public class AnimalRepository
    {
        public void Add(Animal animal)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                using var cmd = new SqlCommand("INSERT INTO Animais (Nome, IdDono) VALUES (@nome, @idDono)", conn);
                cmd.Parameters.AddWithValue("@nome", animal.Nome);
                cmd.Parameters.AddWithValue("@idDono", animal.IdDono);
                cmd.ExecuteNonQuery();
            }
        }

        public Animal? GetById(int id)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                using var cmd = new SqlCommand("SELECT * FROM Animais WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Animal
                    {
                        Id = (int)reader["Id"],
                        Nome = reader["Nome"].ToString()!,
                        IdDono = (int)reader["IdDono"]
                    };
                }
            }
            return null;
        }

        public List<Animal> GetByDonoId(int idDono)
        {
            var lista = new List<Animal>();
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                using var cmd = new SqlCommand("SELECT * FROM Animais WHERE IdDono=@idDono", conn);
                cmd.Parameters.AddWithValue("@idDono", idDono);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Animal
                    {
                        Id = (int)reader["Id"],
                        Nome = reader["Nome"].ToString()!,
                        IdDono = (int)reader["IdDono"]
                    });
                }
            }
            return lista;
        }
    }
}
