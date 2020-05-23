using System;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Threading;
using Word = Microsoft.Office.Interop.Word;
using Excel = Microsoft.Office.Interop.Excel;
using System.Drawing.Printing;
using System.Management;

namespace PdfBatch
{
    public partial class Form1 : Form
    {

        OpenFileDialog fileDialog;

        Word.Application word;
        Excel.Application excel;

        public Form1()
        {
            InitializeComponent();
            fileDialog = new OpenFileDialog();
            word = new Word.Application();
            excel = new Excel.Application();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            word.ActivePrinter = "pdfcreator";
            string activePrinter = word.ActivePrinter;

            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                string path = Path.GetDirectoryName(fileDialog.FileName);

                string[] files = Directory.GetFiles(path, "*.doc");
                foreach (string file in files)
                {
                    word.Documents.Open(file);
                    word.ActivePrinter = activePrinter;
                    word.PrintOut();
                    word.ActiveDocument.Close();
                }

                files = Directory.GetFiles(path, "*.xls");
                foreach (string file in files)
                {
                    excel.Workbooks.Open(file);
                    excel.ActivePrinter = activePrinter;
                    excel.ActiveWorkbook.PrintOut();
                    excel.ActiveWorkbook.Close(0);
                }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
                string[] files = Directory.GetFiles("C:/pdf", "*.pdf");
                foreach (string file in files)
                {
                    File.Delete(file);
                }
        }
    }
}
