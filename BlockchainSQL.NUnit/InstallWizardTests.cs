// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BlockchainSQL.Server;
using NUnit.Framework;
using Sphere10.Framework;
using Sphere10.Framework.Application;
using Sphere10.Framework.Application.UI;
using Sphere10.Framework.Windows.Forms;
using FormsApplication = System.Windows.Forms.Application;

namespace BlockchainSQL.NUnit {
	/// <summary>
	/// Walks the real install wizard with the web explorer off and on, and checks that every step is one group box sized to its content. The
	/// steps that test a database connection on Next accept without one and Install is refused, so no database, file or service is touched.
	/// </summary>
	[TestFixture]
	[NonParallelizable]
	[Apartment(ApartmentState.STA)]
	public class InstallWizardTests {
		private const int StepWidth = 640;
		private const string BlockchainConnection = "Data Source=localhost;Initial Catalog=BlockchainSQL;Integrated Security=True";
		private const string WebConnection = "Data Source=localhost;Initial Catalog=BlockchainSQLWeb;Integrated Security=True";
		private const string AdministratorName = "explorer-admin";
		private const string AdministratorPassword = "wizard-test-password";

		private static readonly string[] ExplorerDisabledCaptions = {
			"Installation Directory", "Blockchain Database", "Trusted Node", "Scanner", "Web Explorer", "Review Installation"
		};

		private static readonly string[] ExplorerEnabledCaptions = {
			"Installation Directory", "Blockchain Database", "Trusted Node", "Scanner", "Web Explorer", "Web Database",
			"Web Explorer Blockchain Database", "Review Installation"
		};

		private static readonly Func<InstallWizardScreenBase>[] StepFactories = {
			() => new InstallationDirectoryScreen(),
			() => new ServiceDatabaseSettingsScreen(),
			() => new ServiceNodeSettingsScreen(),
			() => new ServiceScannerSettingsScreen(),
			() => new WebSettingsScreen(),
			() => new WebDatabaseScreen(),
			() => new WebBlockchainDatabaseScreen(),
			() => new InstallReviewScreen()
		};

		private bool _startedFramework;

		[OneTimeSetUp]
		public void StartFramework() {
			// The database steps' connection panels are the engines' registered editors, as in the server's GUI.
			_startedFramework = !Sphere10Framework.Instance.IsStarted;
			if (_startedFramework)
				Sphere10Framework.Instance
					.Build()
					.AddModule<Sphere10.Framework.Windows.Forms.ModuleConfiguration>()
					.AddModule<Sphere10.Framework.Windows.Forms.MSSQL.ModuleConfiguration>()
					.AddModule<Sphere10.Framework.Windows.Forms.Sqlite.ModuleConfiguration>()
					.StartFramework();
		}

		[OneTimeTearDown]
		public void EndFramework() {
			if (_startedFramework)
				Sphere10Framework.Instance.EndFramework();
		}

		[Test]
		public void WizardSizesEachStepAndEndsWithTheReview() {
			using var wizard = new InstallWizard();
			Assert.That(wizard.StepSizing, Is.EqualTo(WizardStepSizing.EachStep));
			Assert.That(wizard.Steps.Select(step => step.GetType()), Is.EqualTo(new[] {
				typeof(InstallationDirectoryScreen), typeof(ServiceDatabaseSettingsScreen), typeof(ServiceNodeSettingsScreen),
				typeof(ServiceScannerSettingsScreen), typeof(WebSettingsScreen), typeof(InstallReviewScreen)
			}));
			foreach (var factory in StepFactories) {
				using var step = factory();
				Assert.That(step.DesignSize.Width, Is.EqualTo(StepWidth), step.GetType().Name);
			}
		}

