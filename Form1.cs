using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace task_final_visual
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        class Student
        {
            public string ID;
            public string Name;
            public string Department;
            public double GPA;
        }
        List<Student> students = new List<Student>();

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
       
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtID.Text = row.Cells[0].Value.ToString();
                txtName.Text = row.Cells[1].Value.ToString();
                txtDept.Text = row.Cells[2].Value.ToString();
                txtGPA.Text = row.Cells[3].Value.ToString();
            
        }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            // 1) Validation
            if (txtID.Text == "" || txtName.Text == "" || txtDept.Text == "" || txtGPA.Text == "")
            {
                MessageBox.Show("All fields are required");
                return;
            }

            // GPA  
            if (!double.TryParse(txtGPA.Text, out double gpa))
            {
                MessageBox.Show("Invalid GPA");
                return;
            }

            // Range
            if (gpa < 0 || gpa > 4)
            {
                MessageBox.Show("GPA must be between 0 and 4");
                return;
            }

            // Duplicate ID
            foreach (var s in students)
            {
                if (s.ID == txtID.Text)
                {
                    MessageBox.Show("Duplicate ID");
                    return;
                }
            }

            // 2) create student
            Student st = new Student();
            st.ID = txtID.Text;
            st.Name = txtName.Text;
            st.Department = txtDept.Text;
            st.GPA = gpa;

            students.Add(st);

            // 3  add to table
            dataGridView1.Rows.Add(st.ID, st.Name, st.Department, st.GPA);

            //  Ubdate  count 
            lblCount.Text = "Total Students: " + students.Count;

            button4_Click(sender, e);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
        
            if (dataGridView1.CurrentRow != null)
            {
                int index = dataGridView1.CurrentRow.Index;

                students.RemoveAt(index);
                dataGridView1.Rows.RemoveAt(index);

                lblCount.Text = "Total Students: " + students.Count;
            
        }


    }

        private void button3_Click(object sender, EventArgs e)
        {
        
            if (dataGridView1.CurrentRow != null)
            {
                int index = dataGridView1.CurrentRow.Index;

                students[index].ID = txtID.Text;
                students[index].Name = txtName.Text;
                students[index].Department = txtDept.Text;
                students[index].GPA = double.Parse(txtGPA.Text);

                dataGridView1.Rows[index].Cells[0].Value = txtID.Text;
                dataGridView1.Rows[index].Cells[1].Value = txtName.Text;
                dataGridView1.Rows[index].Cells[2].Value = txtDept.Text;
                dataGridView1.Rows[index].Cells[3].Value = txtGPA.Text;
            
        
             }
    }

        private void button4_Click(object sender, EventArgs e)
        {
        
            txtID.Clear();
            txtName.Clear();
            txtDept.Clear();
            txtGPA.Clear();
        
    }

        private void button5_Click(object sender, EventArgs e)
        {
      
            students = students.OrderByDescending(s => s.GPA).ToList();

            dataGridView1.Rows.Clear();

            foreach (var s in students)
            {
                dataGridView1.Rows.Add(s.ID, s.Name, s.Department, s.GPA);
            }
        
    }

        private void label5_Click_1(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
