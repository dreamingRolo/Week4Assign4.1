using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Week4Assign4._1
{
    public partial class Form1 : Form
    {
        private Dictionary<string, Person> phoneBook = new Dictionary<string, Person>();
        public Form1()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;

            phoneBook["Alice Smith"] = new Person
            {
                FirstName = "Alice",
                LastName = "Smith",
                MobilePhone = "555-1111",
                WorkPhone = "555-2222",
                Address = "456 Oak Ave"
            };

            phoneBook["Bob Johnson"] = new Person
            {
                FirstName = "Bob",
                LastName = "Johnson",
                MobilePhone = "555-3333",
                WorkPhone = "555-4444",
                Address = "789 Pine Rd"
            };

            RefreshGrid();
            ClearInputs();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearInputs();
            dataGridView1.ClearSelection();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string first = txtFirstName.Text.Trim();
            string last = txtLastName.Text.Trim();
            if (string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last))
            {
                MessageBox.Show("Please enter both first and last name.");
                return;
            }

            var person = new Person
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                MobilePhone = txtMobile.Text.Trim(),
                WorkPhone = txtWork.Text.Trim(),
                Address = txtAddress.Text.Trim()
            };

            string key = person.FullName;

            // If person already exists, update them
            if (phoneBook.ContainsKey(key))
            {
                phoneBook[key] = person;
                MessageBox.Show("Record updated successfully.");
            }
            else
            {
                phoneBook[key] = person;
                MessageBox.Show("Record added successfully.");
            }

            RefreshGrid();
            ClearInputs();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string fullName = dataGridView1.CurrentRow.Cells["FullName"].Value.ToString();

                var confirm = MessageBox.Show(
                    $"Are you sure you want to delete {fullName}?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo);

                if (confirm == DialogResult.Yes && phoneBook.ContainsKey(fullName))
                {
                    phoneBook.Remove(fullName);
                    RefreshGrid();
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchKey = txtSearch.Text.Trim();

            if (phoneBook.TryGetValue(searchKey, out Person person))
            {
                MessageBox.Show(
                    $"Name: {person.FullName}\n" +
                    $"Mobile: {person.MobilePhone}\n" +
                    $"Work: {person.WorkPhone}\n" +
                    $"Address: {person.Address}",
                    "Search Result");
            }
            else
            {
                MessageBox.Show("Person not found.");
            }
        }

        private void RefreshGrid()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = phoneBook.Values.ToList();
            // Prevent auto-filling inputs on load
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;

            // Keep inputs blank
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtMobile.Clear();
            txtWork.Clear();
            txtAddress.Clear();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || !dataGridView1.CurrentRow.Selected)
                return;

            var person = dataGridView1.CurrentRow.DataBoundItem as Person;
            if (person == null) return;

            txtFirstName.Text = person.FirstName;
            txtLastName.Text = person.LastName;
            txtMobile.Text = person.MobilePhone;
            txtWork.Text = person.WorkPhone;
            txtAddress.Text = person.Address;
        }
    }


}
    

public class Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string MobilePhone { get; set; }
    public string WorkPhone { get; set; }
    public string Address { get; set; }

    public string FullName
    {
        get
        {
            return FirstName + " " + LastName;
        }
    }
   
}