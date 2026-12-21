# Pure.RelationalSchema.RichRelationalModel.EFCore

Entity Framework Core `DbContext` for the **Pure.RelationalSchema** RichRelationalModel — maps schema, table, column, column type, foreign key, and index entities to a relational database.

[![.NET build & test](https://github.com/kudima03/Pure.RelationalSchema.RichRelationalModel.EFCore/actions/workflows/build-and-test.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.RelationalSchema.RichRelationalModel.EFCore/actions/workflows/build-and-test.yml)
[![Build and Deploy](https://github.com/kudima03/Pure.RelationalSchema.RichRelationalModel.EFCore/actions/workflows/publish-nuget.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.RelationalSchema.RichRelationalModel.EFCore/actions/workflows/publish-nuget.yml)
[![NuGet](https://img.shields.io/nuget/v/Pure.RelationalSchema.RichRelationalModel.EFCore)](https://www.nuget.org/packages/Pure.RelationalSchema.RichRelationalModel.EFCore)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## Overview

`Pure.RelationalSchema.RichRelationalModel.EFCore` provides a ready-to-use EF Core `DbContext` for persisting relational schema metadata modelled with the Pure.RelationalSchema RichRelationalModel. It exposes typed `DbSet<T>` properties for every aggregate root and applies the full set of EF Core model configurations on startup.

Column order is stored: every column has a `Position` within its table, and every index column and foreign key column pair has a `Position` within its index or foreign key. Composite indexes and foreign keys therefore keep their column order, and each referencing column stays paired with its referenced column.

## Public API

| Type | Kind | Description |
|------|------|-------------|
| `RelationalSchemaDbContext` | `sealed class` | EF Core `DbContext` for the relational schema domain. Primary constructor accepts `DbContextOptions<RelationalSchemaDbContext>`. |

### `RelationalSchemaDbContext` — DbSets

| Property | Entity type | Description |
|----------|-------------|-------------|
| `Schemas` | `SchemaEFCoreModel` | Root schema aggregates |
| `Tables` | `TableEFCoreModel` | Tables belonging to a schema |
| `Columns` | `ColumnEFCoreModel` | Columns belonging to a table |
| `ColumnTypes` | `ColumnTypeEFCoreModel` | Column type lookup entries |
| `ForeignKeys` | `ForeignKeyEFCoreModel` | Foreign key relationships |
| `Indexes` | `IndexEFCoreModel` | Table indexes |
| `IndexColumns` | `IndexColumnEFCoreModel` | Columns of an index, with their position |
| `ForeignKeyColumns` | `ForeignKeyColumnEFCoreModel` | Referencing and referenced column pairs of a foreign key, with their position |

`OnModelCreating` applies `SchemaConfiguration`, `TableConfiguration`, `ColumnConfiguration`, `ColumnTypeConfiguration`, `IndexConfiguration`, `IndexColumnConfiguration`, `ForeignKeyConfiguration`, and `ForeignKeyColumnConfiguration` from the companion configurations package.

### Delete behaviour

Column types are a shared lookup, so deleting a column type that a column still uses throws `DbUpdateException` and deletes nothing (`DeleteBehavior.Restrict`). Every other relationship cascades: deleting a schema deletes its tables, columns, indexes and foreign keys with their column rows, and keeps the column types.

The EF Core models throw `NotSupportedException` from `Equals`, `GetHashCode` and `ToString`: compare their `Id` values instead.

## Dependencies

- [`Pure.RelationalSchema.RichRelationalModel.EFCore.Models`](https://github.com/kudima03/Pure.RelationalSchema.RichRelationalModel.EFCore.Models) — EF Core entity records
- [`Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations`](https://github.com/kudima03/Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations) — EF Core type configurations
