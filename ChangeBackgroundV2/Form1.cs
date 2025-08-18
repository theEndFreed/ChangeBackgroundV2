


using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ChangeBackgroundV2
{
    public partial class Form1 : Form
    {

        public int SPI_SETDESKWALLPAPER = 20;
        public int SPIF_UPDATEINFILE = 1;
        public int SPIF_SENDCHANGE = 2;

        public string? Imagepath;

        public bool notcoppytpath;

        public List<string> SaveTest = new List<string>();

        public ImageList pictures = new ImageList();

        public List<string> Images = [];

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
            LoadImagePaths();

            listView1.View = View.Details;

            listView1.Columns.Add("Background Images", 150);
            listView1.AutoResizeColumn(0, ColumnHeaderAutoResizeStyle.HeaderSize);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

            if (!notcoppytpath)
            {
                Imagepath = textBox1.Text;
            }
            if (Imagepath != string.Empty)
            {
                SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, Imagepath, SPIF_UPDATEINFILE | SPIF_SENDCHANGE);
                textBox1.Text = string.Empty;

                Image newBackground = Image.FromFile(Imagepath);

                if(!Images.Contains(Imagepath) && !SaveTest.Contains(Imagepath))
                {
                    AddImage(Imagepath);
                    SaveTest.Add(Imagepath);
                }           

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


            if (dialog.ShowDialog() == DialogResult.OK)
            {
                Imagepath = dialog.FileName;
                textBox1.Text = Imagepath;
            }

        }

        private void SaveImagePath()
        {

            foreach (var image in SaveTest)
            {
                if (image != null)
                {
                    Images.Add(image.ToString());
                    Images = Images.Distinct().ToList();
                }
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText("images.json", JsonSerializer.Serialize(Images, options));
        }

        private void AddImage(string path)
        {
            pictures.Images.Add(Image.FromFile(path));

            int index = pictures.Images.Count -1;

            var item = new ListViewItem(Path.GetFileName(path), index);
            item.Tag = path;
            listView1.Items.Add(item);
        }

        private void LoadImagePaths()
        {
            if (File.Exists("images.json"))
            {
                Images = JsonSerializer.Deserialize<List<string>>(File.ReadAllText("images.json"));

                Images = Images.Distinct().ToList();

                listBox1.Items.Clear();
                listView1.Items.Clear();


                pictures.ImageSize = new Size(150, 100);
                pictures.ColorDepth = ColorDepth.Depth32Bit;


                foreach (string path in Images)
                {
                    pictures.Images.Add(Image.FromFile(path));
                    listBox1.Items.Add(path);

                    var item = new ListViewItem()
                    {
                        ImageIndex = pictures.Images.Count - 1,
                        Text = Path.GetFileName(path),
                        Tag = path
                    };
                    listView1.Items.Add(item);
                }

                listView1.SmallImageList = pictures;
                listView1.View = View.Tile;

            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosing(object sender, FormClosedEventArgs e)
        {
            SaveImagePath();
        }

        private void listBox1_coppy(object sender, MouseEventArgs e)
        {
            MessageBox.Show("Test");
        }

        private void listView1_MouseClick(object sender, MouseEventArgs e)
        {
            notcoppytpath = true;
            Imagepath = listView1.SelectedItems[0].Tag.ToString();
            textBox1.Text = Imagepath;
        }
    }
}
