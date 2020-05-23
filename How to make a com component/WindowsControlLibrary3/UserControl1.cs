using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using PulseLabShop;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace WindowsControlLibrary3
{


	/// <summary>
	/// Summary description for UserControl1.
	/// </summary>
	public class UserControl1 : System.Windows.Forms.UserControl
	{
        [ComRegisterFunction]
        static void ComRegister(Type t) 
        {
            string keyName = @"CLSID\" + t.GUID.ToString("B");
            using( RegistryKey key =
                       Registry.ClassesRoot.OpenSubKey(keyName, true) ) 
            {
                key.CreateSubKey("Control").Close();
                using( RegistryKey subkey = key.CreateSubKey("MiscStatus") ) 
                {
                    using( RegistryKey subsubkey = subkey.CreateSubKey("1") ) 
                    {
                        subsubkey.SetValue("", "131457");
                    }
                }
                using( RegistryKey subkey = key.CreateSubKey("TypeLib") ) 
                {
                    Guid libid = Marshal.GetTypeLibGuidForAssembly(t.Assembly);
                    subkey.SetValue("", libid.ToString("B"));
                }
                using( RegistryKey subkey = key.CreateSubKey("Version") ) 
                {
                    Version ver = t.Assembly.GetName().Version;
                    string version =
                        string.Format("{0}.{1}",
                        ver.Major,
                        ver.Minor);
                    if( version == "0.0" ) version = "1.0";
                    subkey.SetValue("", version);
                }
            }
        }

        [ComUnregisterFunction]
        static void ComUnregister(Type t) 
        {
            // Delete entire CLSID\{clsid} subtree
            string keyName = @"CLSID\" + t.GUID.ToString("B");
            Registry.ClassesRoot.DeleteSubKeyTree(keyName);
        }

        private System.Windows.Forms.Button button1;
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;

		public UserControl1()
		{
			// This call is required by the Windows.Forms Form Designer.
			InitializeComponent();

			// TODO: Add any initialization after the InitComponent call

		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if( components != null )
					components.Dispose();
			}
			base.Dispose( disposing );
		}

		#region Component Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(40, 56);
            this.button1.Name = "button1";
            this.button1.TabIndex = 0;
            this.button1.Text = "button1";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // UserControl1
            // 
            this.Controls.Add(this.button1);
            this.Name = "UserControl1";
            this.ResumeLayout(false);

        }
		#endregion

        private void button1_Click(object sender, System.EventArgs e)
        {
            PulseLabShop.Application app = new PulseLabShop.Application();
            app.Start();
        }
	}
}
