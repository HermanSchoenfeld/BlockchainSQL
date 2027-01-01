# Changelog

All notable changes to BlockchainSQL Server are recorded here, newest first.

## 1.2.1 (2 January 2027)

Published as `blockchainsql-portable-1.2.1.zip` on the GitHub release of the tag `v1.2.1`. Existing databases and settings work unchanged.

### Fixed

- **The service connects to the node port that was set.** It always used 8333 and ignored the port of the install wizard and of `bsql install --port`. If you once set another port, check that it is your node's port: the service uses it from this version on. Port 0 is no longer accepted.
- **The Windows program has one Help menu.** It had two. The manuals are now at the top of the one that remains. The Options and Screens menus are gone, because the program has nothing to put in them.
- **The Generate Database button of the Database Generator window shows its whole text.** It could show only "Generate".
- **The web explorer saves its database connections only when they work.** It saved them first and then tried them. A first configuration that named a database without tables was therefore kept, and without an administrator nobody could correct it. The form now says which database has no tables, and nothing is saved.
- **The command-line help names the product.** `bsql --help` printed `{ProductName}` and other placeholders instead of the name, version, copyright and company.
- **The program's banner shows the full version.** It showed only the first two numbers, so this version would have called itself 1.2.
- **The install wizard's review shows all its lines at once.** With the web explorer enabled the last line was cut off.

### Changed

- **Continuous integration.** GitHub builds and tests every push and publishes the portable download as the release of a version tag. See the README.
- **The web explorer's grids, popup and forms are our own code.** They look and behave as before. The two proprietary ASP.net Awesome libraries, their scripts, styles and pictures are no longer part of the source, so the web explorer holds no proprietary code. The README describes the new parts.
- The portable download includes the license (`LICENSE` and `COPYRIGHT`), which the 1.2.0 download lacks.

### Different from 1.2.0 in the web explorer

| Case | 1.2.0 | Now |
|------|-------|-----|
| Sorting a block's transactions by TXID, or a transaction's inputs and outputs by payer, payer type or payee | The server failed and the page stayed behind its loading screen until it was reloaded | Sorted |
| Saving the configuration form again after it was refused | Refused, and the button stayed disabled until the page was reloaded | Sent again |
| The server cannot return a page of rows | The page stayed behind its loading screen until it was reloaded | The rows stay, and the grid says that the new ones could not be loaded |
| Sorting the list of blocks by reward | The server failed, with the same loading screen | Sorted, the newest block first among equal rewards |
| Signing in, signing out and saving the configuration | It worked, but the page stayed as it was and said nothing | Signing in opens the configuration, signing out the query page, saving the explorer |
| The bottom of every page | A stray `;` | Nothing |

### Corrected in the notes of 1.2.0

- The notes said that a command's result is in `installer.log`. It is not. The note now says what the exit code tells.

## 1.2.0 (31 December 2026)

Published as `blockchainsql-portable-1.2.0.zip` on the GitHub release of the tag `v1.2.0`.

### Fixed: three ways to lose data

- **Append no longer empties an existing database.** Generating a database over an existing one and choosing **Append** used to run the full generation, which dropped and recreated every table. Append now keeps every table and row and creates only what is missing. The question names what **Overwrite** and **Append** do, and Append ends with "Database Updated". This applies to the Generate Database window, the two database settings panels and the Web Database step of the install wizard.
- **Installing no longer deletes the files of the chosen folder.** The service installs only into an empty folder or one that does not exist yet. The wizard and `--install` refuse any other folder before anything is written. The wizard's former question, which offered to delete the folder's content, is gone.
- **Uninstalling no longer runs or deletes a folder that is not the service's.** The folder is compared with the one the service is registered in. Any other folder is refused, no program in it is started and nothing is deleted. The program that performs the uninstall is the registered one, where it used to be whatever single program the selected folder held.

### Fixed: security

- **The web explorer no longer ships with a known administrator.** Every 1.1 installation accepted the same name and password. The administrator is now chosen in the install wizard, or with `bsql web-admin`, and stored as a salted hash. Until one is set, nobody can sign in.
- **The database connections of a configured web explorer are changed only by its administrator.** In 1.1 anyone could post new connections to the configuration form. The form now saves without a sign-in only before the first configuration, and every save needs the page's request token.
- **A query can no longer break out of the paging statement.** A query is parsed and must be exactly one SELECT. Several statements, data changes, `SELECT INTO`, `WITH` and server variables are refused with a message.
- **Result cells are shown as text.** A value that contains markup was interpreted by the browser of whoever ran the query.
- **Remembered connections are stored encrypted.** Four windows of the Windows program kept their last connection, with its password, in plain text in the user's settings.
- **The service is registered with its path in quotation marks.**
- **A failed start right after the installation removes the service's registration** together with the copied program.

### Fixed: command line

- **`install`, `uninstall` and `web-admin` no longer end with "The handle is invalid" before they do anything.** That happened at random when the program was started while a command prompt or PowerShell window was in front and its output was redirected or could not be used.

### Changed since 1.1

- No evaluation period and no license check. Version 1.1 asked a license service at every start and stopped working 28 days after that service's first failed answer. Version 1.2 declares no license service.
- Runs on .NET 11 and builds on the released Sphere10 Framework 3.3.0 packages from nuget.org.
- The install wizard asks one thing per step, shows the web database steps only when the web explorer is enabled and ends with a review.
- The source is published under GPLv3 with the Sphere10 Framework namespaces.
- The Hardware Manual link of the Windows program opens the manual's hardware guide page, since its former address no longer exists.
- The README's pictures are in the repository under `docs/images`.

### Known limits

- Append on a database that already has some of the application's tables adds no priming rows. Use Overwrite, or a new database, when the lookup rows themselves are missing.
- Saved queries are public: anyone who has a saved query's link can read and run it.
- The key that encrypts settings is the same for every installation. A key of its own for each computer is planned for a later version.
- The web explorer's sign-in does not lock after repeated wrong passwords. Choose a long administrator password.
- A query that starts with `WITH` is refused. Write it with a derived table in `FROM`.
- The removal of the service's registration after a failed start is verified by reading the code only. Windows reports a failed start to the installer only when the program never answers the service manager, which could not be brought about in a test installation. If an installation fails and the service is still listed, remove it with `sc delete "BlockchainSQL Server"` from an administrator prompt.
- When a command such as `bsql web-admin` or `bsql install` cannot use the console it was started from, it now runs without one, so it may print nothing there. Its exit code then tells the result: 0 is success. The reason of a failure is printed only, so repeat a failed command in a console of its own to read it. This guard (`CommandPromptAttachment`) is temporary: the cause is in the Sphere10 Framework, and the guard goes when BlockchainSQL builds on a Framework that has the fix.
- The web explorer needs two proprietary ASP.net Awesome libraries. Version 1.2.1 does not.

## 1.1.0 (3 June 2023)

- Last version published at sphere10.com as `blockchainsql-portable-1.1.zip`.
