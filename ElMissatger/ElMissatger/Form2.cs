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
    public partial class Form2 : Form
    {
        private Label lblMissatge;

        public Form2(string nom)
        {
            InitializeComponent();
            lblMissatge = new Label();
            lblMissatge.Location = new Point(100, 100);
            this.Controls.Add(lblMissatge);
            lblMissatge.Text = "Hola, " + nom;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
        }
    }
}
