namespace TheBat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.axgcxCtrl1 = new AxGCXLib.AxgcxCtrl();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.axgcxCtrl1)).BeginInit();
            this.SuspendLayout();
            // 
            // axgcxCtrl1
            // 
            this.axgcxCtrl1.Enabled = true;
            this.axgcxCtrl1.Location = new System.Drawing.Point(50, 50);
            this.axgcxCtrl1.Name = "axgcxCtrl1";
            this.axgcxCtrl1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axgcxCtrl1.OcxState")));
            this.axgcxCtrl1.Size = new System.Drawing.Size(435, 212);
            this.axgcxCtrl1.TabIndex = 27;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(401, 493);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 25);
            this.label1.TabIndex = 28;
            this.label1.Text = "Full speed ahead";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(922, 585);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.axgcxCtrl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.axgcxCtrl1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private AxGCXLib.AxgcxCtrl axgcxCtrl1;

        #endregion
        private System.Windows.Forms.Label label1;
    }
}

