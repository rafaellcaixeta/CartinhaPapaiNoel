using System.Data.SqlClient;
using System.Text;
using Microsoft.Extensions.Configuration;
using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces;

namespace Projeto.Data.Repositorios
{
    public class CartinhaRepository : ICartinhaRepository
    {
        private readonly string _connectionString;

        public CartinhaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }



        public void Adicionar(Cartinha cartinha)
        {
            var sql = @"INSERT INTO Cartinhas (NomeDaCrianca, IdadeDaCrianca, TextoCarta, Rua, Numero, Bairro, Cidade, Estado, CEP)
                        VALUES (@NomeDaCrianca, @IdadeDaCrianca, @TextoCarta, @Rua, @Numero, @Bairro, @Cidade, @Estado, @CEP)";

            using (var connection = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@NomeDaCrianca", cartinha.NomeDaCrianca);
                cmd.Parameters.AddWithValue("@IdadeDaCrianca", cartinha.IdadeDaCrianca);
                cmd.Parameters.AddWithValue("@TextoCarta", cartinha.TextoCarta);
                cmd.Parameters.AddWithValue("@Rua", cartinha.Rua);
                cmd.Parameters.AddWithValue("@Numero", cartinha.Numero);
                cmd.Parameters.AddWithValue("@Bairro", cartinha.Bairro);
                cmd.Parameters.AddWithValue("@Cidade", cartinha.Cidade);
                cmd.Parameters.AddWithValue("@Estado", cartinha.Estado);
                cmd.Parameters.AddWithValue("@CEP", cartinha.CEP);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Cartinha ObterPorId(int IdCartinha)
        {
            var sql = "SELECT IdCartinha, NomeDaCrianca, IdadeDaCrianca, TextoCarta, Rua, Numero, Bairro, Cidade, Estado, CEP";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@IdCartinha", IdCartinha);
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Cartinha
                            (
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetInt32(2),
                                reader.GetString(3),
                                reader.GetString(4),
                                reader.GetInt32(5),
                                reader.GetString(6),
                                reader.GetString(7),
                                reader.GetString(8),
                                reader.GetString(9)
                            );
                    }
                    return null;
                }
            }
        }

        public List<Cartinha> ObterTodos()
        {
            var lista = new List<Cartinha>();

            var sql = "SELECT IdCartinha, NomeDaCrianca, IdadeDaCrianca, TextoCarta, Rua, Numero, Bairro, Cidade, Estado, CEP FROM Cartinhas";
                      
            using (var conn = new SqlConnection(_connectionString))

            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var produto = new Cartinha
                             (
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetInt32(2),
                                reader.GetString(3),
                                reader.GetString(4),
                                reader.GetInt32(5),
                                reader.GetString(6),
                                reader.GetString(7),
                                reader.GetString(8),
                                reader.GetString(9)
                            );
                        lista.Add(produto);
                    }
                }

            }
            return lista;
        }
    }
}
