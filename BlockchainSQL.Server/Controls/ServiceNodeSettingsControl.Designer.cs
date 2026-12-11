
namespace BlockchainSQL.Server.Controls {
	partial class ServiceNodeSettingsControl {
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
			this._layoutPanel = new System.Windows.Forms.TableLayoutPanel();
			this._ipLabel = new System.Windows.Forms.Label();
			this._ipTextBox = new Sphere10.Framework.Windows.Forms.TextBoxEx();
			this._ipExplanationLabel = new System.Windows.Forms.Label();
			this._portLabel = new System.Windows.Forms.Label();
			this._portIntBox = new Sphere10.Framework.Windows.Forms.IntBox();
			this._portExplanationLabel = new System.Windows.Forms.Label();
			this._pollRateLabel = new System.Windows.Forms.Label();
			this._pollRateIntBox = new Sphere10.Framework.Windows.Forms.IntBox();
			this._pollRateExplanationLabel = new System.Windows.Forms.Label();
			this._layoutPanel.SuspendLayout();
			this.SuspendLayout();
			//
			// _layoutPanel
			//
			this._layoutPanel.ColumnCount = 1;
			this._layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.Controls.Add(this._ipLabel, 0, 0);
			this._layoutPanel.Controls.Add(this._ipTextBox, 0, 1);
			this._layoutPanel.Controls.Add(this._ipExplanationLabel, 0, 2);
			this._layoutPanel.Controls.Add(this._portLabel, 0, 3);
			this._layoutPanel.Controls.Add(this._portIntBox, 0, 4);
			this._layoutPanel.Controls.Add(this._portExplanationLabel, 0, 5);
			this._layoutPanel.Controls.Add(this._pollRateLabel, 0, 6);
			this._layoutPanel.Controls.Add(this._pollRateIntBox, 0, 7);
			this._layoutPanel.Controls.Add(this._pollRateExplanationLabel, 0, 8);
			this._layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._layoutPanel.Location = new System.Drawing.Point(0, 0);
			this._layoutPanel.Margin = new System.Windows.Forms.Padding(0);
			this._layoutPanel.Name = "_layoutPanel";
			this._layoutPanel.RowCount = 10;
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
			this._layoutPanel.Size = new System.Drawing.Size(620, 204);
			this._layoutPanel.TabIndex = 0;
			//
			// _ipLabel
			//
			this._ipLabel.AutoSize = true;
			this._ipLabel.Location = new System.Drawing.Point(0, 0);
			this._ipLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
			this._ipLabel.Name = "_ipLabel";
			this._ipLabel.Size = new System.Drawing.Size(90, 15);
			this._ipLabel.TabIndex = 0;
			this._ipLabel.Text = "Trusted Node IP";
			//
			// _ipTextBox
			//
			this._ipTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
			this._ipTextBox.Location = new System.Drawing.Point(0, 18);
			this._ipTextBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
			this._ipTextBox.Name = "_ipTextBox";
			this._ipTextBox.PlaceHolderText = "Enter IP address of your trusted Bitcoin Core (BTC) node";
			this._ipTextBox.Size = new System.Drawing.Size(620, 23);
			this._ipTextBox.TabIndex = 1;
			//
			// _ipExplanationLabel
			//
			this._ipExplanationLabel.AutoSize = true;
			this._ipExplanationLabel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._ipExplanationLabel.ForeColor = System.Drawing.SystemColors.GrayText;
			this._ipExplanationLabel.Location = new System.Drawing.Point(0, 45);
			this._ipExplanationLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
			this._ipExplanationLabel.Name = "_ipExplanationLabel";
			this._ipExplanationLabel.Size = new System.Drawing.Size(620, 15);
			this._ipExplanationLabel.TabIndex = 2;
			this._ipExplanationLabel.Text = "An IPv4 or IPv6 address, such as 127.0.0.1 for a node on this computer.";
			//
			// _portLabel
			//
			this._portLabel.AutoSize = true;
			this._portLabel.Location = new System.Drawing.Point(0, 72);
			this._portLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
			this._portLabel.Name = "_portLabel";
			this._portLabel.Size = new System.Drawing.Size(102, 15);
			this._portLabel.TabIndex = 3;
			this._portLabel.Text = "Trusted Node Port";
			//
			// _portIntBox
			//
			this._portIntBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this._portIntBox.Location = new System.Drawing.Point(0, 90);
			this._portIntBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
			this._portIntBox.Name = "_portIntBox";
			this._portIntBox.PlaceHolderText = "Port number";
			this._portIntBox.Size = new System.Drawing.Size(120, 23);
			this._portIntBox.TabIndex = 4;
			//
			// _portExplanationLabel
			//
			this._portExplanationLabel.AutoSize = true;
			this._portExplanationLabel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._portExplanationLabel.ForeColor = System.Drawing.SystemColors.GrayText;
			this._portExplanationLabel.Location = new System.Drawing.Point(0, 117);
			this._portExplanationLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
			this._portExplanationLabel.Name = "_portExplanationLabel";
			this._portExplanationLabel.Size = new System.Drawing.Size(620, 15);
			this._portExplanationLabel.TabIndex = 5;
			this._portExplanationLabel.Text = "The node\'s port, from 0 to 65535. Bitcoin Core listens on 8333.";
			//
			// _pollRateLabel
			//
			this._pollRateLabel.AutoSize = true;
			this._pollRateLabel.Location = new System.Drawing.Point(0, 144);
			this._pollRateLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
			this._pollRateLabel.Name = "_pollRateLabel";
			this._pollRateLabel.Size = new System.Drawing.Size(145, 15);
			this._pollRateLabel.TabIndex = 6;
			this._pollRateLabel.Text = "Node Poll Rate (Seconds)";
			//
			// _pollRateIntBox
			//
			this._pollRateIntBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this._pollRateIntBox.Location = new System.Drawing.Point(0, 162);
			this._pollRateIntBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
			this._pollRateIntBox.Name = "_pollRateIntBox";
			this._pollRateIntBox.PlaceHolderText = "Seconds";
			this._pollRateIntBox.Size = new System.Drawing.Size(120, 23);
			this._pollRateIntBox.TabIndex = 7;
			//
			// _pollRateExplanationLabel
			//
			this._pollRateExplanationLabel.AutoSize = true;
			this._pollRateExplanationLabel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._pollRateExplanationLabel.ForeColor = System.Drawing.SystemColors.GrayText;
			this._pollRateExplanationLabel.Location = new System.Drawing.Point(0, 189);
			this._pollRateExplanationLabel.Margin = new System.Windows.Forms.Padding(0);
			this._pollRateExplanationLabel.Name = "_pollRateExplanationLabel";
			this._pollRateExplanationLabel.Size = new System.Drawing.Size(620, 15);
			this._pollRateExplanationLabel.TabIndex = 8;
			this._pollRateExplanationLabel.Text = "How often to poll the node for block updates, from 1 to 1000 seconds.";
			//
			// ServiceNodeSettingsControl
			//
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this._layoutPanel);
			this.Margin = new System.Windows.Forms.Padding(0);
			this.Name = "ServiceNodeSettingsControl";
			this.Size = new System.Drawing.Size(620, 204);
			this._layoutPanel.ResumeLayout(false);
			this._layoutPanel.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.TableLayoutPanel _layoutPanel;
		private System.Windows.Forms.Label _ipLabel;
		private Sphere10.Framework.Windows.Forms.TextBoxEx _ipTextBox;
		private System.Windows.Forms.Label _ipExplanationLabel;
		private System.Windows.Forms.Label _portLabel;
		private Sphere10.Framework.Windows.Forms.IntBox _portIntBox;
		private System.Windows.Forms.Label _portExplanationLabel;
		private System.Windows.Forms.Label _pollRateLabel;
		private Sphere10.Framework.Windows.Forms.IntBox _pollRateIntBox;
		private System.Windows.Forms.Label _pollRateExplanationLabel;
	}
}