		[TestCase(false)]
		[TestCase(true)]
		public void EveryStepIsOneGroupBoxSizedToItsContent(bool webExplorer) => RunWithMessageLoop(async owner => {
			using var wizard = new OfflineInstallWizard();
			var model = wizard.Model;
			var installParent = Path.Combine(Path.GetTempPath(), $"bsql-{Guid.NewGuid().ToString("N").Substring(0, 8)}");
			model.ServiceDirectory = Path.Combine(installParent, "BlockchainSQL");
			model.ServiceDatabaseSettings.ConnectionString = BlockchainConnection;
			model.WebSettings.WebDatabaseConnectionString = WebConnection;
			var pending = wizard.Start(owner);
			var dialog = await WaitForDialog(owner);
			var branch = webExplorer ? "explorer-enabled" : "explorer-disabled";
			var captions = new List<string>();
			OfflineWebSettingsScreen webSettings = null;
			var width = 0;
			do {
				var step = (InstallWizardScreenBase)dialog.WizardManager.CurrentStep;
				var group = AssertOneGroupBoxSizedToItsContent(step, designerFont: true);
				captions.Add(group.Text);
				if (width == 0)
					width = step.Width;
				Assert.That(step.Width, Is.EqualTo(width), group.Text);
				if (step is OfflineWebSettingsScreen web) {
					webSettings = web;
					FindControl<CheckBox>(web, "_enableWebUICheckBox").Checked = webExplorer;
					Assert.That(FindControl<IntBox>(web, "_portIntBox").Enabled, Is.EqualTo(webExplorer));

					// A hosted explorer is refused without an administrator, and accepted with a name and a password typed twice
					Assert.That(FindControl<TextBox>(web, "_adminNameTextBox").Enabled, Is.EqualTo(webExplorer));
					if (webExplorer) {
						Assert.That((await web.Validate()).IsFailure, Is.True);
						FindControl<TextBox>(web, "_adminNameTextBox").Text = AdministratorName;
						FindControl<TextBox>(web, "_adminPasswordTextBox").Text = AdministratorPassword;
						FindControl<TextBox>(web, "_adminConfirmTextBox").Text = AdministratorPassword;
					}
				}
				SaveScreenshot((Form)dialog, $"install-wizard-{branch}-step-{captions.Count}.png");
				if (!dialog.WizardManager.HasNext)
					break;
				var moved = await dialog.WizardManager.MoveNextAsync();
				Assert.That(moved.IsSuccess, Is.True, $"{group.Text}: {string.Join(" ", moved.ErrorMessages)}");
			} while (true);

			Assert.That(captions, Is.EqualTo(webExplorer ? ExplorerEnabledCaptions : ExplorerDisabledCaptions));
			Assert.That(webSettings.Injected, Is.EqualTo(webExplorer ? new[] { typeof(WebDatabaseScreen), typeof(WebBlockchainDatabaseScreen) } : Type.EmptyTypes));
			var review = FindControl<TextBox>(dialog, "_detailsTextBox").Lines;
			Assert.That(review, Does.Contain($"Installation Directory: {model.ServiceDirectory}"));

			// The whole review is in view: its last line ends inside the box
			var details = FindControl<TextBox>(dialog, "_detailsTextBox");
			var lastLine = details.GetPositionFromCharIndex(details.GetFirstCharIndexFromLine(details.GetLineFromCharIndex(details.TextLength - 1)));
			Assert.That(lastLine.Y + details.Font.Height, Is.LessThanOrEqualTo(details.ClientSize.Height));
			Assert.That(review, Does.Contain("Blockchain Database: BlockchainSQL On localhost (SQL Server)"));
			Assert.That(review, Does.Contain(webExplorer ? "Web Explorer: Enabled, HTTP Port 5000" : "Web Explorer: Disabled"));
			if (webExplorer) {
				Assert.That(review, Does.Contain($"Web Explorer Administrator: {AdministratorName}"));
				Assert.That(model.WebSettings.IsAdministrator(AdministratorName, AdministratorPassword), Is.True);
				Assert.That(model.WebSettings.AdminPasswordHash, Does.Not.Contain(AdministratorPassword));
				Assert.That(review, Does.Contain("Web Database: BlockchainSQLWeb On localhost (SQL Server)"));
				Assert.That(review, Does.Contain("Web Explorer Blockchain Database: BlockchainSQL On localhost (SQL Server)"));
			}
			Assert.That(string.Join(Environment.NewLine, review), Does.Not.Contain("Integrated Security"));

			if (webExplorer) {
				// Turning the explorer off again removes its database steps, so Next goes straight to the review.
				while (dialog.WizardManager.CurrentStep is not WebSettingsScreen)
					Assert.That((await dialog.WizardManager.MovePreviousAsync()).IsSuccess, Is.True);
				FindControl<CheckBox>(dialog.WizardManager.CurrentStep, "_enableWebUICheckBox").Checked = false;
				Assert.That((await dialog.WizardManager.MoveNextAsync()).IsSuccess, Is.True);
				Assert.That(dialog.WizardManager.CurrentStep, Is.InstanceOf<InstallReviewScreen>());
				Assert.That(dialog.WizardManager.Steps, Has.Length.EqualTo(ExplorerDisabledCaptions.Length));
				Assert.That(FindControl<TextBox>(dialog, "_detailsTextBox").Lines, Does.Contain("Web Explorer: Disabled"));
			}

			((Form)dialog).Close();
			Assert.That(await pending, Is.EqualTo(WizardResult.Cancelled));
			Assert.That(wizard.FinishRequested, Is.False);
			Assert.That(Directory.Exists(installParent), Is.False);
		});

