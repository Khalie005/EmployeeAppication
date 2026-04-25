using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeDatabase; 


namespace EmployeeAppication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            DGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGV.AlternatingRowsDefaultCellStyle.BackColor = Color.Tan;
            DGV.DefaultCellStyle.ForeColor = Color.Black;
        }


        private void btnSubmit_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee(txtEmployeeID.Text, txtFirstName.Text, txtLastName.Text, txtPosition.Text);

            DGV.Rows.Add(emp.Id, emp.Firstname, emp.Lastname, emp.getPosition);

            txtEmployeeID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPosition.Clear();
        }

        private void DGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
