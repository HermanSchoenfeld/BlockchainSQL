
namespace BlockchainSQL.Server {
	partial class ServiceNodeSettingsScreen {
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
			this._nodeSettingsControl = new BlockchainSQL.Server.Controls.ServiceNodeSettingsControl();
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
			this._groupBox.Size = new System.Drawing.Size(640, 234);
			this._groupBox.TabIndex = 0;
			this._groupBox.TabStop = false;
			this._groupBox.Text = "Trusted Node";
			//
			// _layoutPanel
			//
			this._layoutPanel.ColumnCount = 1;
			this._layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.Controls.Add(this._nodeSettingsControl, 0, 0);
			this._layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this._layoutPanel.Location = new System.Drawing.Point(10, 22);
			this._layoutPanel.Name = "_layoutPanel";
			this._layoutPanel.RowCount = 2;
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this._layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this._layoutPanel.Size = new System.Drawing.Size(620, 204);
			this._layoutPanel.TabIndex = 0;
			//
			// _nodeSettingsControl
			//
			this._nodeSettingsControl.Dock = System.Windows.Forms.DockStyle.Fill;
			this._nodeSettingsControl.Location = new System.Drawing.Point(0, 0);
			this._nodeSettingsControl.Margin = new System.Windows.Forms.Padding(0);
			this._nodeSettingsControl.MinimumSize = new System.Drawing.Size(0, 204);
			this._nodeSettingsControl.Model = null;
			this._nodeSettingsControl.Name = "_nodeSettingsControl";
			this._nodeSettingsControl.Size = new System.Drawing.Size(620, 204);
			this._nodeSettingsControl.TabIndex = 0;
			//
			// ServiceNodeSettingsScreen
			//
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this._groupBox);
			this.Name = "ServiceNodeSettingsScreen";
			this.Size = new System.Drawing.Size(640, 234);
			this._groupBox.ResumeLayout(false);
			this._layoutPanel.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox _groupBox;
		private System.Windows.Forms.TableLayoutPanel _layoutPanel;
		private Controls.ServiceNodeSettingsControl _nodeSettingsControl;
	}
}
