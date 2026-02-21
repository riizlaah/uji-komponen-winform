using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Uji_Komponen_WinForm.Models;
using Uji_Komponen_WinForm.Views;

namespace Uji_Komponen_WinForm
{
    public partial class Form1 : Form
    {
        public List<User> Users { get; set; } = new List<User>();
        public Form1()
        {
            Users.AddRange(new User[] {new User
                {
                    Id = 1,
                    Name = "Test",
                    Email = "test@email.org",
                    Bio = "Kinda short"
                },
                new User
                {
                    Id = 2,
                    Name = "Skibidi",
                    Email = "skibidi@email.org",
                    Bio = "asdads aslkdjalsd alksdjalksdj"
                },
                new User
                {
                    Id = 3,
                    Name = "Skibidi Engineer",
                    Email = "skibidiengineer@email.org",
                    Bio = "asdads aslkdjalsd alksdjalksdj aspodiap2neiojdasnald"
                }
            });
            InitializeComponent();
            simpleTable1.DataSource = Users;
            listBox1.Visible = false;
        }

        private void onAutoCompleteChanged(object sender, EventArgs e)
        {
            var txt = autocomplete1.Text.Trim();
            if (txt == "")
            {
                listBox1.Hide();
                return;
            } 
            var users = Users.Where(u => u.Email.Contains(txt) || u.Name.Contains(txt)).Take(10).ToList();
            if (users.Count == 0)
            {
                listBox1.Hide();
            }
            showList(users);
        }
        private void showList(List<User> users)
        {
            listBox1.DisplayMember = "Email";
            listBox1.DataSource = users;
            if(!listBox1.Visible) listBox1.Show();
        }

        private void onACKeyUp(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Down)
            {
                if (listBox1.Visible) listBox1.Focus();
            }
            else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                var user = listBox1.SelectedItem as User;
                autocomplete1.Text = user.Email;
                autocomplete1.Focus();
                listBox1.Hide();
            }
        }

        private void onListBoxKeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                listBox1.Hide();
                autocomplete1.Focus();
            }
            else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                var user = listBox1.SelectedItem as User;
                autocomplete1.Text = user.Email;
                autocomplete1.Focus();
                listBox1.Hide();
            }
        }

        private void onListBoxDoubleClick(object sender, MouseEventArgs e)
        {
            var user = listBox1.SelectedItem as User;
            autocomplete1.Text = user.Email;
            autocomplete1.Focus();
            listBox1.Hide();
        }

        private void onDel(object sender, EventArgs e)
        {
            Users.RemoveAt(Users.Count - 1);
            simpleTable1.DataSource = Users;
        }

        private void onAdd(object sender, EventArgs e)
        {
            var lastId = Users.Last().Id + 1;
            Users.Add(new User
            {
                Id = lastId,
                Email = $"dummy{lastId}@dummy.org",
                Name = $"dummy-{lastId}",
                Bio = $"Short Dummy-{lastId}"
            });
            simpleTable1.DataSource = Users;
        }
    }
}
