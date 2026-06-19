using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Forms;

namespace FileCopyApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            KeyDown += MainWindow_KeyDown;
        }

        private void btnFrom_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            if (dialog.ShowDialog() == true)
            {
                txtFrom.Text = dialog.FileName;
            }
        }

        private void btnTo_Click(object sender, RoutedEventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                txtTo.Text = dialog.SelectedPath;
            }
        }

        private void btnCopy_Click(object sender, RoutedEventArgs e)
        {
            CopyFile();
        }

        private void MainWindow_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                CopyFile();
            }
        }

        private void CopyFile()
        {
            try
            {
                string sourceFile = txtFrom.Text;
                string destinationFolder = txtTo.Text;

                if (!File.Exists(sourceFile))
                {
                    MessageBox.Show("Файл не знайдено.");
                    return;
                }

                if (!Directory.Exists(destinationFolder))
                {
                    MessageBox.Show("Директорію не знайдено.");
                    return;
                }

                string fileName = Path.GetFileName(sourceFile);
                string destinationFile = Path.Combine(destinationFolder, fileName);

                File.Copy(sourceFile, destinationFile, true);

                MessageBox.Show("Файл успішно скопійовано.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}