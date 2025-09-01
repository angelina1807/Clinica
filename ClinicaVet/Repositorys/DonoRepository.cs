using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using ClinicaVet.Data;
using ClinicaVet.Models;

namespace ClinicaVet.Repositories
{
    public class DonoRepository
    {
        public void Add(Dono dono)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                using var cmd = new SqlCommand("INSERT INTO Donos (Nome, Telefone) VALUES (@nome, @telefone)", conn);
                cmd.Parameters.AddWithValue("@nome", dono.Nome);
                cmd.Parameters.AddWithValue("@telefone", dono.Telefone);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Dono> GetAll()
        {
            var lista = new List<Dono>();
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                using var cmd = new SqlCommand("SELECT * FROM Donos", conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Dono
                    {
                        Id = (int)reader["Id"],
                        Nome = reader["Nome"].ToString()!,
                        Telefone = reader["Telefone"].ToString()!
                    });
                }
            }
            return lista;
        }

        public Dono? GetById(int id)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                using var cmd = new SqlCommand("SELECT * FROM Donos WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Dono
                    {
                        Id = (int)reader["Id"],
                        Nome = reader["Nome"].ToString()!,
                        Telefone = reader["Telefone"].ToString()!
                    };
                }
            }
            return null;
        }
    }
}
