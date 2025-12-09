using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace WindowsFormsApp3
{
    public partial class Form7 : Form
    {
        private object f;

        public Form7()
        {
            InitializeComponent();
        }

        private void Form7_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            label7.Text = "Вы успешно записаны!";
            string FIO, Number, Date, Time, Entry;
            FIO = textBox2.Text;
            Number = textBox3.Text;
            Date = textBox4.Text;
            Time = textBox8.Text;
            Entry = textBox7.Text;

            string connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source= D:\\WindowsFormsApp3\\Database11.accdb";
            OleDbConnection dbConnection = new OleDbConnection(connectionString);

            dbConnection.Open();
            string query = "INSERT INTO DataBase VALUES ('" + FIO + "','" + Number + "', '" + Date + "', '" + Time + "', '" + Entry + "')";
            OleDbCommand dbCommand = new OleDbCommand(query, dbConnection);

            if (dbCommand.ExecuteNonQuery() != 1)
            {
                MessageBox.Show("Ошибка выполнения запроса", "Внимание!");
            }
            else
                MessageBox.Show("Данные добавлены", "Внимание!");
            dbConnection.Close();

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
