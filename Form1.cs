using System;
using System.IO;
using System.Net;
using System.Text;
using System.Windows.Forms;

namespace FtpClient30lab
{
    public partial class Form1 : Form
    {
        private string settingsFile = "ftp_config.txt";

        public Form1()
        {
            InitializeComponent();
            LoadFtpSettings();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                FadList.Items.Clear();
                if (tvFtp != null) tvFtp.Nodes.Clear();

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(tbHost.Text);
                request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);
                request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                using (Stream responseStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(responseStream))
                {
                    TreeNode rootNode = null;
                    if (tvFtp != null)
                    {
                        rootNode = new TreeNode("FTP Корінь");
                        tvFtp.Nodes.Add(rootNode);
                    }

                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        FadList.Items.Add(line);

                        if (rootNode != null)
                        {
                            string[] parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                            if (parts.Length > 0)
                            {
                                string name = parts[parts.Length - 1];
                                rootNode.Nodes.Add(new TreeNode(name));
                            }
                        }
                    }

                    if (tvFtp != null) tvFtp.ExpandAll();
                    MessageBox.Show(response.WelcomeMessage, "Успіх");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення: " + ex.Message);
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Всі файли|*.*|png files|*.png|jpg files|*.jpg|gif files|*.gif|bmp files|*.bmp|exe files|*.exe|rar files|*.rar|zip files|*.zip|txt files|*.txt";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.Multiselect = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    textBox10.Text = openFileDialog1.FileName;

                    foreach (string filePath in openFileDialog1.FileNames)
                    {
                        string safeFileName = Path.GetFileName(filePath);
                        string folderPath = tbUpload.Text.EndsWith("/") ? tbUpload.Text : tbUpload.Text + "/";
                        if (!folderPath.StartsWith("/")) folderPath = "/" + folderPath;

                        string baseUrl = tbHost.Text.EndsWith("/") ? tbHost.Text.Substring(0, tbHost.Text.Length - 1) : tbHost.Text;
                        string uploadUrl = baseUrl + folderPath + safeFileName;

                        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uploadUrl);
                        request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);
                        request.Method = WebRequestMethods.Ftp.UploadFile;

                        byte[] file = File.ReadAllBytes(filePath);
                        using (Stream strz = request.GetRequestStream())
                        {
                            strz.Write(file, 0, file.Length);
                        }
                    }
                    MessageBox.Show("Файли завантажено!");
                    btnConnect_Click(null, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка завантаження: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Не завантажено");
            }
        }

        private void btnCreateDir_Click(object sender, EventArgs e)
        {
            string dirName = tbNewDir.Text.Trim().Replace("\\", "/"); 

            if (string.IsNullOrWhiteSpace(dirName) || dirName == "/")
            {
                MessageBox.Show("Будь ласка, введіть назву для нового каталогу!", "Увага");
                return;
            }

            try
            {
                string baseUrl = tbHost.Text.EndsWith("/") ? tbHost.Text : tbHost.Text + "/";
                if (dirName.StartsWith("/")) dirName = dirName.Substring(1);

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(baseUrl + dirName);
                request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);
                request.Method = WebRequestMethods.Ftp.MakeDirectory;

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    MessageBox.Show("Каталог '" + dirName + "' успішно створено!", "Успіх");
                }
                btnConnect_Click(null, null); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка створення каталогу: " + ex.Message, "Помилка");
            }
        }

        private void btnDeleteFile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbDeleteFileName.Text) || tbDeleteFileName.Text == "/") return;
            try
            {
                string file = tbDeleteFileName.Text.StartsWith("/") ? tbDeleteFileName.Text : "/" + tbDeleteFileName.Text;
                string baseUrl = tbHost.Text.EndsWith("/") ? tbHost.Text.Substring(0, tbHost.Text.Length - 1) : tbHost.Text;

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(baseUrl + file);
                request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);
                request.Method = WebRequestMethods.Ftp.DeleteFile;

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    MessageBox.Show("Файл видалено!");
                }
                btnConnect_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void btnDeleteDir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbDeleteDirName.Text) || tbDeleteDirName.Text == "/") return;
            try
            {
                string dir = tbDeleteDirName.Text.StartsWith("/") ? tbDeleteDirName.Text : "/" + tbDeleteDirName.Text;
                string baseUrl = tbHost.Text.EndsWith("/") ? tbHost.Text.Substring(0, tbHost.Text.Length - 1) : tbHost.Text;

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(baseUrl + dir);
                request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);
                request.Method = WebRequestMethods.Ftp.RemoveDirectory;

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    MessageBox.Show("Каталог видалено!");
                }
                btnConnect_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void btnGetSize_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbDeleteFileName.Text) || tbDeleteFileName.Text == "/") return;
            try
            {
                string file = tbDeleteFileName.Text.StartsWith("/") ? tbDeleteFileName.Text : "/" + tbDeleteFileName.Text;
                string baseUrl = tbHost.Text.EndsWith("/") ? tbHost.Text.Substring(0, tbHost.Text.Length - 1) : tbHost.Text;

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(baseUrl + file);
                request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);
                request.Method = WebRequestMethods.Ftp.GetFileSize;

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    MessageBox.Show("Розмір файлу: " + response.ContentLength + " байт");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            try
            {
                string[] lines = { tbHost.Text, tbUser.Text, tbPass.Text };
                File.WriteAllLines(settingsFile, lines);
                MessageBox.Show("Налаштування збережено!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка збереження: " + ex.Message);
            }
        }

        private void btnLoadSettings_Click(object sender, EventArgs e)
        {
            LoadFtpSettings();
            MessageBox.Show("Налаштування завантажено!");
        }

        private void LoadFtpSettings()
        {
            if (File.Exists(settingsFile))
            {
                try
                {
                    string[] lines = File.ReadAllLines(settingsFile);
                    if (lines.Length >= 3)
                    {
                        tbHost.Text = lines[0];
                        tbUser.Text = lines[1];
                        tbPass.Text = lines[2];
                        return; 
                    }
                }
                catch { }
            }

            tbHost.Text = "ftp://127.0.0.1";
            tbUser.Text = "user";
            tbPass.Text = "pass";
        }


    }
}