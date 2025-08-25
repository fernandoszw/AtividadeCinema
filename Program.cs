using System;
using System.Data.SqlClient;

namespace CinemaCRUD
{
    class Program
    {
        static string connectionString = @"Server=localhost\SQLEXPRESS;Database=CinemaDB;Trusted_Connection=True;";

        static void Main(string[] args)
        {
            int opcao;
            do
            {
                Console.WriteLine("=== SISTEMA DE GERENCIAMENTO DE CINEMA ===");
                Console.WriteLine("1 - Cadastrar Filme");
                Console.WriteLine("2 - Listar Filmes");
                Console.WriteLine("3 - Cadastrar Sessão");
                Console.WriteLine("4 - Listar Sessões de um Filme");
                Console.WriteLine("5 - Atualizar Filme");
                Console.WriteLine("6 - Atualizar Sessão");
                Console.WriteLine("7 - Excluir Filme (com sessões)");
                Console.WriteLine("8 - Excluir Sessão");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1: CadastrarFilme(); break;
                    case 2: ListarFilmes(); break;
                    case 3: CadastrarSessao(); break;
                    case 4: ListarSessoes(); break;
                    case 5: AtualizarFilme(); break;
                    case 6: AtualizarSessao(); break;
                    case 7: ExcluirFilme(); break;
                    case 8: ExcluirSessao(); break;
                    case 0: Console.WriteLine("Saindo..."); break;
                    default: Console.WriteLine("Opção inválida!"); break;
                }

            } while (opcao != 0);
        }

        static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        static void CadastrarFilme()
        {
            Console.Write("Título: ");
            string titulo = Console.ReadLine();
            Console.Write("Gênero: ");
            string genero = Console.ReadLine();
            Console.Write("Ano: ");
            int ano = int.Parse(Console.ReadLine());

            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Filmes (Titulo, Genero, Ano) VALUES (@titulo, @genero, @ano)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@titulo", titulo);
                    cmd.Parameters.AddWithValue("@genero", genero);
                    cmd.Parameters.AddWithValue("@ano", ano);
                    cmd.ExecuteNonQuery();
                }
            }
            Console.WriteLine("Filme cadastrado com sucesso!\n");
        }

        static void ListarFilmes()
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT IdFilme, Titulo, Genero, Ano FROM Filmes";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("\n--- Filmes ---");
                    while (reader.Read())
                    {
                        Console.WriteLine($"ID: {reader["IdFilme"]} | {reader["Titulo"]} | {reader["Genero"]} | {reader["Ano"]}");
                    }
                    Console.WriteLine();
                }
            }
        }

        static void CadastrarSessao()
        {
            ListarFilmes();
            Console.Write("Id do Filme: ");
            int idFilme = int.Parse(Console.ReadLine());
            Console.Write("Data da Sessão (YYYY-MM-DD): ");
            DateTime data = DateTime.Parse(Console.ReadLine());
            Console.Write("Hora da Sessão (HH:MM): ");
            TimeSpan hora = TimeSpan.Parse(Console.ReadLine());

            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Sessoes (IdFilme, DataFilme, Hora) VALUES (@idFilme, @data, @hora)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idFilme", idFilme);
                    cmd.Parameters.AddWithValue("@data", data);
                    cmd.Parameters.AddWithValue("@hora", hora);
                    cmd.ExecuteNonQuery();
                }
            }
            Console.WriteLine("Sessão cadastrada com sucesso!\n");
        }

        static void ListarSessoes()
        {
            ListarFilmes();
            Console.Write("Id do Filme para listar sessões: ");
            int idFilme = int.Parse(Console.ReadLine());

            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT IdSessao, DataFilme, Hora FROM Sessoes WHERE IdFilme = @idFilme ORDER BY DataFilme, Hora";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idFilme", idFilme);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine("\n--- Sessões ---");
                        while (reader.Read())
                        {
                            Console.WriteLine($"ID Sessão: {reader["IdSessao"]} | Data: {((DateTime)reader["DataFilme"]).ToString("yyyy-MM-dd")} | Hora: {reader["Hora"]}");
                        }
                        Console.WriteLine();
                    }
                }
            }
        }

        static void AtualizarFilme()
        {
            ListarFilmes();
            Console.Write("Id do Filme para atualizar: ");
            int idFilme = int.Parse(Console.ReadLine());
            Console.Write("Novo Título: ");
            string titulo = Console.ReadLine();
            Console.Write("Novo Gênero: ");
            string genero = Console.ReadLine();
            Console.Write("Novo Ano: ");
            int ano = int.Parse(Console.ReadLine());

            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Filmes SET Titulo=@titulo, Genero=@genero, Ano=@ano WHERE IdFilme=@idFilme";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@titulo", titulo);
                    cmd.Parameters.AddWithValue("@genero", genero);
                    cmd.Parameters.AddWithValue("@ano", ano);
                    cmd.Parameters.AddWithValue("@idFilme", idFilme);
                    cmd.ExecuteNonQuery();
                }
            }
            Console.WriteLine("Filme atualizado!\n");
        }

        static void AtualizarSessao()
        {
            ListarSessoes();
            Console.Write("Id da Sessão para atualizar: ");
            int idSessao = int.Parse(Console.ReadLine());
            Console.Write("Nova Data (YYYY-MM-DD): ");
            DateTime data = DateTime.Parse(Console.ReadLine());
            Console.Write("Nova Hora (HH:MM): ");
            TimeSpan hora = TimeSpan.Parse(Console.ReadLine());

            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Sessoes SET DataFilme=@data, Hora=@hora WHERE IdSessao=@idSessao";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@data", data);
                    cmd.Parameters.AddWithValue("@hora", hora);
                    cmd.Parameters.AddWithValue("@idSessao", idSessao);
                    cmd.ExecuteNonQuery();
                }
            }
            Console.WriteLine("Sessão atualizada!\n");
        }

        static void ExcluirFilme()
        {
            ListarFilmes();
            Console.Write("Id do Filme para excluir: ");
            int idFilme = int.Parse(Console.ReadLine());

            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                // Deleta sessões do filme
                string sqlSessoes = "DELETE FROM Sessoes WHERE IdFilme=@idFilme";
                using (SqlCommand cmd = new SqlCommand(sqlSessoes, conn))
                {
                    cmd.Parameters.AddWithValue("@idFilme", idFilme);
                    cmd.ExecuteNonQuery();
                }

                // Deleta o filme
                string sqlFilme = "DELETE FROM Filmes WHERE IdFilme=@idFilme";
                using (SqlCommand cmd = new SqlCommand(sqlFilme, conn))
                {
                    cmd.Parameters.AddWithValue("@idFilme", idFilme);
                    cmd.ExecuteNonQuery();
                }
            }
            Console.WriteLine("Filme e suas sessões excluídos!\n");
        }

        static void ExcluirSessao()
        {
            ListarSessoes();
            Console.Write("Id da Sessão para excluir: ");
            int idSessao = int.Parse(Console.ReadLine());

            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM Sessoes WHERE IdSessao=@idSessao";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idSessao", idSessao);
                    cmd.ExecuteNonQuery();
                }
            }
            Console.WriteLine("Sessão excluída!\n");
        }
    }
}
