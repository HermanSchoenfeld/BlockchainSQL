// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Sphere10.Framework.Windows.Forms;

namespace BlockchainSQL.Server {
	/// <summary>
	/// Concrete nongeneric base of the install wizard's steps, so the WinForms designer can open each of them (it cannot open a step whose base
	/// is generic). Each step is one group box docked to fill the step, holding a table layout, and measures itself as that layout's content at
	/// the wizard's width.
	/// </summary>
	public class InstallWizardScreenBase : WinFormsWizardScreen<InstallWizardModel> {
		/// <summary>A step publishes its input to the model only in OnNext, after Validate accepts it.</summary>
		public InstallWizardScreenBase() => UpdateModelOnStateChanged = false;

		/// <summary>
		/// The group box's caption and borders plus its table layout's preferred height at <paramref name="width"/>. The layout measures an
		/// AutoSize control by its preferred size and any other control by its current size, so a settings control of this product that lays
		/// its fields out in a table layout of its own is first made as tall as those fields need at the width it gets. A Framework control, such
		/// as a database connection panel, keeps the height its MinimumSize gives it.
		/// </summary>
		public override int? MeasureHeight(int width) {
			var group = Controls.OfType<GroupBox>().SingleOrDefault();
			var layout = group?.Controls.OfType<TableLayoutPanel>().SingleOrDefault();
			if (layout == null)
				return null;
			var display = group.DisplayRectangle;
			var chrome = new Size(group.Width - display.Width, group.Height - display.Height);
			var layoutWidth = width - Padding.Horizontal - chrome.Width;
			foreach (var composed in layout.Controls.OfType<UserControl>().Where(control => control.GetType().Assembly == typeof(InstallWizardScreenBase).Assembly))
				FitToFields(composed, layoutWidth - layout.Padding.Horizontal - composed.Margin.Horizontal);
			return Padding.Vertical + chrome.Height + layout.GetPreferredSize(new Size(layoutWidth, 0)).Height;
		}

		// Its fields' preferred height at the width, measured from the control's own docked table layout, sets the control's height.
		private static void FitToFields(UserControl composed, int width) {
			var fields = composed.Controls.OfType<TableLayoutPanel>().SingleOrDefault(panel => panel.Dock == DockStyle.Fill);
			if (fields == null)
				return;
			var border = composed.Size - composed.ClientSize + new Size(composed.Padding.Horizontal, composed.Padding.Vertical);
			var height = fields.GetPreferredSize(new Size(width - border.Width, 0)).Height + border.Height;
			composed.MinimumSize = new Size(0, height);
			composed.Height = height;
		}
	}

}
