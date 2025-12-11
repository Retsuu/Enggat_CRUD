using Enggat_Crud.Model;
using Enggat_Crud.Repository;

namespace Enggat_Crud
{
    public partial class Form1 : Form
    {
        StudentRepository repo = new StudentRepository();
        int selectedId = 0;
        public Form1()
        {
            InitializeComponent();
            LoadData();
        }

        void LoadData()
        {
            dataGridView1.DataSource = repo.GetAll();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Student s = new Student()
            {
                Name = txtName.Text,
                Program = cmbProgram.Text,
                YearLevel = cmbYear.Text,
                DateLogin = dtpDate.Value
            };

            if (repo.Add(s))
            {
                MessageBox.Show("Added!");
                LoadData();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (repo.Delete(selectedId))
            {
                MessageBox.Show("Deleted!");
                LoadData();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Student s = new Student()
            {
                Id = selectedId,
                Name = txtName.Text,
                Program = cmbProgram.Text,
                YearLevel = cmbYear.Text,
                DateLogin = dtpDate.Value
            };

            if (repo.Update(s))
            {
                MessageBox.Show("Updated!");
                LoadData();
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedId = Convert.ToInt32(row.Cells["id"].Value);
                txtID.Text = row.Cells["id"].Value.ToString();
                txtName.Text = row.Cells["name"].Value.ToString();
                cmbProgram.Text = row.Cells["program"].Value.ToString();
                cmbYear.Text = row.Cells["year_level"].Value.ToString();
                dtpDate.Value = Convert.ToDateTime(row.Cells["date_login"].Value);
            }
        }
    }
}
