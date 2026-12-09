
using MySql.Data.MySqlClient;
using System.Data;

namespace GTA6Spelers
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection();
            conn.ConnectionString = "sever=rootuser; id=; database=gta6";

            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = conn;
            cmd.CommandText = " SELECT idSpeler, Gamertag, Voornaam, Achternaam FROM Speler ORDER BY Gamertag";


            DataTable dt;

            MySqlDataAdapter da;

            da.Fill(dt);
        }

        private void lstSpelers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
