namespace Proiect_POO
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            p = new PictureBox();
            labelNume = new Label();
            textNume = new TextBox();
            butonStart = new Button();
            menuStrip1 = new MenuStrip();
            configurareToolStripMenuItem = new ToolStripMenuItem();
            tableLayoutPanel1 = new TableLayoutPanel();
            butonHintAleatoriu = new Button();
            butonHintSpecific = new Button();
            labelTimp = new Label();
            labelPuncte = new Label();
            ((System.ComponentModel.ISupportInitialize)p).BeginInit();
            menuStrip1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // p
            // 
            p.Dock = DockStyle.Fill;
            p.Location = new Point(0, 40);
            p.Name = "p";
            p.Size = new Size(1371, 852);
            p.TabIndex = 0;
            p.TabStop = false;
            p.Paint += p_Paint;
            p.MouseClick += p_MouseClick;
            p.MouseDown += p_MouseDown;
            p.MouseMove += p_MouseMove;
            p.MouseUp += p_MouseUp;
            p.Resize += p_Resize;
            // 
            // labelNume
            // 
            labelNume.Anchor = AnchorStyles.None;
            labelNume.AutoSize = true;
            labelNume.Location = new Point(645, 125);
            labelNume.Name = "labelNume";
            labelNume.Size = new Size(80, 32);
            labelNume.TabIndex = 1;
            labelNume.Text = "Nume";
            labelNume.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textNume
            // 
            textNume.Anchor = AnchorStyles.None;
            textNume.Location = new Point(576, 405);
            textNume.Name = "textNume";
            textNume.RightToLeft = RightToLeft.No;
            textNume.Size = new Size(218, 39);
            textNume.TabIndex = 2;
            // 
            // butonStart
            // 
            butonStart.Anchor = AnchorStyles.None;
            butonStart.Location = new Point(576, 686);
            butonStart.Name = "butonStart";
            butonStart.Size = new Size(218, 46);
            butonStart.TabIndex = 3;
            butonStart.Text = "Start";
            butonStart.UseVisualStyleBackColor = true;
            butonStart.Click += butonStart_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { configurareToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1371, 40);
            menuStrip1.TabIndex = 4;
            menuStrip1.Text = "menuStrip1";
            // 
            // configurareToolStripMenuItem
            // 
            configurareToolStripMenuItem.Name = "configurareToolStripMenuItem";
            configurareToolStripMenuItem.Size = new Size(160, 36);
            configurareToolStripMenuItem.Text = "Configurare";
            configurareToolStripMenuItem.Click += configurareToolStripMenuItem_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(butonStart, 0, 2);
            tableLayoutPanel1.Controls.Add(textNume, 0, 1);
            tableLayoutPanel1.Controls.Add(labelNume, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 40);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Size = new Size(1371, 852);
            tableLayoutPanel1.TabIndex = 5;
            // 
            // butonHintAleatoriu
            // 
            butonHintAleatoriu.Location = new Point(8, 48);
            butonHintAleatoriu.Name = "butonHintAleatoriu";
            butonHintAleatoriu.Size = new Size(150, 46);
            butonHintAleatoriu.TabIndex = 6;
            butonHintAleatoriu.Text = "Hint Aleatoriu";
            butonHintAleatoriu.UseVisualStyleBackColor = true;
            butonHintAleatoriu.Click += butonHintAleatoriu_Click;
            // 
            // butonHintSpecific
            // 
            butonHintSpecific.Location = new Point(16, 56);
            butonHintSpecific.Name = "butonHintSpecific";
            butonHintSpecific.Size = new Size(150, 46);
            butonHintSpecific.TabIndex = 7;
            butonHintSpecific.Text = "Hint Specific";
            butonHintSpecific.UseVisualStyleBackColor = true;
            butonHintSpecific.Click += butonHintSpecific_Click;
            // 
            // labelTimp
            // 
            labelTimp.AutoSize = true;
            labelTimp.Location = new Point(0, 0);
            labelTimp.Name = "labelTimp";
            labelTimp.Size = new Size(78, 32);
            labelTimp.TabIndex = 8;
            labelTimp.Text = "label1";
            // 
            // labelPuncte
            // 
            labelPuncte.AutoSize = true;
            labelPuncte.Location = new Point(8, 8);
            labelPuncte.Name = "labelPuncte";
            labelPuncte.Size = new Size(78, 32);
            labelPuncte.TabIndex = 9;
            labelPuncte.Text = "label2";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1371, 892);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(p);
            Controls.Add(labelTimp);
            Controls.Add(labelPuncte);
            Controls.Add(butonHintSpecific);
            Controls.Add(butonHintAleatoriu);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)p).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox p;
        private Label labelNume;
        private TextBox textNume;
        private Button butonStart;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem configurareToolStripMenuItem;
        private TableLayoutPanel tableLayoutPanel1;
        private Button butonHintAleatoriu;
        private Button butonHintSpecific;
        private Label labelTimp;
        private Label labelPuncte;
    }
}
