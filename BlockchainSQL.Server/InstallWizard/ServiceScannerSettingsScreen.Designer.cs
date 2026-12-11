
namespace BlockchainSQL.Server {
	partial class ServiceScannerSettingsScreen {
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing) {
			if (disposing && (components != null)) {
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Component Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent() {
			this._groupBox = new System.Windows.Forms.GroupBox();
			this._layoutPanel = new System.Windows.Forms.TableLayoutPanel();
			this._scannerSettingsControl = new BlockchainSQL.Server.Controls.ServiceScannerSettingsControl();
			this._groupBox.SuspendLayout();
			this._layoutPanel.SuspendLayout();
			this.SuspendLayout();
			//
			// _groupBox
			//
			this._groupBox.Controls.Add(this._layoutPanel);
			this._groupBox.Dock = System.Windows.Forms.DockStyle.Fill;
			this._groupBox.Location = new System.Drawing.Point(0, 0);
			this._groupBox.Name = "_groupBox";
			this._groupBox.Padding = new System.Windows.Forms.Padding(10, 6, 10, 8);
			this._groupBox.Size = new System.Drawing.Size(640, 139);
			this._groupBox.TabIndex = 0;
			this._groupBox.TabStop = false;
			this._groupBox.Text = "Scanner";
			//
			// _layoutPanel
			//
			this._layoutPanel.ColumnCount = 1;
			this._layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.Controls.Add(this._scannerSettingsControl, 0, 0);
			this._layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._layoutPanel.Location = new System.Drawing.Point(10, 22);
			this._layoutPanel.Name = "_layoutPanel";
			this._layoutPanel.RowCount = 2;
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.Size = new System.Drawing.Size(620, 109);
			this._layoutPanel.TabIndex = 0;
			//
			// _scannerSettingsControl
			//
			this._scannerSettingsControl.Dock = System.Windows.Forms.DockStyle.Fill;
			this._scannerSettingsControl.Location = new System.Drawing.Point(0, 0);
			this._scannerSettingsControl.Margin = new System.Windows.Forms.Padding(0);
			this._scannerSettingsControl.MinimumSize = new System.Drawing.Size(0, 109);
			this._scannerSettingsControl.Model = null;
			this._scannerSettingsControl.Name = "_scannerSettingsControl";
			this._scannerSettingsControl.Size = new System.Drawing.Size(620, 109);
			this._scannerSettingsControl.TabIndex = 0;
			//
			// ServiceScannerSettingsScreen
			//
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this._groupBox);
			this.Name = "ServiceScannerSettingsScreen";
			this.Size = new System.Drawing.Size(640, 139);
			this._groupBox.ResumeLayout(false);
			this._layoutPanel.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox _groupBox;
		private System.Windows.Forms.TableLayoutPanel _layoutPanel;
		private Controls.ServiceScannerSettingsControl _scannerSettingsControl;
	}
}
