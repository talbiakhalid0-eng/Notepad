namespace SmartMiniNotepad
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.panel1 = new System.Windows.Forms.Panel();
			this.Wordbtn = new System.Windows.Forms.Button();
			this.CharacterBtn = new System.Windows.Forms.Button();
			this.Clearbtn = new System.Windows.Forms.Button();
			this.Copybtn = new System.Windows.Forms.Button();
			this.Openbtn = new System.Windows.Forms.Button();
			this.Savebtn = new System.Windows.Forms.Button();
			this.TxtEditor = new System.Windows.Forms.TextBox();
			this.lbl1 = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// textBox1
			// 
			this.textBox1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.textBox1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.textBox1.Location = new System.Drawing.Point(0, 0);
			this.textBox1.Multiline = true;
			this.textBox1.Name = "textBox1";
			this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox1.Size = new System.Drawing.Size(1265, 575);
			this.textBox1.TabIndex = 0;
			this.textBox1.Text = "hi";
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.Magenta;
			this.panel1.Controls.Add(this.Wordbtn);
			this.panel1.Controls.Add(this.CharacterBtn);
			this.panel1.Controls.Add(this.Clearbtn);
			this.panel1.Controls.Add(this.Copybtn);
			this.panel1.Controls.Add(this.Openbtn);
			this.panel1.Controls.Add(this.Savebtn);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(1265, 80);
			this.panel1.TabIndex = 1;
			// 
			// Wordbtn
			// 
			this.Wordbtn.BackColor = System.Drawing.Color.LavenderBlush;
			this.Wordbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.Wordbtn.Font = new System.Drawing.Font("Segoe Print", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Wordbtn.Location = new System.Drawing.Point(767, 17);
			this.Wordbtn.Name = "Wordbtn";
			this.Wordbtn.Size = new System.Drawing.Size(144, 51);
			this.Wordbtn.TabIndex = 6;
			this.Wordbtn.Text = "Word Count";
			this.Wordbtn.UseVisualStyleBackColor = false;
			this.Wordbtn.Click += new System.EventHandler(this.Wordbtn_Click);
			// 
			// CharacterBtn
			// 
			this.CharacterBtn.BackColor = System.Drawing.Color.LavenderBlush;
			this.CharacterBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.CharacterBtn.Font = new System.Drawing.Font("Segoe Print", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.CharacterBtn.Location = new System.Drawing.Point(1014, 17);
			this.CharacterBtn.Name = "CharacterBtn";
			this.CharacterBtn.Size = new System.Drawing.Size(179, 51);
			this.CharacterBtn.TabIndex = 7;
			this.CharacterBtn.Text = "Character Count";
			this.CharacterBtn.UseVisualStyleBackColor = false;
			this.CharacterBtn.Click += new System.EventHandler(this.CharacterBtn_Click);
			// 
			// Clearbtn
			// 
			this.Clearbtn.BackColor = System.Drawing.Color.LavenderBlush;
			this.Clearbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.Clearbtn.Font = new System.Drawing.Font("Segoe Print", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Clearbtn.Location = new System.Drawing.Point(579, 17);
			this.Clearbtn.Name = "Clearbtn";
			this.Clearbtn.Size = new System.Drawing.Size(91, 51);
			this.Clearbtn.TabIndex = 5;
			this.Clearbtn.Text = "Clear All";
			this.Clearbtn.UseVisualStyleBackColor = false;
			this.Clearbtn.Click += new System.EventHandler(this.Clearbtn_Click);
			// 
			// Copybtn
			// 
			this.Copybtn.BackColor = System.Drawing.Color.LavenderBlush;
			this.Copybtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.Copybtn.Font = new System.Drawing.Font("Segoe Print", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Copybtn.Location = new System.Drawing.Point(400, 17);
			this.Copybtn.Name = "Copybtn";
			this.Copybtn.Size = new System.Drawing.Size(86, 51);
			this.Copybtn.TabIndex = 4;
			this.Copybtn.Text = "Copy";
			this.Copybtn.UseVisualStyleBackColor = false;
			this.Copybtn.Click += new System.EventHandler(this.Copybtn_Click);
			// 
			// Openbtn
			// 
			this.Openbtn.BackColor = System.Drawing.Color.LavenderBlush;
			this.Openbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.Openbtn.Font = new System.Drawing.Font("Segoe Print", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Openbtn.Location = new System.Drawing.Point(23, 17);
			this.Openbtn.Name = "Openbtn";
			this.Openbtn.Size = new System.Drawing.Size(110, 51);
			this.Openbtn.TabIndex = 2;
			this.Openbtn.Text = "Open";
			this.Openbtn.UseVisualStyleBackColor = false;
			this.Openbtn.Click += new System.EventHandler(this.Openbtn_Click);
			// 
			// Savebtn
			// 
			this.Savebtn.BackColor = System.Drawing.Color.LavenderBlush;
			this.Savebtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.Savebtn.Font = new System.Drawing.Font("Segoe Print", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Savebtn.Location = new System.Drawing.Point(218, 17);
			this.Savebtn.Name = "Savebtn";
			this.Savebtn.Size = new System.Drawing.Size(81, 51);
			this.Savebtn.TabIndex = 3;
			this.Savebtn.Text = "Save";
			this.Savebtn.UseVisualStyleBackColor = false;
			this.Savebtn.Click += new System.EventHandler(this.Savebtn_Click);
			// 
			// TxtEditor
			// 
			this.TxtEditor.Dock = System.Windows.Forms.DockStyle.Fill;
			this.TxtEditor.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.TxtEditor.Location = new System.Drawing.Point(0, 80);
			this.TxtEditor.Multiline = true;
			this.TxtEditor.Name = "TxtEditor";
			this.TxtEditor.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.TxtEditor.Size = new System.Drawing.Size(1265, 495);
			this.TxtEditor.TabIndex = 2;
			// 
			// lbl1
			// 
			this.lbl1.AutoSize = true;
			this.lbl1.BackColor = System.Drawing.SystemColors.ScrollBar;
			this.lbl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lbl1.Location = new System.Drawing.Point(19, 523);
			this.lbl1.Name = "lbl1";
			this.lbl1.Size = new System.Drawing.Size(216, 37);
			this.lbl1.TabIndex = 3;
			this.lbl1.Text = "Status: Ready";
			this.lbl1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lbl1.Click += new System.EventHandler(this.label1_Click);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1265, 575);
			this.Controls.Add(this.lbl1);
			this.Controls.Add(this.TxtEditor);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.textBox1);
			this.Name = "Form1";
			this.Text = "Smart Mini Notepad";
			this.panel1.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button Openbtn;
        private System.Windows.Forms.Button Savebtn;
        private System.Windows.Forms.Button Copybtn;
        private System.Windows.Forms.Button Clearbtn;
        private System.Windows.Forms.Button Wordbtn;
        private System.Windows.Forms.Button CharacterBtn;
        private System.Windows.Forms.TextBox TxtEditor;
        private System.Windows.Forms.Label lbl1;
    }
}

