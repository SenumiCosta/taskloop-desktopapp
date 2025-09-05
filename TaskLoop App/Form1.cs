using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TaskLoop_App
{
    public partial class Todolist : Form
    {
        public Todolist()
        {
            InitializeComponent();
        }
        DataTable todolist = new DataTable();
        bool isEditing = false;
        private void Todolist_Load(object sender, EventArgs e)
        {
            todolist.Columns.Add("Title");
            todolist.Columns.Add("Description");

            TododataGridView.DataSource = todolist;

        }

        private void newtaskbutton_Click(object sender, EventArgs e)
        {
            textboxtitle.Text = "";
            textBoxdescription.Text = "";
        }

        private void deletebutton_Click(object sender, EventArgs e)
        {
            try
            {
                todolist.Rows[TododataGridView.CurrentCell.RowIndex].Delete();


            }
            catch (Exception ex)
            {
                Console.WriteLine("Error:" + ex);
            }

        }

        private void editbutton_Click(object sender, EventArgs e)
        {
            isEditing = true;
            textboxtitle.Text = todolist.Rows[TododataGridView.CurrentCell.RowIndex].ItemArray[0].ToString();
            textBoxdescription.Text = todolist.Rows[TododataGridView.CurrentCell.RowIndex].ItemArray[1].ToString();

        }

        private void savebutton_Click(object sender, EventArgs e)
        {
            if (isEditing)
            {
                todolist.Rows[TododataGridView.CurrentCell.RowIndex]["Title"] = textboxtitle.Text;
                todolist.Rows[TododataGridView.CurrentCell.RowIndex]["Description"] = textBoxdescription.Text;

            }
            else
            {
                todolist.Rows.Add(textboxtitle.Text, textBoxdescription.Text);
            }
            textboxtitle.Text = "";
            textBoxdescription.Text = "";
            isEditing = false;

        }
    }
}