		[TestCase(1.5F, 12F)]
		public void EveryStepFitsItsContentWhenScaled(float scale, float fontSize) => RunWithMessageLoop(owner => {
			// Larger native bounds and a larger inherited font together, as the Framework's scaled wizard step test exercises them.
			foreach (var factory in StepFactories) {
				using var font = new Font("Segoe UI", fontSize);
				using var step = factory();
				step.Scale(new SizeF(scale, scale));
				step.Font = font;
				owner.Controls.Add(step);
				step.Width = (int)(StepWidth * scale);
				step.Height = step.MeasureHeight(step.Width).Value;
				owner.ClientSize = step.Size;
				step.PerformLayout();
				var group = AssertOneGroupBoxSizedToItsContent(step, designerFont: false);
				SaveScreenshot(step, $"install-wizard-{scale:0.0}-{group.Text.Replace(' ', '-').ToLowerInvariant()}.png");
				owner.Controls.Remove(step);
			}
			return Task.CompletedTask;
		});

		// One group box filling the step, as tall as the step measures itself, with every laid-out control inside its parent.
		private static GroupBox AssertOneGroupBoxSizedToItsContent(InstallWizardScreenBase step, bool designerFont) {
			var group = step.Controls.OfType<GroupBox>().Single();
			var layout = group.Controls.OfType<TableLayoutPanel>().Single();
			Assert.That(step.Controls, Has.Count.EqualTo(1), group.Text);
			Assert.That(group.Controls, Has.Count.EqualTo(1), group.Text);
			Assert.That(group.Dock, Is.EqualTo(DockStyle.Fill), group.Text);
			Assert.That(layout.Dock, Is.EqualTo(DockStyle.Fill), group.Text);
			Assert.That(step.Padding, Is.EqualTo(Padding.Empty), group.Text);
			Assert.That(step.Height, Is.EqualTo(step.MeasureHeight(step.Width)), group.Text);
			Assert.That(layout.GetPreferredSize(new Size(layout.ClientSize.Width, 0)).Height, Is.LessThanOrEqualTo(layout.ClientSize.Height), group.Text);
			foreach (var (parent, child) in LaidOutControls(layout)) {
				var inside = child.Left >= 0 && child.Top >= 0 && child.Right <= parent.ClientSize.Width && child.Bottom <= parent.ClientSize.Height;
				Assert.That(inside, Is.True, $"{group.Text}: {child.Name} at {child.Bounds} in {parent.Name} of {parent.ClientSize}");
				if (child is Button button) {
					var textWidth = button.GetPreferredSize(Size.Empty).Width;
					Assert.That(textWidth, Is.LessThanOrEqualTo(button.Width), $"{group.Text}: {button.Text} is cut off at {button.Width}");
				}
			}
			// At the designer's font no explanation wraps.
			if (designerFont)
				foreach (var label in LaidOutControls(layout).Select(pair => pair.Child).OfType<Label>().Where(label => label.ForeColor == SystemColors.GrayText))
					Assert.That(label.Height - label.Padding.Vertical, Is.LessThan(2 * label.Font.Height), $"{group.Text}: {label.Name} wraps");
			return group;
		}

		// The visible controls in the step's layouts and in the product's own controls, with their parents; a Framework control's insides are its own.
		private static IEnumerable<(Control Parent, Control Child)> LaidOutControls(Control parent) {
			foreach (var child in parent.Controls.Cast<Control>().Where(child => child.Visible)) {
				yield return (parent, child);
				var container = child is TableLayoutPanel or FlowLayoutPanel or GroupBox || child.GetType().Assembly == typeof(InstallWizard).Assembly;
				if (container)
					foreach (var pair in LaidOutControls(child))
						yield return pair;
			}
		}

		private static T FindControl<T>(Control parent, string name)
			where T : Control => (T)parent.Controls.Find(name, true).Single();

		private static async Task<WinFormsWizardDialog<InstallWizardModel>> WaitForDialog(Form owner) {
			var deadline = DateTime.UtcNow.AddSeconds(10);
			while (DateTime.UtcNow < deadline) {
				var dialog = owner.OwnedForms.OfType<WinFormsWizardDialog<InstallWizardModel>>().FirstOrDefault(form => form.Visible);
				if (dialog != null)
					return dialog;
				await Task.Delay(10);
			}
			throw new AssertionException("The install wizard was not displayed.");
		}

