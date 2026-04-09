using krnel.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace krnel.Forms
{
    public partial class ПроданныйТовар : Form
    {
        public ПроданныйТовар()
        {
            InitializeComponent();
        }

        private void Проданный_товар_Load(object sender, EventArgs e)
        {
            Model1 model = new Model1();
            labelNames.Text = Авторизация.Enter_Workers.Second_Name + " " + Авторизация.Enter_Workers.First_Name + " " + Авторизация.Enter_Workers.Middle_Name;
            labelRole.Text = model.Roles.First(x => x.Role == Авторизация.Enter_Workers.Role).Role;
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
