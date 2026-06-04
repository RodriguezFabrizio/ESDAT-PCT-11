using System.Diagnostics.Eventing.Reader;

namespace ESDAT_SE11_PCT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Arbol a = new Arbol();
        Nodo raiz;
        private void BtnInsertar_Click(object sender, EventArgs e)
        {
            if (raiz == null)
            {
                raiz = a.Insertar(null, double.Parse(TextBoxNum.Text));
                treeView1.Nodes.Clear();
                a.Mostrar(raiz, treeView1, null);

                treeView1.ExpandAll();
                TextBoxNum.Clear();

            }
            else
                a.Insertar(raiz, double.Parse(TextBoxNum.Text));
            treeView1.Nodes.Clear();
            a.Mostrar(raiz, treeView1, null);

            treeView1.ExpandAll();
            TextBoxNum.Clear();
        }

        private void BtnMinimo_Click(object sender, EventArgs e)
        {
            if (raiz == null)
            {
                MessageBox.Show("Árbol vacío");
            }
            else
                MessageBox.Show("Mínimo: " + (a.minimo(raiz)).numero);
        }

        private void BtnMaximo_Click(object sender, EventArgs e)
        {
            if (raiz == null)
            {
                MessageBox.Show("Árbol vacío");
            }
            else
                MessageBox.Show("Máximo: " + (a.maximo(raiz)).numero);
        }

        private void BtnSuma_Click(object sender, EventArgs e)
        {
            if (raiz == null)
            {
                MessageBox.Show("Árbol vacío");
            }
            else
            {
                MessageBox.Show("Suma de hojas: " + a.SumaHojas(raiz));
            }
        }

        private void BtnMostrar_Click(object sender, EventArgs e)
        {


            int pos = TextBoxNum.Text.IndexOf('.');

            if (pos == -1)
            {
                MessageBox.Show("Debe ingresar un número decimal");
            }
            else if (TextBoxNum.Text.Length - pos - 1 < 2)
            {
                MessageBox.Show("Debe tener al menos 2 decimales");
            }
            else
            {
                MessageBox.Show("Número válido");
            }

        }   }
}//Regex.Match is
