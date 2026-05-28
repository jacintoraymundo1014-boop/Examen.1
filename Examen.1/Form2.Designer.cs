namespace Examen._1
{
    partial class Form2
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
            this.button1 = new System.Windows.Forms.Button();
            this.TextNota1 = new System.Windows.Forms.TextBox();
            this.TextNota2 = new System.Windows.Forms.TextBox();
            this.TextNota3 = new System.Windows.Forms.TextBox();
            this.TextNota4 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(287, 181);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Calcular ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // TextNota1
            // 
            this.TextNota1.Location = new System.Drawing.Point(424, 111);
            this.TextNota1.Name = "TextNota1";
            this.TextNota1.Size = new System.Drawing.Size(100, 22);
            this.TextNota1.TabIndex = 1;
            // 
            // TextNota2
            // 
            this.TextNota2.Location = new System.Drawing.Point(424, 164);
            this.TextNota2.Name = "TextNota2";
            this.TextNota2.Size = new System.Drawing.Size(100, 22);
            this.TextNota2.TabIndex = 2;
            // 
            // TextNota3
            // 
            this.TextNota3.Location = new System.Drawing.Point(424, 214);
            this.TextNota3.Name = "TextNota3";
            this.TextNota3.Size = new System.Drawing.Size(100, 22);
            this.TextNota3.TabIndex = 3;
            // 
            // TextNota4
            // 
            this.TextNota4.Location = new System.Drawing.Point(424, 258);
            this.TextNota4.Name = "TextNota4";
            this.TextNota4.Size = new System.Drawing.Size(100, 22);
            this.TextNota4.TabIndex = 4;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.TextNota4);
            this.Controls.Add(this.TextNota3);
            this.Controls.Add(this.TextNota2);
            this.Controls.Add(this.TextNota1);
            this.Controls.Add(this.button1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox TextNota1;
        private System.Windows.Forms.TextBox TextNota2;
        private System.Windows.Forms.TextBox TextNota3;
        private System.Windows.Forms.TextBox TextNota4;
    }
}