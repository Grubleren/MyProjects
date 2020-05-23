using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using PulseLabShop;

namespace TestNotify
{
	/// <summary>
	/// Summary description for Form1.
	/// </summary>
	public class Form1 : System.Windows.Forms.Form
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;

        private PulseLabShop.Application pulseApp;

		public Form1()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();

        pulseApp = new PulseLabShop.Application();
        pulseApp.Visible = true;
        pulseApp.Notify += new INotify_NotifyEventHandler(PulseAppEventHandler);


			//
			// TODO: Add any constructor code after InitializeComponent call
			//
		}
        
        private void PulseAppEventHandler(object o, int message)
        {
            // Do nothing, just handle event
        }

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if (components != null) 
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            // 
            // Form1
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.ClientSize = new System.Drawing.Size(292, 125);
            this.Name = "Form1";
            this.Text = "EventTest";

        }
		#endregion

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main() 
		{
			System.Windows.Forms.Application.Run(new Form1());
		}
	}
}
