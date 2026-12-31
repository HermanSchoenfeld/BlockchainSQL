# BlockchainSQL agent entrypoint

Use the [Sphere10 workspace master](<D:/Development/Sphere10/AGENTS.md>) and the centrally
registered physical Framework checkout. Keep only product facts and constraints
here; shared workflows, skills, roles and checkout state belong in the workspace.

SQL database, blockchain indexer, Windows service and web explorer for Bitcoin-based blockchains.

Preserve GPLv3 licensing, existing server forms, indexing and database semantics, service commands and saved user configuration. BlockchainSQL.Server is the Windows startup project. BlockchainSQL.Web is the companion ASP.NET Core explorer. Source scope: the Server, Processing, DataAccess, DataAccess.NHibernate, DataObjects, Web and Web data projects. Test scope: BlockchainSQL.NUnit. BlockchainSQL.Common and BlockchainSQL.Common.Tests are legacy projects outside the active solution.

Build: `dotnet build "BlockchainSQL All.sln" -c Release -p:BuildRevision=0`
Test: `dotnet test BlockchainSQL.NUnit/BlockchainSQL.NUnit.csproj -c Release -p:BuildRevision=0`
Launch: `dotnet run --project BlockchainSQL.Server/BlockchainSQL.Server.csproj -c Release -p:BuildRevision=0`

Active production project directories map to the canonical [source scope](../agents/knowledge/framework/scopes/source.md).
`BlockchainSQL.NUnit/**` maps to the canonical [test scope](../agents/knowledge/framework/scopes/tests.md).
Package mode uses `BlockchainSQL.Packages.sln` or `UseSphere10FrameworkSource=false` for direct project commands.
SQL Server integration tests are opt-in and use `BLOCKCHAINSQL_TEST_SQLSERVER_CONNECTION_STRING` for a test server with create/drop database permission, and optionally `BLOCKCHAINSQL_TEST_SQLSERVER_DATA_DIRECTORY` for the folder of the scratch databases' files.
`InstallWizardTests` opens windows on the desktop. Leave it out of unattended runs with `--filter "FullyQualifiedName!~InstallWizardTests"`.
Existing data is never changed without an explicit choice. The README section "Existing data" states the rules for generating databases and for installing and uninstalling the service.
