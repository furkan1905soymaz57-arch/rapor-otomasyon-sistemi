namespace RaporOtomasyon.WinForms.Ekranlar
{
    partial class KullanıcıPaneliFormu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer? components = null;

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
            solMenüPaneli = new Panel();
            label1 = new Label();
            label2 = new Label();
            listBox1 = new ListBox();
            dataGridView1 = new DataGridView();
            button1 = new Button();
            solMenüPaneli.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // solMenüPaneli
            // 
            solMenüPaneli.BackColor = Color.FromArgb(234, 242, 238);
            solMenüPaneli.Controls.Add(listBox1);
            solMenüPaneli.Controls.Add(label2);
            solMenüPaneli.Dock = DockStyle.Left;
            solMenüPaneli.Location = new Point(0, 0);
            solMenüPaneli.Name = "solMenüPaneli";
            solMenüPaneli.Size = new Size(200, 599);
            solMenüPaneli.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 23F);
            label1.Location = new Point(232, 28);
            label1.Name = "label1";
            label1.Size = new Size(164, 42);
            label1.TabIndex = 1;
            label1.Text = "Tablolarım";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 13F);
            label2.Location = new Point(23, 33);
            label2.Name = "label2";
            label2.Size = new Size(162, 25);
            label2.TabIndex = 0;
            label2.Text = "Rapor Otomasyon";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(23, 99);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(154, 94);
            listBox1.TabIndex = 1;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(232, 135);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(777, 290);
            dataGridView1.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(232, 90);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 3;
            button1.Text = "Satır ekle";
            button1.UseVisualStyleBackColor = true;
            // 
            // KullanıcıPaneliFormu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1040, 599);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Controls.Add(solMenüPaneli);
            Name = "KullanıcıPaneliFormu";
            Text = "KullanıcıPaneliFormu";
            solMenüPaneli.ResumeLayout(false);
            solMenüPaneli.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel solMenüPaneli = null!;
        private Label label2 = null!;
        private Label label1 = null!;
        private ListBox listBox1 = null!;
        private DataGridView dataGridView1 = null!;
        private Button button1 = null!;
    }
}
