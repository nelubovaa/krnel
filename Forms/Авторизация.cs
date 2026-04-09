using krnel.Forms;
using krnel.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace krnel
{
    public partial class Авторизация : Form
    {
        public Авторизация()
        {
            InitializeComponent();
        }
        public static Workers Enter_Workers;
        private void buttonEnter_Click(object sender, EventArgs e)
        {
            Enter_Workers = null;
            Model1 model1 = new Model1();
            Enter_Workers = model1.Workers.FirstOrDefault(x => x.Login == textBoxLogin.Text && x.Password == textBoxPassword.Text);
            if (Enter_Workers != null)
            {
                switch (Enter_Workers.Role)
                {
                    case "Director":
                        МенюДиректор директор = new МенюДиректор();
                        директор.ShowDialog();
                        break;
                    case "Seller":
                        МенюПродавец продавец = new МенюПродавец();
                        продавец.ShowDialog();
                        break;
                    case "Administrator":
                        МенюАдминистратор менюАдминистратор = new МенюАдминистратор();
                        менюАдминистратор.ShowDialog();
                        break;
                    default: throw new Exception("Роль не найдена!");
                }
                this.Hide();

            }

        }
    }
}

