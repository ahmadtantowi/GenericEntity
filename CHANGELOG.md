# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- Zero-boilerplate `AppDbContext<TContext, TEntity>` base class with automatic entity registration and generic entity set access.
- Multi-assembly entity and configuration discovery through `ApplyEntityRegistration<TEntity>()`.
- `AddGenericEntityDbContext<TContext, TContract>()` for registering a context and its contract with the same service lifetime.

### Fixed

- Entity configuration discovery now recognizes direct `IEntityTypeConfiguration<T>` implementations and configurations stored outside the entity assembly.

## [0.3.0] - 2026-12-30

### Breaking Changes

- The library now targets .NET 10 and requires EF Core 10. The `netcoreapp3.1`, `net5.0`, and `net6.0` targets have been removed. Consumers that cannot move to .NET 10 must remain on version 0.2.0.
- No public library APIs were changed in this release.

### Added

- Characterization tests covering entity discovery and registration, custom entity configuration, context isolation, property helpers, CRUD through `IAppDbContext<TEntity>`, and transaction rollback.
- CI now runs tests and checks for vulnerable direct and transitive NuGet dependencies on pushes and pull requests.
- NuGet package metadata now includes the repository README and declares the MIT license using the modern `PackageLicenseExpression` field.
- Release workflow with tag/version verification, dependency audit, build and test gates, a protected `release` GitHub environment, and NuGet Trusted Publishing through short-lived OIDC credentials.
- Release instructions in `RELEASING.md`.

### Changed

- Upgraded the library to target `net10.0` and depend on `Microsoft.EntityFrameworkCore` 10.0.16.
- Upgraded the sample application to .NET 10, EF Core 10.0.16, and Swashbuckle 10.3.1, and updated its OpenAPI namespace import.
- Upgraded the test project to EF Core SQLite 10.0.16 and removed its temporary SQLite native-bundle override.
- Documented the .NET 10 and EF Core 10 requirements in the README.
- Bumped the package version to 0.3.0.

### Security

- Removed the known vulnerable transitive NuGet audit findings present in 0.2.0 for `Microsoft.Extensions.Caching.Memory`, `SQLitePCLRaw.lib.e_sqlite3`, and `Swashbuckle.AspNetCore.SwaggerUI`.
- Removed the previous automatic tag publishing workflow and its third-party action access to a long-lived NuGet API key.
- Pinned CI and release GitHub Actions to immutable commit SHAs and restricted workflow permissions by default.

## [0.2.0] - 2022-01-25

### Added

- Multi-targeting support for .NET Core 3.1, .NET 5, and .NET 6.
- Improved selection of entity classes from the entity assembly.
- Updated sample database migration.

## [0.1.0] - 2021-08-22

### Added

- Initial release: generic `AppDbContext<TContext>`, entity registration via `ApplyEntityRegistration()`, `IAppDbContext<TEntity>.Entity<TEntity>()`, entity builder property helpers, and a sample blog API.

[Unreleased]: https://github.com/ahmadtantowi/GenericEntity/compare/0.3.0...master
[0.3.0]: https://github.com/ahmadtantowi/GenericEntity/releases/tag/0.3.0
[0.2.0]: https://github.com/ahmadtantowi/GenericEntity/releases/tag/0.2.0
[0.1.0]: https://github.com/ahmadtantowi/GenericEntity/releases/tag/0.1.0
