


using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;

namespace ChangeBackgroundV2
{
    public partial class Form1 : Form
    {

        public int SPI_SETDESKWALLPAPER = 20;
        public int SPIF_UPDATEINFILE = 1;
        public int SPIF_SENDCHANGE = 2;

        public string Imagepath;

        public bool notcoppytpath;

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]

        public static extern int SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            Imagepath = textBox1.Text;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

            if(!notcoppytpath)
            {
                Imagepath = textBox1.Text;
            }
            if(Imagepath != string.Empty)
            {              
                SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, Imagepath, SPIF_UPDATEINFILE | SPIF_SENDCHANGE);
                Imagepath = string.Empty;
                notcoppytpath = false;
            }
            
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            notcoppytpath = true;
            OpenFileDialog dialog = new OpenFileDialog();          
            dialog.Title = "Choose File";
            dialog.Filter = "Only Images (*.png;*.jpg)|*png;*jpg";


            if(dialog.ShowDialog() == DialogResult.OK)
            {
                Imagepath = dialog.FileName;
                textBox1.Text = Imagepath;
            }
            
        }
    }
}
