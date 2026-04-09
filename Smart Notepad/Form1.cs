using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clsAiTools;




namespace Smart_Notepad
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        Font DeffultFont;
        string CurrentFileName = "";

        bool _ModelIsReady = false;



        /////////////////////////////////
        private void Form1_Load(object sender, EventArgs e)
        {
            DeffultFont = rtbInputText.Font;
        }


        //File

        private void ClickNew(object sender, EventArgs e)
        {
            if (!ConfirmUnsavedChanges())
            {
                return;
            }

            ///////Rest All
            rtbInputText.Clear();
            rtbInputText.Font = DeffultFont;
            CurrentFileName = string.Empty;
        }

        private void ClickOpen(object sender, EventArgs e)
        {

            if (!ConfirmUnsavedChanges())
            {
                return;
            }

            openFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            openFileDialog1.Filter = "Text & Rich Text (*.txt;*.rtf)|*.txt;*.rtf|Text Files (*.txt)|*.txt|Rich Text Files (*.rtf)|*.rtf";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog1.FileName;

                if (Path.GetExtension(filePath).ToLower() == ".rtf")
                    rtbInputText.LoadFile(filePath);
                else
                    rtbInputText.Text = File.ReadAllText(filePath);

                CurrentFileName = filePath;

            }
        }

        private void ClickSave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(CurrentFileName))
            {
                SaveFileAs();
            }
            else
            {
                Save();
            }
            rtbInputText.Modified = false;
        }

        private void ClickSaveAs(object sender, EventArgs e)
        {
            SaveFileAs();
            rtbInputText.Modified = false;

        }

        // Saving

        void SaveFileAs()
        {
            saveFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            saveFileDialog1.Filter = "Text Files (*.txt)|*.txt|Rich Text Files (*.rtf)|*.rtf";
            saveFileDialog1.Title = "Save";
            saveFileDialog1.DefaultExt = "txt";
            saveFileDialog1.FileName = "TextFile";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (Path.GetExtension(saveFileDialog1.FileName).ToLower() == ".rtf")
                {
                    rtbInputText.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.RichText);
                }
                else
                    File.WriteAllText(saveFileDialog1.FileName, rtbInputText.Text);


                CurrentFileName = saveFileDialog1.FileName;
            }
        }

        void Save()
        {
            saveFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            saveFileDialog1.Filter = "Text Files (*.txt)|*.txt|Rich Text Files (*.rtf)|*.rtf";
            saveFileDialog1.Title = "Save";
            saveFileDialog1.DefaultExt = "txt";
            saveFileDialog1.FileName = "TextFile";

            if (Path.GetExtension(CurrentFileName).ToLower() == ".rtf")
            {
                rtbInputText.SaveFile(CurrentFileName, RichTextBoxStreamType.RichText);
            }
            else
                File.WriteAllText(CurrentFileName, rtbInputText.Text);

            CurrentFileName = saveFileDialog1.FileName;

        }

        bool ConfirmUnsavedChanges()
        {
            if (rtbInputText.Modified)
            {
                DialogResult Mb = MessageBox.Show("You have unsaved changes. Are you sure you want to continue?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (Mb == DialogResult.Yes)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            return true;
        }

        /////////Clicks

        private void ClickFont(object sender, EventArgs e)
        {
            ChangeFont();
        }

        private void ClickBackgroundColor(object sender, EventArgs e)
        {
            ChangeBackGroundColor();
        }

        private void ClickTextColor(object sender, EventArgs e)
        {
            ChangeTextColor();
        }

        private void ClickCut(object sender, EventArgs e)
        {
            Cut();
        }

        private void ClickCopy(object sender, EventArgs e)
        {
            Copy();
        }

        private void ClickPaste(object sender, EventArgs e)
        {
            Paste();
        }

        private void ClickClear(object sender, EventArgs e)
        {
            Clear();
        }



        ///////////Methods

        void ChangeFont()
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                if (rtbInputText.SelectionLength > 0)
                    rtbInputText.SelectionFont = fontDialog1.Font;
                else
                    rtbInputText.Font = fontDialog1.Font;
            }
        }

        void ChangeBackGroundColor()
        {

            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                if (rtbInputText.SelectionLength > 0)
                {
                    rtbInputText.SelectionBackColor = colorDialog1.Color;
                }
                else
                {
                    rtbInputText.SelectAll();
                    rtbInputText.SelectionBackColor = colorDialog1.Color;
                    rtbInputText.DeselectAll();
                }
            }




        }

        void ChangeTextColor()
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                if (rtbInputText.SelectionLength > 0)
                    rtbInputText.SelectionColor = colorDialog1.Color;
                else
                {
                    rtbInputText.SelectAll();
                    rtbInputText.SelectionColor = colorDialog1.Color;
                    rtbInputText.DeselectAll();
                }
            }
        }

        void Clear()
        {
            if (MessageBox.Show("Are you sure you want to clear all text?", "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                rtbInputText.Clear();
        }

        void Cut()
        {
            if (rtbInputText.SelectionLength > 0)
            {
                rtbInputText.SelectedText = "";
            }
        }

        void Copy()
        {
            rtbInputText.Copy();
        }

        void Paste()
        {
            //rtbInputText.Text += CopyedText;


            rtbInputText.Paste();
        }

        /////////////Ai Tools Clicks
       
        private void ClickAi(object sender, EventArgs e)
        {
            if(!_ModelIsReady)
            {
                if (!IsOllamaInstalled())
                {
                    MessageBox.Show("Ollama is not installed, or not opened, or Llama3 is missing.");
                    return;
                }
            }

            if (string.IsNullOrEmpty(rtbInputText.Text))
            {
                MessageBox.Show("Please enter some text in the box below to use this feature.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _ModelIsReady = true;

            ToolStripMenuItem btn = sender as ToolStripMenuItem;

            string tag = btn.Tag.ToString();


            if(Enum.TryParse(tag,out AiTools.EAiTools Tool))
            {
                AiTools.PerformAiTools(Tool,rtbInputText.Text,this);
            }

           
        }

        bool IsOllamaInstalled()
        {
            try
            {
                var client = new HttpClient();

                var responce = client.GetStringAsync("http://localhost:11434/api/tags").Result;

                return responce.Contains("llama3");
            }
            catch
            {
                MessageBox.Show("Ollama is not installed, or not opened, or Llama3 is missing.");
                return false;
            }

        }

        public void ApplyChanges(string Text)
        {
            rtbInputText.Text = Text;
        }


    }
}
