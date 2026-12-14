using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FrontEnd
{
    public partial class Form1 : Form
    {
        ContactService service = new ContactService();
        private void LoadContacts()
        {
            dataGridView1.Rows.Clear();//مشان مايكرر لي العرض تحت بعضه

            List<Contact> contacts = service.GetAll();

            for (int i = 0; i < contacts.Count; i++)
            {
                dataGridView1.Rows.Add(contacts[i].Id, contacts[i].FirstName, contacts[i].LastName, contacts[i].Number);
            }
        }

        public Form1()
        {
            InitializeComponent();
            LoadContacts();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Contact contact = new Contact();

            contact.FirstName = textBox1.Text;
            contact.LastName = textBox2.Text;
            contact.Number = textBox3.Text;

            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Please fill in the required fields.");
                return;
            }
            if (!service.Add(contact))
            {
                MessageBox.Show("Invalid phone number or contact data.");
                return;
            }
            textBox1.Clear();//إذا نجحت الإضافة، نفرّغ الحقول ونحدّث الجدول.
            textBox2.Clear();
            textBox3.Clear();
            LoadContacts();
            textBox1.Focus();

            MessageBox.Show("Contact added successfully =)");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)//معناها: لما المستخدم يضغط على صف داخل الجدول، تنفّذ هذه الدالة.
        {
            //- e.RowIndex يعطينا رقم الصف الذي ضغط عليه المستخدم.
            //-أول صف رقمه 0، والثاني 1، وهكذا.
            //- إذا كانت قيمته أقل من صفر، يعني الضغط لم يكن على صف بيانات، فنوقف الدالة باستخدام return.

            if (e.RowIndex < 0)
                return;

            textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value?.ToString() ?? "";//لنجيب البيانات
            textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value?.ToString() ?? "";
            textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value?.ToString() ?? "";
            dataGridView1.Tag = dataGridView1.Rows[e.RowIndex].Cells[0].Value;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Tag == null)//Tag خاصية موجودة ببعض عناصر Windows Forms، بتسمح لنا نخزّن فيها معلومة إضافية.
            {
                MessageBox.Show("Please select a contact first");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.Tag);

            Contact contact = new Contact();
            contact.Id = id;
            contact.FirstName = textBox1.Text;
            contact.LastName = textBox2.Text;
            contact.Number = textBox3.Text;

            if (service.Update(contact))
            {
                MessageBox.Show("Contact updated successfully =)");

                LoadContacts();

                dataGridView1.Tag = null;

                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
            }
            else
            {
                MessageBox.Show("Update failed. Please check the entered data !");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Tag == null)
            {
                MessageBox.Show("Please select a contact first >.<'");
                return;

            }
            if (MessageBox.Show("Are you sure?", "Delete", MessageBoxButtons.YesNo) == DialogResult.No)
                return;
            Contact contact = new Contact();
            contact.Id = Convert.ToInt32(dataGridView1.Tag);
            if (service.Delete(contact))
            {
                LoadContacts();
                dataGridView1.Tag = null;

                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();

                MessageBox.Show("Contact deleted successfully =)");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string searchText = textBox4.Text;
            List<Contact> contacts = service.Search(searchText);
            dataGridView1.Rows.Clear();
            dataGridView1.Tag = null;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            for (int i = 0; i < contacts.Count; i++)
            {
                dataGridView1.Rows.Add(contacts[i].Id, contacts[i].FirstName, contacts[i].LastName, contacts[i].Number);
            }
            if (contacts.Count == 0)
                MessageBox.Show("No search results found =(");
        }
        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                LoadContacts();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

