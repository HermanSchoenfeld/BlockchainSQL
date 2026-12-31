
namespace BlockchainSQL.Server {
	partial class WebSettingsScreen {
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
			this.components = new System.ComponentModel.Container();
			this._toolTip = new System.Windows.Forms.ToolTip(this.components);
			this._groupBox = new System.Windows.Forms.GroupBox();
			this._layoutPanel = new System.Windows.Forms.TableLayoutPanel();
			this._enableWebUICheckBox = new System.Windows.Forms.CheckBox();
			this._enableExplanationLabel = new System.Windows.Forms.Label();
			this._portLabel = new System.Windows.Forms.Label();
			this._portIntBox = new Sphere10.Framework.Windows.Forms.IntBox();
			this._portExplanationLabel = new System.Windows.Forms.Label();
			this._adminNameLabel = new System.Windows.Forms.Label();
			this._adminNameTextBox = new System.Windows.Forms.TextBox();
			this._adminPasswordLabel = new System.Windows.Forms.Label();
			this._adminPasswordTextBox = new System.Windows.Forms.TextBox();
			this._adminConfirmLabel = new System.Windows.Forms.Label();
			this._adminConfirmTextBox = new System.Windows.Forms.TextBox();
			this._adminExplanationLabel = new System.Windows.Forms.Label();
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
			this._groupBox.Size = new System.Drawing.Size(640, 301);
			this._groupBox.TabIndex = 0;
			this._groupBox.TabStop = false;
			this._groupBox.Text = "Web Explorer";
			this._toolTip.SetToolTip(this._groupBox, "The HTTP port requires the web user-interface to be enabled.");
			//
			// _layoutPanel
			//
			this._layoutPanel.ColumnCount = 1;
			this._layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.Controls.Add(this._enableWebUICheckBox, 0, 0);
			this._layoutPanel.Controls.Add(this._enableExplanationLabel, 0, 1);
			this._layoutPanel.Controls.Add(this._portLabel, 0, 2);
			this._layoutPanel.Controls.Add(this._portIntBox, 0, 3);
			this._layoutPanel.Controls.Add(this._portExplanationLabel, 0, 4);
			this._layoutPanel.Controls.Add(this._adminNameLabel, 0, 5);
			this._layoutPanel.Controls.Add(this._adminNameTextBox, 0, 6);
			this._layoutPanel.Controls.Add(this._adminPasswordLabel, 0, 7);
			this._layoutPanel.Controls.Add(this._adminPasswordTextBox, 0, 8);
			this._layoutPanel.Controls.Add(this._adminConfirmLabel, 0, 9);
			this._layoutPanel.Controls.Add(this._adminConfirmTextBox, 0, 10);
			this._layoutPanel.Controls.Add(this._adminExplanationLabel, 0, 11);
			this._layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._layoutPanel.Location = new System.Drawing.Point(10, 22);
			this._layoutPanel.Name = "_layoutPanel";
			this._layoutPanel.RowCount = 13;
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.Size = new System.Drawing.Size(620, 271);
			this._layoutPanel.TabIndex = 0;
			//
			// _enableWebUICheckBox
			//
			this._enableWebUICheckBox.AutoSize = true;
			this._enableWebUICheckBox.Location = new System.Drawing.Point(0, 0);
			this._enableWebUICheckBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
			this._enableWebUICheckBox.Name = "_enableWebUICheckBox";
			this._enableWebUICheckBox.Size = new System.Drawing.Size(232, 19);
			this._enableWebUICheckBox.TabIndex = 0;
			this._enableWebUICheckBox.Text = "Enable web user-interface (self-hosted)";
			this._enableWebUICheckBox.UseVisualStyleBackColor = true;
			this._enableWebUICheckBox.CheckedChanged += new System.EventHandler(this.EnableWebUICheckBox_CheckedChanged);
			//
			// _enableExplanationLabel
			//
			this._enableExplanationLabel.AutoSize = true;
			this._enableExplanationLabel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._enableExplanationLabel.ForeColor = System.Drawing.SystemColors.GrayText;
			this._enableExplanationLabel.Location = new System.Drawing.Point(18, 22);
			this._enableExplanationLabel.Margin = new System.Windows.Forms.Padding(18, 0, 0, 12);
			this._enableExplanationLabel.Name = "_enableExplanationLabel";
			this._enableExplanationLabel.Size = new System.Drawing.Size(602, 15);
			this._enableExplanationLabel.TabIndex = 1;
			this._enableExplanationLabel.Text = "The service hosts the web explorer. The next steps choose its two databases.";
			//
			// _portLabel
			//
			this._portLabel.AutoSize = true;
			this._portLabel.Location = new System.Drawing.Point(0, 49);
			this._portLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
			this._portLabel.Name = "_portLabel";
			this._portLabel.Size = new System.Drawing.Size(60, 15);
			this._portLabel.TabIndex = 2;
			this._portLabel.Text = "HTTP Port";
			//
			// _portIntBox
			//
			this._portIntBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this._portIntBox.Location = new System.Drawing.Point(0, 67);
			this._portIntBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
			this._portIntBox.Name = "_portIntBox";
			this._portIntBox.PlaceHolderText = "Port #";
			this._portIntBox.Size = new System.Drawing.Size(120, 23);
			this._portIntBox.TabIndex = 3;
			//
			// _portExplanationLabel
			//
			this._portExplanationLabel.AutoSize = true;
			this._portExplanationLabel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._portExplanationLabel.ForeColor = System.Drawing.SystemColors.GrayText;
			this._portExplanationLabel.Location = new System.Drawing.Point(0, 94);
			this._portExplanationLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
			this._portExplanationLabel.Name = "_portExplanationLabel";
			this._portExplanationLabel.Size = new System.Drawing.Size(620, 15);
			this._portExplanationLabel.TabIndex = 4;
			this._portExplanationLabel.Text = "The port the explorer listens on, such as 5000 for http://localhost:5000.";
			//
			// _adminNameLabel
			//
			this._adminNameLabel.AutoSize = true;
			this._adminNameLabel.Location = new System.Drawing.Point(0, 121);
			this._adminNameLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
			this._adminNameLabel.Name = "_adminNameLabel";
			this._adminNameLabel.Size = new System.Drawing.Size(115, 15);
			this._adminNameLabel.TabIndex = 5;
			this._adminNameLabel.Text = "Administrator Name";
			//
			// _adminNameTextBox
			//
			this._adminNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this._adminNameTextBox.Location = new System.Drawing.Point(0, 139);
			this._adminNameTextBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
			this._adminNameTextBox.Name = "_adminNameTextBox";
			this._adminNameTextBox.Size = new System.Drawing.Size(240, 23);
			this._adminNameTextBox.TabIndex = 6;
			//
			// _adminPasswordLabel
			//
			this._adminPasswordLabel.AutoSize = true;
			this._adminPasswordLabel.Location = new System.Drawing.Point(0, 166);
			this._adminPasswordLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
			this._adminPasswordLabel.Name = "_adminPasswordLabel";
			this._adminPasswordLabel.Size = new System.Drawing.Size(133, 15);
			this._adminPasswordLabel.TabIndex = 7;
			this._adminPasswordLabel.Text = "Administrator Password";
			//
			// _adminPasswordTextBox
			//
			this._adminPasswordTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this._adminPasswordTextBox.Location = new System.Drawing.Point(0, 184);
			this._adminPasswordTextBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
			this._adminPasswordTextBox.Name = "_adminPasswordTextBox";
			this._adminPasswordTextBox.Size = new System.Drawing.Size(240, 23);
			this._adminPasswordTextBox.TabIndex = 8;
			this._adminPasswordTextBox.UseSystemPasswordChar = true;
			//
			// _adminConfirmLabel
			//
			this._adminConfirmLabel.AutoSize = true;
			this._adminConfirmLabel.Location = new System.Drawing.Point(0, 211);
			this._adminConfirmLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
			this._adminConfirmLabel.Name = "_adminConfirmLabel";
			this._adminConfirmLabel.Size = new System.Drawing.Size(104, 15);
			this._adminConfirmLabel.TabIndex = 9;
			this._adminConfirmLabel.Text = "Confirm Password";
			//
			// _adminConfirmTextBox
			//
			this._adminConfirmTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this._adminConfirmTextBox.Location = new System.Drawing.Point(0, 229);
			this._adminConfirmTextBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
			this._adminConfirmTextBox.Name = "_adminConfirmTextBox";
			this._adminConfirmTextBox.Size = new System.Drawing.Size(240, 23);
			this._adminConfirmTextBox.TabIndex = 10;
			this._adminConfirmTextBox.UseSystemPasswordChar = true;
			//
			// _adminExplanationLabel
			//
			this._adminExplanationLabel.AutoSize = true;
			this._adminExplanationLabel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._adminExplanationLabel.ForeColor = System.Drawing.SystemColors.GrayText;
			this._adminExplanationLabel.Location = new System.Drawing.Point(0, 256);
			this._adminExplanationLabel.Margin = new System.Windows.Forms.Padding(0);
			this._adminExplanationLabel.Name = "_adminExplanationLabel";
			this._adminExplanationLabel.Size = new System.Drawing.Size(620, 15);
			this._adminExplanationLabel.TabIndex = 11;
			this._adminExplanationLabel.Text = "The administrator signs in to the web explorer to change its databases. At least 8 characters.";
			//
			// WebSettingsScreen
			//
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this._groupBox);
			this.Name = "WebSettingsScreen";
			this.Size = new System.Drawing.Size(640, 301);
			this._groupBox.ResumeLayout(false);
			this._layoutPanel.ResumeLayout(false);
			this._layoutPanel.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.ToolTip _toolTip;
		private System.Windows.Forms.GroupBox _groupBox;
		private System.Windows.Forms.TableLayoutPanel _layoutPanel;
		private System.Windows.Forms.CheckBox _enableWebUICheckBox;
		private System.Windows.Forms.Label _enableExplanationLabel;
		private System.Windows.Forms.Label _portLabel;
		private Sphere10.Framework.Windows.Forms.IntBox _portIntBox;
		private System.Windows.Forms.Label _portExplanationLabel;
		private System.Windows.Forms.Label _adminNameLabel;
		private System.Windows.Forms.TextBox _adminNameTextBox;
		private System.Windows.Forms.Label _adminPasswordLabel;
		private System.Windows.Forms.TextBox _adminPasswordTextBox;
		private System.Windows.Forms.Label _adminConfirmLabel;
		private System.Windows.Forms.TextBox _adminConfirmTextBox;
		private System.Windows.Forms.Label _adminExplanationLabel;
	}
}
