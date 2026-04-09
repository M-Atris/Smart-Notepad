using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Animations;



namespace Smart_Notepad
{
    public partial class frmAi : Form
    {
        public frmAi(string ToolName, string SourceText, string ResText, Form1 frmMain)
        {
            InitializeComponent();
            _ToolName = ToolName;
            _SourceText = SourceText;
            _ResText = ResText;
            _frmMain= frmMain;
        }

        public string _ToolName;
        public string _SourceText;
        public string _ResText;

        Form1 _frmMain;

        private void frmAi_Load(object sender, EventArgs e)
        {
            lbTool.Text = _ToolName;
            rtbSourceText.Text = _SourceText;
            rtbTextAfter.Text = _ResText;

        }

        public void Update(string ResText)
        {
            _ResText = ResText;
            rtbTextAfter.Text = _ResText;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            _frmMain.ApplyChanges(_ResText);
            this.Close();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }







        private void BtnsHover(object sender, EventArgs e)
        {
            clsAnimation.AnimationOnHover(sender, e, 5);
        }

        private void BtnsUnHover(object sender, EventArgs e)
        {

            clsAnimation.AnimationOnUnHover(sender, e, 5);
        }



    }
}
