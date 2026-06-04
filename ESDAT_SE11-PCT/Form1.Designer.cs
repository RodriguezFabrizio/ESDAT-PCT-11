namespace ESDAT_SE11_PCT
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
            label1 = new Label();
            label2 = new Label();
            TextBoxNum = new TextBox();
            BtnInsertar = new Button();
            BtnMostrar = new Button();
            BtnMinimo = new Button();
            BtnMaximo = new Button();
            BtnSuma = new Button();
            treeView1 = new TreeView();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(38, 20);
            label1.Name = "label1";
            label1.Size = new Size(292, 25);
            label1.TabIndex = 0;
            label1.Text = "ÁRBOL BINARIO DE BUSQUEDA";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 62);
            label2.Name = "label2";
            label2.Size = new Size(93, 15);
            label2.TabIndex = 1;
            label2.Text = "Ingrese número:";
            // 
            // TextBoxNum
            // 
            TextBoxNum.Location = new Point(111, 59);
            TextBoxNum.Name = "TextBoxNum";
            TextBoxNum.Size = new Size(205, 23);
            TextBoxNum.TabIndex = 2;
            // 
            // BtnInsertar
            // 
            BtnInsertar.Location = new Point(12, 96);
            BtnInsertar.Name = "BtnInsertar";
            BtnInsertar.Size = new Size(75, 23);
            BtnInsertar.TabIndex = 3;
            BtnInsertar.Text = "Insertar";
            BtnInsertar.UseVisualStyleBackColor = true;
            BtnInsertar.Click += BtnInsertar_Click;
            // 
            // BtnMostrar
            // 
            BtnMostrar.Location = new Point(12, 135);
            BtnMostrar.Name = "BtnMostrar";
            BtnMostrar.Size = new Size(75, 23);
            BtnMostrar.TabIndex = 4;
            BtnMostrar.Text = "Mostrar";
            BtnMostrar.UseVisualStyleBackColor = true;
            BtnMostrar.Click += BtnMostrar_Click;
            // 
            // BtnMinimo
            // 
            BtnMinimo.Location = new Point(12, 179);
            BtnMinimo.Name = "BtnMinimo";
            BtnMinimo.Size = new Size(75, 23);
            BtnMinimo.TabIndex = 5;
            BtnMinimo.Text = "Mínimo";
            BtnMinimo.UseVisualStyleBackColor = true;
            BtnMinimo.Click += BtnMinimo_Click;
            // 
            // BtnMaximo
            // 
            BtnMaximo.Location = new Point(12, 221);
            BtnMaximo.Name = "BtnMaximo";
            BtnMaximo.Size = new Size(75, 23);
            BtnMaximo.TabIndex = 6;
            BtnMaximo.Text = "Máximo";
            BtnMaximo.UseVisualStyleBackColor = true;
            BtnMaximo.Click += BtnMaximo_Click;
            // 
            // BtnSuma
            // 
            BtnSuma.Location = new Point(12, 261);
            BtnSuma.Name = "BtnSuma";
            BtnSuma.Size = new Size(75, 23);
            BtnSuma.TabIndex = 7;
            BtnSuma.Text = "Suma hojas";
            BtnSuma.UseVisualStyleBackColor = true;
            BtnSuma.Click += BtnSuma_Click;
            // 
            // treeView1
            // 
            treeView1.Location = new Point(111, 88);
            treeView1.Name = "treeView1";
            treeView1.Size = new Size(205, 246);
            treeView1.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(369, 370);
            Controls.Add(treeView1);
            Controls.Add(BtnSuma);
            Controls.Add(BtnMaximo);
            Controls.Add(BtnMinimo);
            Controls.Add(BtnMostrar);
            Controls.Add(BtnInsertar);
            Controls.Add(TextBoxNum);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox TextBoxNum;
        private Button BtnInsertar;
        private Button BtnMostrar;
        private Button BtnMinimo;
        private Button BtnMaximo;
        private Button BtnSuma;
        private TreeView treeView1;
    }
}
