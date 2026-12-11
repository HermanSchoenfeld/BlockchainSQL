
namespace BlockchainSQL.Server {
	partial class WebBlockchainDatabaseScreen {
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
			this._blockchainDatabaseSettingsControl = new BlockchainSQL.Server.ServiceDatabaseSettingsControl();
			this._databaseExplanationLabel = new System.Windows.Forms.Label();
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
			this._groupBox.Size = new System.Drawing.Size(640, 307);
			this._groupBox.TabIndex = 0;
			this._groupBox.TabStop = false;
			this._groupBox.Text = "Web Explorer Blockchain Database";
			//
			// _layoutPanel
			//
			this._layoutPanel.ColumnCount = 1;
			this._layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.Controls.Add(this._blockchainDatabaseSettingsControl, 0, 0);
			this._layoutPanel.Controls.Add(this._databaseExplanationLabel, 0, 1);
			this._layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._layoutPanel.Location = new System.Drawing.Point(10, 22);
			this._layoutPanel.Name = "_layoutPanel";
			this._layoutPanel.RowCount = 3;
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.Size = new System.Drawing.Size(620, 277);
			this._layoutPanel.TabIndex = 0;
			//
			// _blockchainDatabaseSettingsControl
			//
			this._blockchainDatabaseSettingsControl.Dock = System.Windows.Forms.DockStyle.Fill;
			this._blockchainDatabaseSettingsControl.Location = new System.Drawing.Point(0, 0);
			this._blockchainDatabaseSettingsControl.Margin = new System.Windows.Forms.Padding(0);
			this._blockchainDatabaseSettingsControl.MinimumSize = new System.Drawing.Size(0, 262);
			this._blockchainDatabaseSettingsControl.Model = null;
			this._blockchainDatabaseSettingsControl.Name = "_blockchainDatabaseSettingsControl";
			this._blockchainDatabaseSettingsControl.Size = new System.Drawing.Size(620, 262);
			this._blockchainDatabaseSettingsControl.TabIndex = 0;
			//
			// _databaseExplanationLabel
			//
			this._databaseExplanationLabel.AutoSize = true;
			this._databaseExplanationLabel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._databaseExplanationLabel.ForeColor = System.Drawing.SystemColors.GrayText;
			this._databaseExplanationLabel.Location = new System.Drawing.Point(0, 262);
			this._databaseExplanationLabel.Margin = new System.Windows.Forms.Padding(0);
			this._databaseExplanationLabel.Name = "_databaseExplanationLabel";
			this._databaseExplanationLabel.Size = new System.Drawing.Size(620, 15);
			this._databaseExplanationLabel.TabIndex = 1;
			this._databaseExplanationLabel.Text = "The blockchain database the explorer reads; the service\'s own by default.";
			//
			// WebBlockchainDatabaseScreen
			//
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this._groupBox);
			this.Name = "WebBlockchainDatabaseScreen";
			this.Size = new System.Drawing.Size(640, 307);
			this._groupBox.ResumeLayout(false);
			this._layoutPanel.ResumeLayout(false);
			this._layoutPanel.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox _groupBox;
		private System.Windows.Forms.TableLayoutPanel _layoutPanel;
		private ServiceDatabaseSettingsControl _blockchainDatabaseSettingsControl;
		private System.Windows.Forms.Label _databaseExplanationLabel;
	}
}
