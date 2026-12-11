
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
			this._layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._layoutPanel.Location = new System.Drawing.Point(10, 22);
			this._layoutPanel.Name = "_layoutPanel";
			this._layoutPanel.RowCount = 6;
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.Size = new System.Drawing.Size(620, 109);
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
			this._portExplanationLabel.Margin = new System.Windows.Forms.Padding(0);
			this._portExplanationLabel.Name = "_portExplanationLabel";
			this._portExplanationLabel.Size = new System.Drawing.Size(620, 15);
			this._portExplanationLabel.TabIndex = 4;
			this._portExplanationLabel.Text = "The port the explorer listens on, such as 5000 for http://localhost:5000.";
			//
			// WebSettingsScreen
			//
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this._groupBox);
			this.Name = "WebSettingsScreen";
			this.Size = new System.Drawing.Size(640, 139);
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
	}
}
