// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE 
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using BlockchainSQL.DataAccess;
using BlockchainSQL.Processing;
using BlockchainSQL.Web.Code;
using BlockchainSQL.Web.DataAccess;
using BlockchainSQL.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Sphere10.Framework;
using Sphere10.Framework.Application;
using Sphere10.Framework.Data;
using Sphere10.Framework.Web.AspNetCore.MVC;


namespace BlockchainSQL.Web.Controllers {

	public class ConfigController : BaseController {

		public ConfigController(IOptions<SiteOptions> options) {
			SiteOptions = options ?? throw new ArgumentNullException(nameof(options));
		}

		private IDatabaseManager DatabaseGenerator { get; }

		private IOptions<SiteOptions> SiteOptions { get; }

		[Authorize]
		[HttpGet]
		[Route("/config")]
		public ActionResult Index() {
			return View();
		}

		[HttpGet]
		[Route("/initial-config")]
		public ActionResult InitialConfig() {
			if (DatabaseManager.IsConfigured)
				return RedirectToAction("Index");

			return View("Index");
		}


		/// <summary>Saves the web explorer's two database connections.</summary>
		/// <remarks>
		/// Until version 1.2 this accepted a post from anybody, at any time, so a stranger could point the explorer at databases of their
		/// own. Now only the signed-in administrator changes the connections. Without a sign-in they can be set once, while none is set
		/// yet, which is the first configuration of an explorer that the installation wizard did not configure.
		/// </remarks>
		[HttpPost]
		[FormAction]
		[ValidateAntiForgeryToken]
		public async Task<ActionResult> ConfigureDatabases(ConfigureDatabaseFormInput model) {
			// The connections of a configured explorer are the administrator's to change
			if (DatabaseManager.IsConfigured && !(User.Identity?.IsAuthenticated ?? false))
				return Json(new FormResult {
					Result = false,
					Message = "Sign in as the administrator to change the database connections.",
					ResultType = FormResultType.ShowMessage
				});

			if (!ModelState.IsValid) {
				return PartialView(model);
			}

			try {
				var result = Result.Default;
				var webValid = DatabaseManager.IsValidWebDatabase(
					DBMSType.SQLServer,
					model.WebDbModel.Server,
					model.WebDbModel.Database,
					model.WebDbModel.Username,
					model.WebDbModel.Password,
					model.WebDbModel.Port,
					out var webConnectionString
				);
				if (!webValid)
					if (model.WebDbModel.GenerateIfNotExists) {
						if (!await DatabaseManager.GenerateWebDatabase(
							DBMSType.SQLServer,
							model.WebDbModel.Server,
							model.WebDbModel.Database,
							model.WebDbModel.Username,
							model.WebDbModel.Password,
							model.WebDbModel.Port
						)) {
							result.AddError("Unable to generate Web database, check connection details");
						}
					} else {
						result.AddError("Could not connect to the Web database, check connection details.");
					}
				else if (!DatabaseManager.HasTable(webConnectionString, "QueryCategory"))
					result.AddError("The Web database has no web explorer tables. Generate it first.");

				var blockchainValid = DatabaseManager.IsValidBlockchainDatabase(
					DBMSType.SQLServer, 
					model.BlockchainDbModel.Server, 
					model.BlockchainDbModel.Database, 
					model.BlockchainDbModel.Username, 
					model.BlockchainDbModel.Password, 
					model.BlockchainDbModel.Port, 
					out var blockchainConnectionString
				);

				if (!blockchainValid) {
					result.AddError("Could not connect to the BSQL database, check connection details.");
				} else if (!DatabaseManager.HasTable(blockchainConnectionString, "Block"))
					result.AddError("The BSQL database has no blockchain tables. Generate it first.");

				if (result.IsFailure) {
					return Json(new FormResult {
						Result = false,
						Message = result.ErrorMessages.ToDelimittedString("<br/>")
					});
				}

				// Saved only once both databases work. Saved settings count as the first configuration, after which only the administrator
				// can change them, so connections that do not work would lock everybody out of an explorer without an administrator.
				DatabaseManager.InitializeDatabases(DBMSType.SQLServer, webConnectionString, blockchainConnectionString);

				var webSettings = GlobalSettings.Get<WebSettings>();
				webSettings.BlockchainDBMSType = DBMSType.SQLServer;
				webSettings.BlockchainDatabaseConnectionString = blockchainConnectionString;
				webSettings.WebDBMSType = DBMSType.SQLServer;
				webSettings.WebDatabaseConnectionString = webConnectionString;
				webSettings.Save();

				return Json(new FormResult {
					Result = true,
					Message = "Database connection details configured successfully.",
					ResultType = FormResultType.Redirect,
					Url = Url.Action("Index", "Explorer")
				});
			} catch (Exception error) {
				// Log error
				return Json(new FormResult {
					Result = false,
					Message = error.ToDisplayString(),
					ResultType = FormResultType.ShowMessage
				});
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<ActionResult> Auth(LoginForm form) {
			try {
				if (GlobalSettings.Get<WebSettings>().IsAdministrator(form.Username, form.Password)) {
					await SignInAsync();
					return RedirectToAction("Index", "Config");
				} else {
					ModelState.AddModelError("Password", "Invalid Credentials");
					return View(form);
				}
			} catch (Exception exception) {
				ModelState.AddModelError("Password", "Unexpected error");
				return View(form);
			}
		}

	}
}
