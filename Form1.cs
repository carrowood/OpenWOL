// Much of this code is based on a console app found here:
// http://cheeso.members.winisp.net/srcview.aspx?file=wakeup.cs
// Many thanks to the original uthor.

using System; 
using System.Net; 
using System.Net.Sockets;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;

namespace OpenWOL
{

	public class Form1 : System.Windows.Forms.Form
	{
		private System.Windows.Forms.Button btnGo;
		private System.Windows.Forms.Label lblMACAddresses;
		private System.Windows.Forms.TextBox txtMACAddresses;
		private System.Windows.Forms.Label labelInstructions;

		public const int MAC_ADDR_BYTES= 6;

		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;

		public Form1()
		{
			InitializeComponent();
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
			this.lblMACAddresses = new System.Windows.Forms.Label();
			this.txtMACAddresses = new System.Windows.Forms.TextBox();
			this.btnGo = new System.Windows.Forms.Button();
			this.labelInstructions = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblMACAddresses
			// 
			this.lblMACAddresses.Location = new System.Drawing.Point(16, 16);
			this.lblMACAddresses.Name = "lblMACAddresses";
			this.lblMACAddresses.TabIndex = 0;
			this.lblMACAddresses.Text = "MAC Address:";
			// 
			// txtMACAddresses
			// 
			this.txtMACAddresses.Location = new System.Drawing.Point(128, 16);
			this.txtMACAddresses.MaxLength = 17;
			this.txtMACAddresses.Name = "txtMACAddresses";
			this.txtMACAddresses.Size = new System.Drawing.Size(128, 20);
			this.txtMACAddresses.TabIndex = 1;
			this.txtMACAddresses.Text = "";
			this.txtMACAddresses.TextChanged += new System.EventHandler(this.txtMACAddresses_TextChanged);
			// 
			// btnGo
			// 
			this.btnGo.Enabled = false;
			this.btnGo.Location = new System.Drawing.Point(139, 80);
			this.btnGo.Name = "btnGo";
			this.btnGo.TabIndex = 2;
			this.btnGo.Text = "Go!";
			this.btnGo.Click += new System.EventHandler(this.btnGo_Click);
			// 
			// labelInstructions
			// 
			this.labelInstructions.Location = new System.Drawing.Point(16, 48);
			this.labelInstructions.Name = "labelInstructions";
			this.labelInstructions.Size = new System.Drawing.Size(328, 24);
			this.labelInstructions.TabIndex = 3;
			this.labelInstructions.Text = "Enter a MAC address (like 00:d0:59:12:0f:16) and press \"Go!\"";
			// 
			// Form1
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.ClientSize = new System.Drawing.Size(352, 109);
			this.Controls.Add(this.labelInstructions);
			this.Controls.Add(this.btnGo);
			this.Controls.Add(this.txtMACAddresses);
			this.Controls.Add(this.lblMACAddresses);
			this.Name = "Form1";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "OpenWOL";
			this.ResumeLayout(false);

		}
		#endregion

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main() 
		{
			Application.Run(new Form1());
		}

		private void txtMACAddresses_TextChanged(object sender, System.EventArgs e) {
			btnGo.Enabled = txtMACAddresses.Text.Trim().Length == 17;
		}

		private void btnGo_Click(object sender, System.EventArgs e) {
			if(IsValidMACAddress(txtMACAddresses.Text.Trim())){
				Cursor startCursor = Cursor.Current;
				try{
					Cursor.Current = Cursors.WaitCursor;
					Wakeup(txtMACAddresses.Text.Trim());
				}catch(Exception ex){
					ExceptionDialog dialog = new ExceptionDialog(ex);
					dialog.ShowDialog();
				}finally{
					Cursor.Current = startCursor;
				}
			}else{
				MessageBox.Show(this,"Invalid MAC Address; Please check your format and try again.","Error",MessageBoxButtons.OK);
			}
		}

		public static void Wakeup(string mac) { 
			Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp ); 
			socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Broadcast, 1); 
			byte[] message= GetMagicPacket(mac); 
			IPEndPoint iep = new IPEndPoint(IPAddress.Broadcast, 0x2fff); 
			socket.SendTo(message,iep); 
		}

		/// <remarks>  
		/// Constructs and returns a magic packet for the given MAC address. 
		/// A Magic Packet is 6 bytes of FF followed by the MAC address 16 times. 
		/// </remarks>  
		public static byte[] GetMagicPacket(string macaddr) { 
			if (! IsValidMACAddress(macaddr) ) throw(new Exception("Bad MAC Addr.")); 

			byte[] packet = new byte[6 + 16 * MAC_ADDR_BYTES]; 
			int i,j; 
			string[] bytes= macaddr.Split(new char[] {':',',',';'}); 
			byte[] macbytes= new byte[6]; 

			for (i=0; i < 6; i++) { 
				packet[i]=0xff; string b= bytes[i]; 
				if (b.StartsWith("0x")) b= b.Substring(2,2); 
				macbytes[i]= (byte) Int32.Parse(b, System.Globalization.NumberStyles.HexNumber); 
			} 

			for (j=0; j < 16; j++) { 
				for (i=0; i < 6; i++) 
					packet[j*6+i]=macbytes[i]; 
			} return packet; 
		}

		private static bool IsValidMACAddress(string address){
			bool isValid = true;
			string[] bytes= address.Split(new char[] {':',',',';'}); 
			if (bytes.Length != 6) isValid = false;
 
			return isValid;
		}

	}
}
