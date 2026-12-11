
namespace BlockchainSQL.Server {
	partial class WebDatabaseScreen {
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
			this._webDatabaseConnectionPanel = new Sphere10.Framework.Windows.Forms.DatabaseConnectionPanel();
			this._buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
			this._generateWebDatabaseButton = new System.Windows.Forms.Button();
			this._testWebDatabaseButton = new System.Windows.Forms.Button();
			this._loadingCircle = new Sphere10.Framework.Windows.Forms.LoadingCircle();
			this._databaseExplanationLabel = new System.Windows.Forms.Label();
			this._groupBox.SuspendLayout();
			this._layoutPanel.SuspendLayout();
			this._buttonPanel.SuspendLayout();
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
			this._groupBox.Text = "Web Database";
			//
			// _layoutPanel
			//
			this._layoutPanel.ColumnCount = 1;
			this._layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.Controls.Add(this._webDatabaseConnectionPanel, 0, 0);
			this._layoutPanel.Controls.Add(this._buttonPanel, 0, 1);
			this._layoutPanel.Controls.Add(this._databaseExplanationLabel, 0, 2);
			this._layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._layoutPanel.Location = new System.Drawing.Point(10, 22);
			this._layoutPanel.Name = "_layoutPanel";
			this._layoutPanel.RowCount = 4;
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.Size = new System.Drawing.Size(620, 277);
			this._layoutPanel.TabIndex = 0;
			//
			// _webDatabaseConnectionPanel
			//
			this._webDatabaseConnectionPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._webDatabaseConnectionPanel.Location = new System.Drawing.Point(0, 0);
			this._webDatabaseConnectionPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
			this._webDatabaseConnectionPanel.MinimumSize = new System.Drawing.Size(0, 222);
			this._webDatabaseConnectionPanel.Name = "_webDatabaseConnectionPanel";
			this._webDatabaseConnectionPanel.Size = new System.Drawing.Size(620, 222);
			this._webDatabaseConnectionPanel.TabIndex = 0;
			//
			// _buttonPanel
			//
			this._buttonPanel.Anchor = System.Windows.Forms.AnchorStyles.Right;
			this._buttonPanel.AutoSize = true;
			this._buttonPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this._buttonPanel.Controls.Add(this._generateWebDatabaseButton);
			this._buttonPanel.Controls.Add(this._testWebDatabaseButton);
			this._buttonPanel.Controls.Add(this._loadingCircle);
			this._buttonPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
			this._buttonPanel.Location = new System.Drawing.Point(331, 228);
			this._buttonPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 7);
			this._buttonPanel.Name = "_buttonPanel";
			this._buttonPanel.Size = new System.Drawing.Size(289, 27);
			this._buttonPanel.TabIndex = 1;
			this._buttonPanel.WrapContents = false;
			//
			// _generateWebDatabaseButton
			//
			this._generateWebDatabaseButton.AutoSize = true;
			this._generateWebDatabaseButton.Location = new System.Drawing.Point(164, 0);
			this._generateWebDatabaseButton.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
			this._generateWebDatabaseButton.MinimumSize = new System.Drawing.Size(125, 27);
			this._generateWebDatabaseButton.Name = "_generateWebDatabaseButton";
			this._generateWebDatabaseButton.Size = new System.Drawing.Size(125, 27);
			this._generateWebDatabaseButton.TabIndex = 1;
			this._generateWebDatabaseButton.Text = "Generate Database";
			this._generateWebDatabaseButton.UseVisualStyleBackColor = true;
			this._generateWebDatabaseButton.Click += new System.EventHandler(this.GenerateWebDatabaseButton_Click);
			//
			// _testWebDatabaseButton
			//
			this._testWebDatabaseButton.AutoSize = true;
			this._testWebDatabaseButton.Location = new System.Drawing.Point(33, 0);
			this._testWebDatabaseButton.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
			this._testWebDatabaseButton.MinimumSize = new System.Drawing.Size(125, 27);
			this._testWebDatabaseButton.Name = "_testWebDatabaseButton";
			this._testWebDatabaseButton.Size = new System.Drawing.Size(125, 27);
			this._testWebDatabaseButton.TabIndex = 0;
			this._testWebDatabaseButton.Text = "Test Connection";
			this._testWebDatabaseButton.UseVisualStyleBackColor = true;
			this._testWebDatabaseButton.Click += new System.EventHandler(this.TestWebDatabaseButton_Click);
			//
			// _loadingCircle
			//
			this._loadingCircle.Active = false;
			this._loadingCircle.BackColor = System.Drawing.Color.Transparent;
			this._loadingCircle.Color = System.Drawing.Color.DarkGray;
			this._loadingCircle.InnerCircleRadius = 5;
			this._loadingCircle.Location = new System.Drawing.Point(0, 0);
			this._loadingCircle.Margin = new System.Windows.Forms.Padding(0);
			this._loadingCircle.Name = "_loadingCircle";
			this._loadingCircle.NumberSpoke = 12;
			this._loadingCircle.OuterCircleRadius = 11;
			this._loadingCircle.RotationSpeed = 100;
			this._loadingCircle.Size = new System.Drawing.Size(27, 27);
			this._loadingCircle.SpokeThickness = 2;
			this._loadingCircle.StylePreset = Sphere10.Framework.Windows.Forms.LoadingCircle.StylePresets.MacOSX;
			this._loadingCircle.TabIndex = 2;
			this._loadingCircle.Text = "_loadingCircle";
			this._loadingCircle.Visible = false;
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
			this._databaseExplanationLabel.TabIndex = 2;
			this._databaseExplanationLabel.Text = "The web explorer\'s own database. Generate Database creates it on the server.";
			//
			// WebDatabaseScreen
			//
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this._groupBox);
			this.Name = "WebDatabaseScreen";
			this.Size = new System.Drawing.Size(640, 307);
			this._groupBox.ResumeLayout(false);
			this._layoutPanel.ResumeLayout(false);
			this._layoutPanel.PerformLayout();
			this._buttonPanel.ResumeLayout(false);
			this._buttonPanel.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox _groupBox;
		private System.Windows.Forms.TableLayoutPanel _layoutPanel;
		private Sphere10.Framework.Windows.Forms.DatabaseConnectionPanel _webDatabaseConnectionPanel;
		private System.Windows.Forms.FlowLayoutPanel _buttonPanel;
		private System.Windows.Forms.Button _generateWebDatabaseButton;
		private System.Windows.Forms.Button _testWebDatabaseButton;
		private Sphere10.Framework.Windows.Forms.LoadingCircle _loadingCircle;
		private System.Windows.Forms.Label _databaseExplanationLabel;
	}
}
