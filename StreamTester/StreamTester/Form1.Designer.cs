using System.Windows.Forms;
namespace WebXiApiStreamingTester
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
            this.button1 = new System.Windows.Forms.Button();
            this.axgcxCtrl1 = new AxGCXLib.AxgcxCtrl();
            this.axgcxCtrl2 = new AxGCXLib.AxgcxCtrl();
            ((System.ComponentModel.ISupportInitialize)(this.axgcxCtrl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.axgcxCtrl2)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1086, 44);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Stop";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // axgcxCtrl1
            // 
            this.axgcxCtrl1.Enabled = true;
            this.axgcxCtrl1.Location = new System.Drawing.Point(47, 121);
            this.axgcxCtrl1.Name = "axgcxCtrl1";
            this.axgcxCtrl1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axgcxCtrl1.OcxState")));
            this.axgcxCtrl1.Size = new System.Drawing.Size(350, 321);
            this.axgcxCtrl1.TabIndex = 1;
            // 
            // axgcxCtrl2
            // 
            this.axgcxCtrl2.Enabled = true;
            this.axgcxCtrl2.Location = new System.Drawing.Point(631, 121);
            this.axgcxCtrl2.Name = "axgcxCtrl2";
            this.axgcxCtrl2.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axgcxCtrl2.OcxState")));
            this.axgcxCtrl2.Size = new System.Drawing.Size(350, 321);
            this.axgcxCtrl2.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1206, 562);
            this.Controls.Add(this.axgcxCtrl2);
            this.Controls.Add(this.axgcxCtrl1);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "FFT";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.axgcxCtrl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.axgcxCtrl2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Button button1;
        private AxGCXLib.AxgcxCtrl axgcxCtrl1;
        private AxGCXLib.AxgcxCtrl axgcxCtrl2;


    }
}

