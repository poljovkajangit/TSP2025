using System.Data.OleDb;
using System.Diagnostics;

namespace TSP2025;

public partial class frmSignIn : Form
{
    public frmSignIn()
    {
        InitializeComponent();
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        string username = "default";
        string password = "default";
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Jan\toplana2027.accdb;";
        //string query = $"SELECT 1 FROM Users WHERE Username={username} and Password={password}";
        string query = $"SELECT * FROM Users;";

        using (var connection = new OleDbConnection(connectionString))
        {
            using (OleDbCommand command = new OleDbCommand(query, connection))
            {
                // OleDb uses positional '?' placeholders rather than named parameters
                //command.Parameters.AddWithValue("?", "Sales");

                try
                {
                    connection.Open();
                    using (OleDbDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32(0);
                            string firstName = reader["FirstName"].ToString();
                            string lastName = reader["LastName"].ToString();

                            Debug.Write($"{id}: {firstName} {lastName}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}
