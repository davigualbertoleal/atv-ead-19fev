using MySqlConnector; // MySqlData estava dando problemas.

// Dados da conexão
string strConexao = "Server=127.0.0.10;Port=3306;Database=laboratorio;Uid=root;Pwd=;SslMode=none;";

using (MySqlConnection conexao = new MySqlConnection(strConexao))
{
    try
    {
        conexao.Open();
        Console.WriteLine("Conectado com sucesso ao servidor!");

        // cadastro de dados
        Console.WriteLine("\n--- Cadastro de Aluno ---");
        Console.Write("Nome: ");
        string nome = Console.ReadLine();
        Console.Write("RA: ");
        string matricula = Console.ReadLine();
        Console.Write("Curso: ");
        string turma = Console.ReadLine();

        string sqlInsert = "INSERT INTO alunos (nome, matricula, turma) VALUES (@nome, @mat, @turma)";
        using (MySqlCommand cmdInsert = new MySqlCommand(sqlInsert, conexao))
        {
            cmdInsert.Parameters.AddWithValue("@nome", nome);
            cmdInsert.Parameters.AddWithValue("@mat", matricula);
            cmdInsert.Parameters.AddWithValue("@turma", turma);
            cmdInsert.ExecuteNonQuery();
            Console.WriteLine("Aluno cadastrado com sucesso!");
        }

        // consulta
        Console.WriteLine("\n--- Lista de Alunos Cadastrados ---");
        string sqlSelect = "SELECT * FROM alunos";
        using (MySqlCommand cmdSelect = new MySqlCommand(sqlSelect, conexao))
        {
            using (MySqlDataReader reader = cmdSelect.ExecuteReader())
            {
                while (reader.Read())
                {
                    // mostrando dados na tela
                    Console.WriteLine($"ID: {reader["id"]} | Nome: {reader["nome"]} | RA: {reader["matricula"]} | Curso: {reader["turma"]}");
                }
            }
        }
    }
    catch (Exception erro)
    {
        Console.WriteLine("ERRO DE CONEXAO OU SQL:");
        Console.WriteLine(erro.Message);
    }
}