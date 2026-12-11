
namespace BlockchainSQL.Server {
	partial class InstallationDirectoryScreen {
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
			this._directoryLabel = new System.Windows.Forms.Label();
			this._pathSelector = new Sphere10.Framework.Windows.Forms.PathSelectorControl();
			this._createServiceFolderCheckBox = new System.Windows.Forms.CheckBox();
			this._installDirLabel = new System.Windows.Forms.Label();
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
			this._groupBox.Size = new System.Drawing.Size(640, 128);
			this._groupBox.TabIndex = 0;
			this._groupBox.TabStop = false;
			this._groupBox.Text = "Installation Directory";
			//
			// _layoutPanel
			//
			this._layoutPanel.ColumnCount = 1;
			this._layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.Controls.Add(this._directoryLabel, 0, 0);
			this._layoutPanel.Controls.Add(this._pathSelector, 0, 1);
			this._layoutPanel.Controls.Add(this._createServiceFolderCheckBox, 0, 2);
			this._layoutPanel.Controls.Add(this._installDirLabel, 0, 3);
			this._layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._layoutPanel.Location = new System.Drawing.Point(10, 22);
			this._layoutPanel.Name = "_layoutPanel";
			this._layoutPanel.RowCount = 5;
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.Size = new System.Drawing.Size(620, 98);
			this._layoutPanel.TabIndex = 0;
			//
			// _directoryLabel
			//
			this._directoryLabel.AutoSize = true;
			this._directoryLabel.Location = new System.Drawing.Point(0, 0);
			this._directoryLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
			this._directoryLabel.Name = "_directoryLabel";
			this._directoryLabel.Size = new System.Drawing.Size(55, 15);
			this._directoryLabel.TabIndex = 0;
			this._directoryLabel.Text = "Directory";
			//
			// _pathSelector
			//
			this._pathSelector.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
			this._pathSelector.Location = new System.Drawing.Point(0, 18);
			this._pathSelector.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
			this._pathSelector.Mode = Sphere10.Framework.Windows.Forms.PathSelectionMode.Folder;
			this._pathSelector.Name = "_pathSelector";
			this._pathSelector.Path = "";
			this._pathSelector.PlaceHolderText = "Select a directory (e.g. C:\\Program Files)";
			this._pathSelector.Size = new System.Drawing.Size(620, 30);
			this._pathSelector.TabIndex = 1;
			this._pathSelector.UpdateModelOnStateChanged = false;
			//
			// _createServiceFolderCheckBox
			//
			this._createServiceFolderCheckBox.AutoSize = true;
			this._createServiceFolderCheckBox.Checked = true;
			this._createServiceFolderCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
			this._createServiceFolderCheckBox.Location = new System.Drawing.Point(0, 54);
			this._createServiceFolderCheckBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 9);
			this._createServiceFolderCheckBox.Name = "_createServiceFolderCheckBox";
			this._createServiceFolderCheckBox.Size = new System.Drawing.Size(141, 19);
			this._createServiceFolderCheckBox.TabIndex = 2;
			this._createServiceFolderCheckBox.Text = "Create sub-folder \'{0}\'";
			this._createServiceFolderCheckBox.UseVisualStyleBackColor = true;
			//
			// _installDirLabel
			//
			this._installDirLabel.AutoSize = true;
			this._installDirLabel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._installDirLabel.ForeColor = System.Drawing.SystemColors.GrayText;
			this._installDirLabel.Location = new System.Drawing.Point(0, 82);
			this._installDirLabel.Margin = new System.Windows.Forms.Padding(0);
			this._installDirLabel.Name = "_installDirLabel";
			this._installDirLabel.Size = new System.Drawing.Size(620, 15);
			this._installDirLabel.TabIndex = 3;
			this._installDirLabel.Text = "Choose the folder to install the service in.";
			//
			// InstallationDirectoryScreen
			//
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this._groupBox);
			this.Name = "InstallationDirectoryScreen";
			this.Size = new System.Drawing.Size(640, 128);
			this._groupBox.ResumeLayout(false);
			this._layoutPanel.ResumeLayout(false);
			this._layoutPanel.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox _groupBox;
		private System.Windows.Forms.TableLayoutPanel _layoutPanel;
		private System.Windows.Forms.Label _directoryLabel;
		private Sphere10.Framework.Windows.Forms.PathSelectorControl _pathSelector;
		private System.Windows.Forms.CheckBox _createServiceFolderCheckBox;
		private System.Windows.Forms.Label _installDirLabel;
	}
}