		private static void SaveScreenshot(Control control, string filename) {
			var directory = Environment.GetEnvironmentVariable("SPHERE10_WINFORMS_SCREENSHOTS");
			if (string.IsNullOrWhiteSpace(directory))
				return;
			Directory.CreateDirectory(directory);
			using var bitmap = new Bitmap(control.Width, control.Height);
			control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, control.Size));
			bitmap.Save(Path.Combine(directory, filename));
		}

		// Runs the test on a message loop with an off-screen owner, so any dialog a step opens opens there, and fails it after 30 seconds.
		private static void RunWithMessageLoop(Func<Form, Task> test) {
			Exception failure = null;
			var completed = false;
			var previousContext = SynchronizationContext.Current;
			using var uiContext = new WindowsFormsSynchronizationContext();
			using var restore = Tools.Scope.ExecuteOnDispose(() => SynchronizationContext.SetSynchronizationContext(previousContext));
			SynchronizationContext.SetSynchronizationContext(uiContext);
			using var owner = new Form { ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-20000, -20000) };
			using var watchdog = new System.Windows.Forms.Timer { Interval = 30000 };
			watchdog.Tick += (_, _) => {
				failure = new AssertionException("The install wizard test timed out.");
				foreach (var dialog in owner.OwnedForms)
					dialog.Dispose();
				FormsApplication.ExitThread();
			};
			owner.Shown += async (_, _) => {
				using var closeDialogs = Tools.Scope.ExecuteOnDispose(() => {
					foreach (var dialog in owner.OwnedForms)
						dialog.Dispose();
					owner.Close();
				});
				try {
					await test(owner);
					completed = true;
				} catch (Exception error) {
					failure = error;
				}
			};
			watchdog.Start();
			FormsApplication.Run(owner);
			Assert.That(failure, Is.Null, failure?.ToString());
			Assert.That(completed, Is.True);
		}

		// The install wizard with Install refused and the steps that test a database connection accepting without one.
		private sealed class OfflineInstallWizard : InstallWizard {
			public bool FinishRequested { get; private set; }

			protected override Task<Result> Finish() {
				FinishRequested = true;
				return Task.FromResult(Result.Error("The test never installs."));
			}

			protected override IEnumerable<WinFormsWizardScreen<InstallWizardModel>> ConstructScreens() {
				foreach (var step in base.ConstructScreens()) {
					if (step is ServiceDatabaseSettingsScreen) {
						step.Dispose();
						yield return new OfflineServiceDatabaseSettingsScreen();
					} else if (step is WebSettingsScreen) {
						step.Dispose();
						yield return new OfflineWebSettingsScreen();
					} else
						yield return step;
				}
			}
		}

		private sealed class OfflineServiceDatabaseSettingsScreen : ServiceDatabaseSettingsScreen {
			public override Task<Result> Validate() => Task.FromResult(Result.Default);
		}

		private sealed class OfflineWebDatabaseScreen : WebDatabaseScreen {
			public override Task<Result> Validate() => Task.FromResult(Result.Default);
		}

		private sealed class OfflineWebBlockchainDatabaseScreen : WebBlockchainDatabaseScreen {
			public override Task<Result> Validate() => Task.FromResult(Result.Default);
		}

		// Records the database steps the product's Web Explorer step injects, then puts offline copies in their place.
		private sealed class OfflineWebSettingsScreen : WebSettingsScreen {
			public Type[] Injected { get; private set; } = Type.EmptyTypes;

			public override async Task OnNext() {
				Wizard.RemoveSubsequentScreensOfType<OfflineWebDatabaseScreen>();
				Wizard.RemoveSubsequentScreensOfType<OfflineWebBlockchainDatabaseScreen>();
				await base.OnNext();
				var injected = Wizard.Steps.Skip(Wizard.CurrentStepIndex + 1).Where(step => step is WebDatabaseScreen or WebBlockchainDatabaseScreen).ToArray();
				Injected = injected.Select(step => step.GetType()).ToArray();
				Wizard.RemoveSubsequentScreensOfType<WebDatabaseScreen>();
				Wizard.RemoveSubsequentScreensOfType<WebBlockchainDatabaseScreen>();
				// Inject inserts immediately after this step, so the later step goes in first.
				foreach (var step in Enumerable.Reverse(injected))
					await Wizard.InjectScreen(step is WebDatabaseScreen ? new OfflineWebDatabaseScreen() : new OfflineWebBlockchainDatabaseScreen());
			}
		}
	}
}
