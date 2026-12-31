// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System.Threading.Tasks;
using System.Windows.Forms;
using BlockchainSQL.Web.DataAccess;
using Sphere10.Framework;
using Sphere10.Framework.Data;
using Sphere10.Framework.Windows.Forms;

namespace BlockchainSQL.Server {

	/// <summary>
	/// Generates a blockchain or web database for the screens that offer it: the Generate Database window, the two database settings
	/// controls and the Web Database step of the install wizard. When the database exists it asks what to do with it, and it is the one
	/// place that decides what Overwrite and Append do.
	/// </summary>
	public static class DatabaseGenerator {

		/// <summary>
		/// Generates the database of <paramref name="connectionString"/> and reports the outcome in a dialog. A database that already exists
		/// is only touched after the user chose Overwrite, which deletes it with all its data and creates it again, or Append, which keeps
		/// every table and row and creates only what is missing.
		/// </summary>
		/// <returns>False when the user cancelled, in which case nothing was changed.</returns>
		public static async Task<bool> GenerateAsync(
			Control owner,
			IDatabaseManager databaseManager,
			DatabaseGenerationDataPolicy dataPolicy,
			string connectionString,
			string databaseName
		) {
			// A database that does not exist yet is created in full
			if (!await Task.Run(() => databaseManager.DatabaseExists(connectionString))) {
				await Task.Run(() => {
					databaseManager.CreateEmptyDatabase(connectionString);
					databaseManager.CreateApplicationDatabase(connectionString, dataPolicy, databaseName);
				});
				await DialogEx.ShowAsync(owner, "Success", "Database Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return true;
			}

			// An existing database is the user's decision, and the question says what each choice does to its data
			var choice = await QuestionDialog.ShowAsync(
				owner,
				SystemIconType.Warning,
				"Database Already Exists",
				"Database already exists. What would you like to do?\n\n" +
				"Overwrite deletes the database with all its data and creates it again.\n" +
				"Append keeps all its tables and data and creates only the tables that are missing.",
				"&Cancel",
				"&Overwrite",
				"&Append"
			);

			// Overwrite drops the database and generates it again
			if (choice == DialogExResult.Button2) {
				await Task.Run(() => {
					databaseManager.DropDatabase(connectionString);
					databaseManager.CreateEmptyDatabase(connectionString);
					databaseManager.CreateApplicationDatabase(connectionString, dataPolicy, databaseName);
				});
				await DialogEx.ShowAsync(owner, "Success", "Database Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return true;
			}

			// Append completes the database in place. Until version 1.2 it ran the full generation, which dropped every table.
			if (choice == DialogExResult.Button3) {
				var completingManager = (ApplicationDatabaseManagerBase)databaseManager;
				await Task.Run(() => completingManager.CompleteApplicationDatabase(connectionString, dataPolicy, databaseName));
				await DialogEx.ShowAsync(owner, "Success", "Database Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return true;
			}

			// Cancel, or the dialog was closed
			return false;
		}
	}
}
