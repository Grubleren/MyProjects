namespace JH.Applications
{
    partial class FormIirPZII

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormIirPZII));
            this.axgcxCtrl1 = new AxGCXLib.AxgcxCtrl();
            ((System.ComponentModel.ISupportInitialize)(this.axgcxCtrl1)).BeginInit();
            this.SuspendLayout();
            // 
            // axgcxCtrl1
            // 
            this.axgcxCtrl1.Enabled = true;
            this.axgcxCtrl1.Location = new System.Drawing.Point(71, 56);
            this.axgcxCtrl1.Name = "axgcxCtrl1";
            this.axgcxCtrl1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axgcxCtrl1.OcxState")));
            this.axgcxCtrl1.Size = new System.Drawing.Size(941, 510);
            this.axgcxCtrl1.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1072, 638);
            this.Controls.Add(this.axgcxCtrl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.FormIirPZII_Load);
            ((System.ComponentModel.ISupportInitialize)(this.axgcxCtrl1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private AxGCXLib.AxgcxCtrl axgcxCtrl1;
    }
}

