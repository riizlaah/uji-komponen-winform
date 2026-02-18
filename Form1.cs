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
        public Form1()
        {
            InitializeComponent();
            var simpleTable = new SimpleTable();
            Controls.Add(simpleTable);
            simpleTable.DataSource = new List<User>()
            {
                new User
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
                },
            };
        }
    }
}
