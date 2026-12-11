
namespace BlockchainSQL.Server {
	partial class InstallReviewScreen {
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
			this._detailsTextBox = new System.Windows.Forms.TextBox();
			this._startServiceCheckBox = new System.Windows.Forms.CheckBox();
			this._startServiceExplanationLabel = new System.Windows.Forms.Label();
			this._finishExplanationLabel = new System.Windows.Forms.Label();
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
			this._groupBox.Size = new System.Drawing.Size(640, 290);
			this._groupBox.TabIndex = 0;
			this._groupBox.TabStop = false;
			this._groupBox.Text = "Review Installation";
			//
			// _layoutPanel
			//
			this._layoutPanel.ColumnCount = 1;
			this._layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.Controls.Add(this._detailsTextBox, 0, 0);
			this._layoutPanel.Controls.Add(this._startServiceCheckBox, 0, 1);
			this._layoutPanel.Controls.Add(this._startServiceExplanationLabel, 0, 2);
			this._layoutPanel.Controls.Add(this._finishExplanationLabel, 0, 3);
			this._layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._layoutPanel.Location = new System.Drawing.Point(10, 22);
			this._layoutPanel.Name = "_layoutPanel";
			this._layoutPanel.RowCount = 4;
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.Size = new System.Drawing.Size(620, 260);
			this._layoutPanel.TabIndex = 0;
			//
			// _detailsTextBox
			//
			this._detailsTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
			this._detailsTextBox.Location = new System.Drawing.Point(0, 0);
			this._detailsTextBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
			this._detailsTextBox.Multiline = true;
			this._detailsTextBox.Name = "_detailsTextBox";
			this._detailsTextBox.ReadOnly = true;
			this._detailsTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this._detailsTextBox.Size = new System.Drawing.Size(620, 172);
			this._detailsTextBox.TabIndex = 0;
			//
			// _startServiceCheckBox
			//
			this._startServiceCheckBox.AutoSize = true;
			this._startServiceCheckBox.Checked = true;
			this._startServiceCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
			this._startServiceCheckBox.Location = new System.Drawing.Point(0, 182);
			this._startServiceCheckBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
			this._startServiceCheckBox.Name = "_startServiceCheckBox";
			this._startServiceCheckBox.Size = new System.Drawing.Size(250, 19);
			this._startServiceCheckBox.TabIndex = 1;
			this._startServiceCheckBox.Text = "Start Windows Service After Installation";
			this._startServiceCheckBox.UseVisualStyleBackColor = true;
			this._startServiceCheckBox.CheckedChanged += new System.EventHandler(this.StartServiceCheckBox_CheckedChanged);
			//
			// _startServiceExplanationLabel
			//
			this._startServiceExplanationLabel.AutoSize = true;
			this._startServiceExplanationLabel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._startServiceExplanationLabel.ForeColor = System.Drawing.SystemColors.GrayText;
			this._startServiceExplanationLabel.Location = new System.Drawing.Point(18, 204);
			this._startServiceExplanationLabel.Margin = new System.Windows.Forms.Padding(18, 0, 0, 10);
			this._startServiceExplanationLabel.Name = "_startServiceExplanationLabel";
			this._startServiceExplanationLabel.Size = new System.Drawing.Size(602, 15);
			this._startServiceExplanationLabel.TabIndex = 2;
			this._startServiceExplanationLabel.Text = "Starts the BlockchainSQL Windows Service as soon as it is installed.";
			//
			// _finishExplanationLabel
			//
			this._finishExplanationLabel.AutoSize = true;
			this._finishExplanationLabel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._finishExplanationLabel.ForeColor = System.Drawing.SystemColors.GrayText;
			this._finishExplanationLabel.Location = new System.Drawing.Point(0, 229);
			this._finishExplanationLabel.Margin = new System.Windows.Forms.Padding(0);
			this._finishExplanationLabel.Name = "_finishExplanationLabel";
			this._finishExplanationLabel.Size = new System.Drawing.Size(620, 15);
			this._finishExplanationLabel.TabIndex = 3;
			this._finishExplanationLabel.Text = "Install sets up the service with these settings. Cancel installs nothing.";
			//
			// InstallReviewScreen
			//
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this._groupBox);
			this.Name = "InstallReviewScreen";
			this.Size = new System.Drawing.Size(640, 290);
			this._groupBox.ResumeLayout(false);
			this._layoutPanel.ResumeLayout(false);
			this._layoutPanel.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox _groupBox;
		private System.Windows.Forms.TableLayoutPanel _layoutPanel;
		private System.Windows.Forms.TextBox _detailsTextBox;
		private System.Windows.Forms.CheckBox _startServiceCheckBox;
		private System.Windows.Forms.Label _startServiceExplanationLabel;
		private System.Windows.Forms.Label _finishExplanationLabel;
	}
}
