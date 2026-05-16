using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Practice;

namespace Practice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public void RefreshData()
        {
            UserController  useCon = new UserController();
            dataGridView1.DataSource = useCon.LoadData();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UserController userController = new UserController();
            dataGridView1.DataSource = userController.LoadData();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtUsername.Text;
            string password = txtPassword.Text;

            UserController useCon = new UserController();
            useCon.AddUser(name, password);
            RefreshData();
        }
    }
}
