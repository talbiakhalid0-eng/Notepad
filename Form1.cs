using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace SmartMiniNotepad
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Openbtn_Click(object sender, EventArgs e)
        {

			OpenFileDialog o = new OpenFileDialog();

			if (o.ShowDialog() == DialogResult.OK)
			{
				TxtEditor.Text = File.ReadAllText(o.FileName);
			}
		}

        private void Clearbtn_Click(object sender, EventArgs e)
        {
			TxtEditor.Clear();
			lbl1.Text = "Text cleared.";
		}

        private void Copybtn_Click(object sender, EventArgs e)
        {
			Clipboard.SetText(TxtEditor.Text);
			lbl1.Text = "Text copied to clipboard.";
		}

        private void CharacterBtn_Click(object sender, EventArgs e)
        {
			int count = TxtEditor.Text.Length;
			lbl1.Text = "Characters: " + count;
		}

        private void Wordbtn_Click(object sender, EventArgs e)
        {
			string[] words = TxtEditor.Text.Split(' ');
			lbl1.Text = "Words: " + words.Length;
		}

        private void Savebtn_Click(object sender, EventArgs e)
        {
			SaveFileDialog s = new SaveFileDialog();

			if (s.ShowDialog() == DialogResult.OK)
			{
				File.WriteAllText(s.FileName, TxtEditor.Text);
			}
		}
    }
    }
