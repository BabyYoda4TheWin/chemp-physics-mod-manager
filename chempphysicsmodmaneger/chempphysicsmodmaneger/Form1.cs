using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Windows.Forms;

namespace chempphysicsmodmaneger
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            home.Visible = true;
            mods.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            home.Visible = false;
            mods.Visible = true;
        }

        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        

        private void btnBrowse_Click_1(object sender, EventArgs e)
        {
            FolderBrowserDialog folderDialog = new FolderBrowserDialog();

            folderDialog.Description = "Select your Chem Physics folder";

            if (folderDialog.ShowDialog() == DialogResult.OK)
            {
                txtGamePath.Text = folderDialog.SelectedPath;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            {
                string gamePath = txtGamePath.Text;

                if (!Directory.Exists(gamePath))
                {
                    MessageBox.Show("Select the Chem Physics folder first.");
                    return;
                }

                try
                {
                    string dllUrl = "https://github.com/BabyYoda4TheWin/chemp-physics-mod-menu/releases/latest/download/chempmodmenu.dll";

                    string pluginsFolder = Path.Combine(gamePath, "BepInEx", "plugins");

                    Directory.CreateDirectory(pluginsFolder);

                    string dllPath = Path.Combine(pluginsFolder, "chempmodmenu.dll");

                    using (WebClient wc = new WebClient())
                    {
                        wc.DownloadFile(dllUrl, dllPath);
                    }

                    MessageBox.Show("Mod installed successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Install failed:\n" + ex.Message);
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Process.Start("https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.5");

        }
    }
}