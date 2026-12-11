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

[![BlockchainSQL Scanner UI](https://sphere10.com/files/037f687f-8e3c-459b-ad40-f69ed166a1fa/Untitled.png)](https://sphere10.com/products/blockchainsql)

### Web Explorer

[![BlockchainSQL Web Explorer](https://sphere10.com/files/78f27e7c-48fd-40d2-be9f-922ecf632f68/Untitled.png)](https://sphere10.com/products/blockchainsql)

## Documentation & Resources

Sphere10 provides additional end-user documentation and resources:

- [Product Page](https://sphere10.com/products/blockchainsql)
- [BlockchainSQL Manual](https://sphere10.com/products/blockchainsql/manual)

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

`BlockchainSQL.Packages.sln` contains only the product projects and selects package mode. `Directory.Build.props` pins Framework to the released `3.2.3`, which `NuGet.Config` restores from nuget.org with every other dependency.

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

Add `-p:UseSphere10FrameworkSource=false` to test against the pinned packages. SQL Server organizer tests are explicitly selected integration tests. They require `BLOCKCHAINSQL_TEST_SQLSERVER_CONNECTION_STRING` to contain a connection string for a test server with permission to create and drop databases. They create uniquely named databases and remove them after the fixture.

```powershell
dotnet test BlockchainSQL.NUnit/BlockchainSQL.NUnit.csproj -c Release -p:BuildRevision=0 --filter TestCategory=SQLServer
```

### Run and publish

Open `BlockchainSQL All.sln` for source references, or `BlockchainSQL.Packages.sln` for packages, and select `BlockchainSQL.Server` as the startup project. The existing service installation and management operations require administrator privileges.

```powershell
dotnet run --project BlockchainSQL.Server/BlockchainSQL.Server.csproj -c Release -p:BuildRevision=0
dotnet run --project BlockchainSQL.Web/BlockchainSQL.Web.csproj -c Release -p:BuildRevision=0
```

The server's install wizard asks one thing per step: the installation directory, the blockchain database, the trusted node, the scanner and the optional web explorer, whose web database and blockchain database steps appear only when it is enabled. A review step lists the choices and whether to start the service, and **Install** installs it. Existing user settings retain their type identities. The web launch profile listens at `http://localhost:5000`.

Publish the server and web application together:

```powershell
./Build-Portable.ps1
./Build-Portable.ps1 -UseSphere10FrameworkSource $false
```

The default output is `artifacts/portable`, with the web application in its `web` subdirectory. Use `-OutputDirectory` to choose another destination. Keep the published runtime configuration, dependency manifests, libraries and static files together.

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
