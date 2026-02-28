using System;
using System.Data;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;

namespace SmartSchoolManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Database.InitializeDatabase();
            LoadStudents();

            // S'assurer que le bouton "calculer moyenne" appelle bien son gestionnaire
            btnAverage.Click += btnAverage_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Valider et insérer l'étudiant avec un type correct pour l'âge
            if (!int.TryParse(txtAge.Text, out var age))
            {
                MessageBox.Show("L'âge est invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO Students(Name, Age, Class) VALUES(@Name,@Age,@Class)";
                using var cmd = new SqliteCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Age", age);
                cmd.Parameters.AddWithValue("@Class", txtClass.Text);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Étudiant ajouté !");
            LoadStudents();
        }

        private void btnAddGrade_Click(object sender, EventArgs e)
        {
            // Cette méthode contient la logique d'ajout de note.
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO Grades(StudentId, Subject, Score) VALUES(@StudentId,@Subject,@Score)";
                using var cmd = new SqliteCommand(query, conn);

                if (!int.TryParse(txtStudentId.Text, out var studentId))
                {
                    MessageBox.Show("Identifiant étudiant invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!double.TryParse(txtScore.Text, out var score))
                {
                    MessageBox.Show("Score invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                cmd.Parameters.AddWithValue("@StudentId", studentId);
                cmd.Parameters.AddWithValue("@Subject", txtSubject.Text);
                cmd.Parameters.AddWithValue("@Score", score);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Note ajoutée !");
        }

        private void btnAverage_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtStudentId.Text, out var studentId))
            {
                MessageBox.Show("Identifiant étudiant invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string query = "SELECT AVG(Score) FROM Grades WHERE StudentId=@StudentId";
                using var cmd = new SqliteCommand(query, conn);
                cmd.Parameters.AddWithValue("@StudentId", studentId);

                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    MessageBox.Show("Aucune note trouvée pour cet étudiant.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    double avg = Convert.ToDouble(result);
                    MessageBox.Show($"Moyenne: {avg:F2}", "Résultat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }


        private void LoadStudents()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string query = @"SELECT 
                            Students.Id,
                            Students.Name AS Nom,
                            Students.Age AS Age,
                            Students.Class AS Classe,
                            COALESCE(Grades.Subject, 'Aucune') AS Matière,
                            ROUND(AVG(Grades.Score), 2) AS Moyenne
                         FROM Students
                         LEFT JOIN Grades ON Students.Id = Grades.StudentId
                         GROUP BY Students.Id, Grades.Subject";

                using var cmd = new SqliteCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                var dt = new DataTable();

                // Ajouter les colonnes manuellement
                dt.Columns.Add("Id");
                dt.Columns.Add("Nom");
                dt.Columns.Add("Age");
                dt.Columns.Add("Classe");
                dt.Columns.Add("Matière");
                dt.Columns.Add("Moyenne");

                // Lire ligne par ligne
                while (reader.Read())
                {
                    dt.Rows.Add(
                        reader["Id"],
                        reader["Nom"],
                        reader["Age"],
                        reader["Classe"],
                        reader["Matière"],
                        reader["Moyenne"] == DBNull.Value ? "Pas de notes" : reader["Moyenne"]
                    );
                }

                dataGridView1.DataSource = dt;
            }
        }
        

        // Le Designer référence btnAddGrade_Click_1 : fournir un forward vers la méthode avec la logique.
        private void btnAddGrade_Click_1(object sender, EventArgs e)
        {
            // Appeler la méthode qui contient la logique d'ajout de note.
            btnAddGrade_Click(sender, e);
        }

        private void btnAverage_Click_1(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            dataGridView1.DataSource = null;
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();
    }
    }
}

