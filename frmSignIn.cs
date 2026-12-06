namespace TSP2025;

public partial class frmSignIn : Form
{
    public frmSignIn()
    {
        InitializeComponent();
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        // Use ACE.OLEDB.12.0 or 16.0 for .accdb (and .mdb) files
        string username = "default";
        string password = "default";
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\path\to\your\database.accdb;";
        string query = $"SELECT 1 FROM Users WHERE Username={username} and Password={password}";

        using (var connection = new OleDbConnection(connectionString))
        {
            using (OleDbCommand command = new OleDbCommand(query, connection))
            {
                // OleDb uses positional '?' placeholders rather than named parameters
                command.Parameters.AddWithValue("?", "Sales");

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

                            Console.WriteLine($"{id}: {firstName} {lastName}");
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
