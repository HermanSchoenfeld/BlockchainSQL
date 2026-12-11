
namespace BlockchainSQL.Server.Controls {
	partial class ServiceScannerSettingsControl {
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
			this._storeScriptDataCheckBox = new System.Windows.Forms.CheckBox();
			this._storeScriptDataExplanationLabel = new System.Windows.Forms.Label();
			this._maxMemoryLabel = new System.Windows.Forms.Label();
			this._maxMemoryIntBox = new Sphere10.Framework.Windows.Forms.IntBox();
			this._maxMemoryExplanationLabel = new System.Windows.Forms.Label();
			this._layoutPanel.SuspendLayout();
			this.SuspendLayout();
			//
			// _layoutPanel
			//
			this._layoutPanel.ColumnCount = 1;
			this._layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.Controls.Add(this._storeScriptDataCheckBox, 0, 0);
			this._layoutPanel.Controls.Add(this._storeScriptDataExplanationLabel, 0, 1);
			this._layoutPanel.Controls.Add(this._maxMemoryLabel, 0, 2);
			this._layoutPanel.Controls.Add(this._maxMemoryIntBox, 0, 3);
			this._layoutPanel.Controls.Add(this._maxMemoryExplanationLabel, 0, 4);
			this._layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._layoutPanel.Location = new System.Drawing.Point(0, 0);
			this._layoutPanel.Margin = new System.Windows.Forms.Padding(0);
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
			// _storeScriptDataCheckBox
			//
			this._storeScriptDataCheckBox.AutoSize = true;
			this._storeScriptDataCheckBox.Location = new System.Drawing.Point(0, 0);
			this._storeScriptDataCheckBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
			this._storeScriptDataCheckBox.Name = "_storeScriptDataCheckBox";
			this._storeScriptDataCheckBox.Size = new System.Drawing.Size(164, 19);
			this._storeScriptDataCheckBox.TabIndex = 0;
			this._storeScriptDataCheckBox.Text = "Save Script Instructions";
			this._storeScriptDataCheckBox.UseVisualStyleBackColor = true;
			//
			// _storeScriptDataExplanationLabel
			//
			this._storeScriptDataExplanationLabel.AutoSize = true;
			this._storeScriptDataExplanationLabel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._storeScriptDataExplanationLabel.ForeColor = System.Drawing.SystemColors.GrayText;
			this._storeScriptDataExplanationLabel.Location = new System.Drawing.Point(18, 22);
			this._storeScriptDataExplanationLabel.Margin = new System.Windows.Forms.Padding(18, 0, 0, 12);
			this._storeScriptDataExplanationLabel.Name = "_storeScriptDataExplanationLabel";
			this._storeScriptDataExplanationLabel.Size = new System.Drawing.Size(602, 15);
			this._storeScriptDataExplanationLabel.TabIndex = 1;
			this._storeScriptDataExplanationLabel.Text = "Warning: results in a much larger database and a very slow initial build.";
			//
			// _maxMemoryLabel
			//
			this._maxMemoryLabel.AutoSize = true;
			this._maxMemoryLabel.Location = new System.Drawing.Point(0, 49);
			this._maxMemoryLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
			this._maxMemoryLabel.Name = "_maxMemoryLabel";
			this._maxMemoryLabel.Size = new System.Drawing.Size(81, 15);
			this._maxMemoryLabel.TabIndex = 2;
			this._maxMemoryLabel.Text = "Memory (MB)";
			//
			// _maxMemoryIntBox
			//
			this._maxMemoryIntBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this._maxMemoryIntBox.Location = new System.Drawing.Point(0, 67);
			this._maxMemoryIntBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
			this._maxMemoryIntBox.Name = "_maxMemoryIntBox";
			this._maxMemoryIntBox.PlaceHolderText = "Megabytes";
			this._maxMemoryIntBox.Size = new System.Drawing.Size(120, 23);
			this._maxMemoryIntBox.TabIndex = 3;
			//
			// _maxMemoryExplanationLabel
			//
			this._maxMemoryExplanationLabel.AutoSize = true;
			this._maxMemoryExplanationLabel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._maxMemoryExplanationLabel.ForeColor = System.Drawing.SystemColors.GrayText;
			this._maxMemoryExplanationLabel.Location = new System.Drawing.Point(0, 94);
			this._maxMemoryExplanationLabel.Margin = new System.Windows.Forms.Padding(0);
			this._maxMemoryExplanationLabel.Name = "_maxMemoryExplanationLabel";
			this._maxMemoryExplanationLabel.Size = new System.Drawing.Size(620, 15);
			this._maxMemoryExplanationLabel.TabIndex = 4;
			this._maxMemoryExplanationLabel.Text = "The maximum memory to allocate in processing buffers.";
			//
			// ServiceScannerSettingsControl
			//
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this._layoutPanel);
			this.Margin = new System.Windows.Forms.Padding(0);
			this.Name = "ServiceScannerSettingsControl";
			this.Size = new System.Drawing.Size(620, 109);
			this._layoutPanel.ResumeLayout(false);
			this._layoutPanel.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.TableLayoutPanel _layoutPanel;
		private System.Windows.Forms.CheckBox _storeScriptDataCheckBox;
		private System.Windows.Forms.Label _storeScriptDataExplanationLabel;
		private System.Windows.Forms.Label _maxMemoryLabel;
		private Sphere10.Framework.Windows.Forms.IntBox _maxMemoryIntBox;
		private System.Windows.Forms.Label _maxMemoryExplanationLabel;
	}
}
