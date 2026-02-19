using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ElMissatger
{
    public partial class Form1 : Form
    {
        private TextBox txtNom;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtNom = new TextBox();
            txtNom.Text = "Pablo";
            txtNom.Location = new Point(100, 100);
            this.Controls.Add(txtNom);

            Button btnEnviar = new Button();
            btnEnviar.Text = "Enviar";
            btnEnviar.Location = new Point(100, 150);
            btnEnviar.Click += BtnEnviar_Click;
            this.Controls.Add(btnEnviar);
        }

        private void BtnEnviar_Click(object s, EventArgs e)
        {
            string nom = txtNom.Text;
            Form2 form2 = new Form2(nom);
            form2.ShowDialog();
        }
    }
}
