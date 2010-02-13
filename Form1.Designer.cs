namespace EncryptionToyProject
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
            this.buttonGenerateNewKeyPairs = new System.Windows.Forms.Button();
            this.buttonLoadKeyPair = new System.Windows.Forms.Button();
            this.buttonLoadX509 = new System.Windows.Forms.Button();
            this.buttonGenerateX509 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonGenerateNewKeyPairs
            // 
            this.buttonGenerateNewKeyPairs.Location = new System.Drawing.Point(12, 12);
            this.buttonGenerateNewKeyPairs.Name = "buttonGenerateNewKeyPairs";
            this.buttonGenerateNewKeyPairs.Size = new System.Drawing.Size(113, 23);
            this.buttonGenerateNewKeyPairs.TabIndex = 0;
            this.buttonGenerateNewKeyPairs.Text = "Generate Key Pair";
            this.buttonGenerateNewKeyPairs.UseVisualStyleBackColor = true;
            this.buttonGenerateNewKeyPairs.Click += new System.EventHandler(this.buttonGenerateNewKeyPairs_Click);
            // 
            // buttonLoadKeyPair
            // 
            this.buttonLoadKeyPair.Location = new System.Drawing.Point(12, 41);
            this.buttonLoadKeyPair.Name = "buttonLoadKeyPair";
            this.buttonLoadKeyPair.Size = new System.Drawing.Size(113, 23);
            this.buttonLoadKeyPair.TabIndex = 1;
            this.buttonLoadKeyPair.Text = "Load Key Pair";
            this.buttonLoadKeyPair.UseVisualStyleBackColor = true;
            this.buttonLoadKeyPair.Click += new System.EventHandler(this.buttonLoadKeyPair_Click);
            // 
            // buttonLoadX509
            // 
            this.buttonLoadX509.Location = new System.Drawing.Point(13, 100);
            this.buttonLoadX509.Name = "buttonLoadX509";
            this.buttonLoadX509.Size = new System.Drawing.Size(112, 23);
            this.buttonLoadX509.TabIndex = 2;
            this.buttonLoadX509.Text = "Load X509";
            this.buttonLoadX509.UseVisualStyleBackColor = true;
            this.buttonLoadX509.Click += new System.EventHandler(this.buttonLoadX509_Click);
            // 
            // buttonGenerateX509
            // 
            this.buttonGenerateX509.Location = new System.Drawing.Point(13, 71);
            this.buttonGenerateX509.Name = "buttonGenerateX509";
            this.buttonGenerateX509.Size = new System.Drawing.Size(111, 23);
            this.buttonGenerateX509.TabIndex = 3;
            this.buttonGenerateX509.Text = "Generate X509";
            this.buttonGenerateX509.UseVisualStyleBackColor = true;
            this.buttonGenerateX509.Click += new System.EventHandler(this.buttonGenerateX509_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(140, 141);
            this.Controls.Add(this.buttonGenerateX509);
            this.Controls.Add(this.buttonLoadX509);
            this.Controls.Add(this.buttonLoadKeyPair);
            this.Controls.Add(this.buttonGenerateNewKeyPairs);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonGenerateNewKeyPairs;
        private System.Windows.Forms.Button buttonLoadKeyPair;
        private System.Windows.Forms.Button buttonLoadX509;
        private System.Windows.Forms.Button buttonGenerateX509;
    }
}

