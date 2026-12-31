// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using BlockchainSQL.Processing;
using Microsoft.Extensions.DependencyInjection;
using Sphere10.Framework;
using Sphere10.Framework.Application;
using Sphere10.Framework.Application.UI;

namespace BlockchainSQL.Server {
	public static partial class Program {

		/// <summary>
		/// The <c>web-admin</c> command: sets the name and password of the web explorer's administrator in the settings that the service
		/// and the web explorer share, or prints the password hash for <c>install --web_admin_hash</c>.
		/// </summary>
		/// <remarks>
		/// It is the way to set an administrator after an installation without one, and to replace a forgotten password. The web explorer
		/// reads its settings when it starts, so the service is restarted afterwards.
		/// </remarks>
		private static void RunAsSetWebAdministratorCommand(CommandLineResults command) {
			BuildFramework()
				.AddServices(services => services.AddTransient<IUserInterfaceServices, ConsoleApplicationUserInterfaceServices>())
				.StartFramework();

			// A name or password that is refused changes nothing
			var user = command.GetSingleArgumentValue("user");
			var password = command.GetSingleArgumentValue("password");
			var validation = WebSettings.ValidateAdministrator(user, password);
			if (validation.IsFailure)
				throw new SoftwareException(validation);

			// The hash alone is printed for an installation by command line, which saves it itself
			if (command.HasArgument("print_hash")) {
				Console.WriteLine(PasswordHasher.CreateHash(user.Trim(), password));
				return;
			}

			var webSettings = GlobalSettings.Get<WebSettings>();
			webSettings.SetAdministrator(user, password);
			webSettings.Save();
			Console.WriteLine("Web explorer administrator set. Restart the {0} service for the web explorer to use it.", ServiceManager.ServiceName);
		}

	}
}
