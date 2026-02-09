using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using CsvHelper;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace beolvas123
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
    }
    public partial class Form1 : Form
    {
        string connect = "server=localhost;database=diaktarolas;user=root;password=;";

        public Form1()
        {
            InitializeComponent();
        }
        public List<Student> ReadCsv(string filepath)
        {
            var reader = new StreamReader(filepath);
            var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            return csv.GetRecords<Student>().ToList();
        }

        // Adatok mentése MySQL-be
        public void Mentes(List<Student> students)
        {
            var conn = new MySqlConnection(connect);
            conn.Open();

            foreach (var s in students)
            {
                var cmd = new MySqlCommand(
                    @"INSERT INTO Students (Id, Name, Email, Age) VALUES (@Id,@Name,@Email,@Age)
                      ON DUPLICATE KEY UPDATE Name=@Name, Email=@Email, Age=@Age",
                    conn);

                cmd.Parameters.AddWithValue("@Id", s.Id);
                cmd.Parameters.AddWithValue("@Name", s.Name);
                cmd.Parameters.AddWithValue("@Email", s.Email);
                cmd.Parameters.AddWithValue("@Age", s.Age);

                cmd.ExecuteNonQuery();
            }
        }
        public DataTable Betolt()
        {
            var conn = new MySqlConnection(connect);
            conn.Open();

            var adapter = new MySqlDataAdapter("SELECT * FROM Students", conn);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = Betolt();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "CSV files (*.csv)|*.csv";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var students = ReadCsv(ofd.FileName);
                    Mentes(students);
                    dataGridView1.DataSource = Betolt();
                    MessageBox.Show("CSV importálva");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hiba beolvasáskor: " + ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                Student s = new Student()
                {
                    Id = int.Parse(txtId.Text),
                    Name = txtName.Text,
                    Email = txtEmail.Text,
                    Age = int.Parse(txtAge.Text)
                };

                Mentes(new List<Student> { s });
                dataGridView1.DataSource = Betolt();
                MessageBox.Show("Diák mentve");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba: " + ex.Message);
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
                
        }
    }
}
