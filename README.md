# BlockchainSQL

BlockchainSQL is an SQL database, indexer, and explorer for Bitcoin-based blockchains. Easily build your analytics and BI platform without ever worrying about protocols again.

This repository contains the source code for the BlockchainSQL application.

## Why BlockchainSQL?

Blockchain data is stored in complex binary formats and requires specialized knowledge to parse and query. BlockchainSQL solves this by:

- **SQL Access**: Query blockchain data using standard SQL syntax you already know
- **Real-Time Sync**: Keep your database synchronized with the blockchain as new blocks arrive
- **Analytics Ready**: Build dashboards, reports, and BI solutions on top of relational data
- **Protocol Abstraction**: No need to understand low-level blockchain protocols

## Features

Based on the product description on [https://sphere10.com/products/blockchainsql](https://sphere10.com/products/blockchainsql):

- **Blockchain as SQL Database**: Access all blockchain data through standard SQL queries
- **Block Explorer**: Built-in web interface for exploring blocks, transactions, and addresses
- **Custom SQL Queries**: Write and save custom queries for your specific analytics needs
- **Real-Time Synchronization**: Automatically sync with the blockchain as new blocks are mined
- **Multiple Database Support**: Works with SQL Server and other database backends
- **Web Interface**: Browser-based UI for querying and exploring blockchain data
- **Address Tracking**: Track balances and transaction history for any address
- **Script Analysis**: Analyze transaction scripts and smart contract data

## Screenshots

### GUI Scanner

[![BlockchainSQL Scanner UI](docs/images/scanner.webp)](https://sphere10.com/products/blockchainsql)

### Web Explorer

[![BlockchainSQL Web Explorer](docs/images/web-explorer.webp)](https://sphere10.com/products/blockchainsql)

## Documentation & Resources

Sphere10 provides additional end-user documentation and resources:

- [Product Page](https://sphere10.com/products/blockchainsql)
- [BlockchainSQL Manual](https://sphere10.com/products/blockchainsql/manual)
- [Changelog](CHANGELOG.md)

## Build From Source

### Prerequisites

- Windows (Windows Forms UI components require Windows)
- **.NET SDK 11.0.100**
- An IDE that supports .NET 11 (optional)
- SQL Server (for the blockchain database)

The active projects target .NET 11, using the SDK selected by `global.json`. The Windows application requires the .NET 11 Desktop Runtime, and the web explorer requires the ASP.NET Core 11 Runtime when publishing without a bundled runtime.

### Framework source references

Source mode is the default. Place the matching Sphere10 Framework checkout beside this repository in `../Framework`, or set `Sphere10FrameworkRoot` to its location. Run from this repository's root:

```powershell
dotnet build "BlockchainSQL All.sln" -c Release -p:BuildRevision=0
```

To use a different source checkout:

```powershell
dotnet build "BlockchainSQL All.sln" -c Release -p:Sphere10FrameworkRoot=C:/Source/Framework -p:BuildRevision=0
```

### Framework packages

`BlockchainSQL.Packages.sln` contains only the product projects and selects package mode. `Directory.Build.props` pins Framework to the released `3.3.0`, which `NuGet.Config` restores from nuget.org with every other dependency.

Configure the Gitea NuGet service-index URL as a user or CI source named `sphere10-gitea-private`, with credentials permitted to read the private package registry. Keep credentials outside this repository. The repository configuration inherits that source so the package build is independent of sibling source checkouts and the former folder feed.

```powershell
dotnet build BlockchainSQL.Packages.sln -c Release -p:BuildRevision=0
```

For a direct project build, select package mode explicitly:

```powershell
dotnet build BlockchainSQL.Server/BlockchainSQL.Server.csproj -c Release -p:UseSphere10FrameworkSource=false -p:BuildRevision=0
```

Restore when switching reference modes. A missing checkout or package version produces an error instead of switching modes automatically. Third-party package versions are maintained in `Directory.Packages.props`.

### Tests

The NUnit project has offline tests for block rewards, hashing and protocol byte order. Run them without a database:

```powershell
dotnet test BlockchainSQL.NUnit/BlockchainSQL.NUnit.csproj -c Release -p:BuildRevision=0
```

Add `-p:UseSphere10FrameworkSource=false` to test against the pinned packages. SQL Server organizer tests are explicitly selected integration tests. They require `BLOCKCHAINSQL_TEST_SQLSERVER_CONNECTION_STRING` to contain a connection string for a test server with permission to create and drop databases. They create uniquely named databases and remove them after the fixture. SQL Server puts a new database's files in its default data folder. Set `BLOCKCHAINSQL_TEST_SQLSERVER_DATA_DIRECTORY` to an existing folder to have them created there instead.

The tests that guard existing data need no window. `ServiceManagerTests` and `WebDatabaseCompletionTests` use scratch folders and a scratch Sqlite file, and `BlockchainDatabaseCompletionTests` is one of the SQL Server tests. The security rules are guarded by `UserQueryTests`, `WebAdministratorTests` and `ConnectionFormSettingsTests`, which need nothing, and by `UserQueryExecutionTests`, which runs accepted and refused queries on SQL Server. `InstallWizardTests` opens the wizard's windows on the desktop, so leave it out of an unattended run with `--filter "FullyQualifiedName!~InstallWizardTests"`.

```powershell
dotnet test BlockchainSQL.NUnit/BlockchainSQL.NUnit.csproj -c Release -p:BuildRevision=0 --filter TestCategory=SQLServer
```

### Run and publish

Open `BlockchainSQL All.sln` for source references, or `BlockchainSQL.Packages.sln` for packages, and select `BlockchainSQL.Server` as the startup project. The existing service installation and management operations require administrator privileges.

```powershell
dotnet run --project BlockchainSQL.Server/BlockchainSQL.Server.csproj -c Release -p:BuildRevision=0
dotnet run --project BlockchainSQL.Web/BlockchainSQL.Web.csproj -c Release -p:BuildRevision=0
```

The server's install wizard asks one thing per step: the installation directory, the blockchain database, the trusted node, the scanner and the optional web explorer with its administrator, whose web database and blockchain database steps appear only when it is enabled. A review step lists the choices and whether to start the service, and **Install** installs it. Existing user settings retain their type identities. The web launch profile listens at `http://localhost:5000`.

Publish the server and web application together:

```powershell
./Build-Portable.ps1
./Build-Portable.ps1 -UseSphere10FrameworkSource $false
```

The default output is `artifacts/portable`, with the web application in its `web` subdirectory. Use `-OutputDirectory` to choose another destination. Keep the published runtime configuration, dependency manifests, libraries and static files together.

## Existing data

Version 1.2 never changes or removes existing data without an explicit choice. The rules live in two places, `DatabaseGenerator` with `ApplicationDatabaseManagerBase.CompleteApplicationDatabase` for databases and `ServiceManager` for folders.

- **Generating over an existing database** asks what to do. **Overwrite** deletes the database with all its data and creates it again. **Append** keeps every table and row and creates only the tables, columns and keys that are missing, through NHibernate's schema update. A database that has none of the application's tables is generated in full with its priming data. A database that already has some of them gets no priming data, because its rows are kept as they are. Up to version 1.1 Append ran the full generation, which dropped and recreated every table.
- **Installing the service** needs an empty folder or one that does not exist yet. A folder with any file or subfolder is refused before anything is written, by the wizard's Installation Directory step and by `--install`. Up to version 1.1 the installer deleted the folder's content.
- **Uninstalling the service** only works on the folder the service is registered in, which is read from the service's registration in Windows. Any other folder is refused, nothing in it is started and nothing is deleted. Up to version 1.1 the uninstaller started the program found in the selected folder and deleted that folder.

## Web explorer security

The web explorer is built to be reachable by anyone. Version 1.2 closes the ways in which a visitor could take it over. These are the rules and where they live.

- **The administrator is set at installation.** The wizard's Web Explorer step asks for an administrator name and a password of at least 8 characters. `WebSettings` keeps the name and a salted hash of the password, never the password. Until an administrator is set, nobody can sign in. Up to version 1.1 every installation shipped with the same name and password in `appsettings.json`.
- **Setting or changing the administrator later** is done on the server with `bsql web-admin --user <name> --password <password>`, from an administrator prompt, followed by a restart of the service. With `--print_hash` the command saves nothing and prints the hash, for `--install --web_admin <name> --web_admin_hash <hash>`.
- **The database connections are changed only by the administrator.** The configuration form saves without a sign-in only while the web explorer has no databases at all, which is the state before its first configuration. Connections are saved only after both databases were opened and their tables found. Once it has them, saving needs the administrator's sign-in, and every save needs the page's request token. Up to version 1.1 anyone could post new connections at any time.
- **A query is one SELECT statement.** `UserQuery.Parse` reads the text with Microsoft's SQL parser and refuses anything that is not exactly one SELECT: several statements, data changes, `SELECT INTO`, a `WITH` clause, server variables (`@@`) and text the parser cannot read. The query's final `ORDER BY` is taken out by its position and used for paging. Up to version 1.1 the text was pasted into the paging statement as it came, and a crafted query could close that statement and run anything the database account may run.
- **Use a database account that can only read.** The parser is the first barrier, not the only one that should exist. Give the web explorer's blockchain connection an account with `SELECT` permission only.
- **Saved queries are public.** A query saved from the query page gets a link, and anyone who has the link can read and run it. There is no list of them and no owner. Do not save a query that contains anything private.
- **Result cells are shown as text.** A value that contains markup is displayed as it is, not interpreted by the browser.

The Windows program has its own three rules.

- **Remembered connections are stored encrypted.** The Generate Database, Diagnostic, Block File Importer and Network Block Importer windows remember their last connection in the user's settings, encrypted as the other settings are. A connection that version 1.1 stored in plain text is read once and stored encrypted at the next save. The encryption key is the same for every installation of the product, so it protects against casual reading of the settings file, not against someone who has the program.
- **The service is registered with its path in quotation marks**, so Windows cannot start another program whose name matches the beginning of a path with spaces.
- **A failed installation leaves nothing behind.** When the service cannot be started right after its installation, the installer removes the service's registration and the copied program.

### What the web explorer accepts, before and after

| Input | Up to 1.1 | 1.2 |
|-------|-----------|-----|
| Sign-in with `BSQL_Admin` and the shipped password | Accepted on every installation | Refused. Only the administrator set at installation or with `web-admin` signs in |
| Configuration form, explorer already configured, no sign-in | Saved | Refused with "Sign in as the administrator to change the database connections." |
| Configuration form without the page's request token | Saved | Refused (HTTP 400) |
| Query with several statements, or one that is not a SELECT | Run when it fitted the paging statement | Refused with "Only a single SELECT statement can be run." |
| Query that starts with `WITH` | Failed with a database error | Refused with a message that names the rule |
| Query with `SELECT ... INTO` | Failed with a database error | Refused with a message that names the rule |
| Query whose final `ORDER BY` contains `*/` in a text value | Ended the paging statement's comment early, which ran the rest as SQL | Paged by that `ORDER BY` as written. A query without a final `ORDER BY` is paged in no particular order, as before |
| `--install` with `--web_admin` but no `--web_admin_hash`, or the reverse | Parameters did not exist | Refused before anything is installed |

## The web explorer's controls

The web explorer's grids, column chooser, popup and forms are part of this repository and under the same license as the rest. Up to the tag `v1.2.0` they came from two proprietary libraries of the ASP.net Awesome product, which are no longer used or needed.

| Part | Where | What it does |
|------|-------|--------------|
| `DataGrid`, `DataGridColumn`, `DataGridDetail` | `BlockchainSQL.Web/Code/Controls` | A view declares a grid with `@(new DataGrid { ... })`: its address, page size, columns and the panel that opens below a row |
| `DataGridRequest`, `DataGridPage`, `DataGridRow` | `BlockchainSQL.Web/Code/Controls` | What the browser asks for (page and order) and what `GridController` answers |
| `RemotePopup` | `BlockchainSQL.Web/Code/Controls` | A window inside the page. An element with `data-popup-open="ID"` opens it |
| `AjaxFormScope` | `BlockchainSQL.Web/Code` | A form that is sent without leaving the page, through `Html.BeginAjaxForm` |
| `controls.js`, `controls.css` | `BlockchainSQL.Web/wwwroot` | The behaviour and the look of all of them. They need jQuery, which the page already loads |

How a grid behaves:

- A click on a header sorts ascending, the next one descending, the third takes the order back. Where a grid allows several columns, they count in the order they were clicked.
- The rows of a paged grid are sorted and cut by the database. A grid without pages, such as the inputs of a transaction, is sorted in `DataGridPage.FromAll`, by the row's own value and, for a column that exists only for display, by what it shows.
- The right edge of a header can be dragged. The other columns share the room that is left, and the grid scrolls sideways when their minimum widths no longer fit.
- The list of blocks remembers its page, order and columns until the browser is closed.
- A cell shows the value from the server as markup, since some values are links. Whatever a mapper in `JSONMappers` returns must therefore be safe to show.

## Continuous integration and releases

The workflow [`.github/workflows/build.yml`](.github/workflows/build.yml) runs on every push and pull request. It builds `BlockchainSQL.Packages.sln` on the released Framework packages and runs the tests against SQL Server LocalDB. The install wizard's tests open windows and are left out; run them on a desktop.

A version tag (`v1.2.0`) is published by the same workflow: it checks out the tag, runs `Build-Portable.ps1`, checks that `bsql.exe` carries the tag's version and that the license files are included, packs `blockchainsql-portable-<version>.zip` and creates the GitHub release with the zip as its asset and its SHA-256 in the text. The release text is `.github/release-notes/<tag>.md` when that file exists. A push to master publishes the newest version tag when it has no release yet, so a failed release is repeated by the next push. A release that exists is never replaced.

## Project Structure

The solution contains the following projects:

| Project | Description |
|---------|-------------|
| **BlockchainSQL.Server** | Main Windows application with GUI and service |
| **BlockchainSQL.Web** | ASP.NET Core web interface for querying and exploring |
| **BlockchainSQL.Processing** | Blockchain parsing and synchronization logic |
| **BlockchainSQL.DataAccess** | Database access layer |
| **BlockchainSQL.DataAccess.NHibernate** | NHibernate ORM mappings |
| **BlockchainSQL.DataObjects** | Domain objects and data models |
| **BlockchainSQL.Web.DataAccess** | Web-specific data access |
| **BlockchainSQL.Web.DataObjects** | Web-specific data models |
| **BlockchainSQL.NUnit** | Unit tests |

## Architecture

BlockchainSQL consists of several components:

- **Block Stream**: Reads blockchain data from block files or network nodes
- **Block Processor**: Parses blocks and transactions into relational format
- **Database Layer**: Stores processed data in SQL Server
- **Web Interface**: Provides query and exploration capabilities
- **Service**: Runs as a Windows service for continuous synchronization

## Troubleshooting

- **Database connection errors**: Verify SQL Server is running and connection string is correct.
- **Sync issues**: Check that block files are accessible and not corrupted.
- **Build failures**: Verify SDK install with `dotnet --info`, then run `dotnet restore` and `dotnet build`.
- **Performance issues**: Ensure database indexes are enabled after initial sync.

## Contributing

Contributions are welcome!

- Keep changes small and focused.
- Follow formatting rules from `.editorconfig`.
- Add/update tests where applicable.

See [CONTRIBUTING.md](CONTRIBUTING.md) for more details.

## License

This project is licensed under the **GNU GPL v3.0** (or later).

- See [`LICENSE`](LICENSE)
- Copyright details: [`COPYRIGHT`](COPYRIGHT)

## Credits

**Author:** Herman Schoenfeld (<herman@sphere10.com>)

**Website:** [BlockchainSQL](https://sphere10.com/products/blockchainsql)

**Copyright:** © Herman Schoenfeld 2018 - Present. All rights reserved.
