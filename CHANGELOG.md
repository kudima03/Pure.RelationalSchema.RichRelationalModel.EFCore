# Changelog

All notable changes to Pure.RelationalSchema.RichRelationalModel.EFCore are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.1.0.0] - 2026-12-21

### Added

- **`IndexColumns`** and **`ForeignKeyColumns`** `DbSet` properties on
  `RelationalSchemaDbContext` for `IndexColumnEFCoreModel` and
  `ForeignKeyColumnEFCoreModel`.
- Model tests for the new entities and SQLite round-trip tests for column order,
  foreign key column pairs, unique positions and delete behaviour.

### Changed

- **Breaking:** Updated `Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations`
  to `0.1.0-preview.1.0.0`, which brings
  `Pure.RelationalSchema.RichRelationalModel.EFCore.Models` `0.1.0-preview.1.0.0`.
  `RelationalSchemaDbContext` now also applies `IndexColumnConfiguration` and
  `ForeignKeyColumnConfiguration`. The order of table, index and foreign key
  columns is stored: previously a composite index `(a, b)` could come back as
  `(b, a)`, and a composite foreign key could pair a referencing column with the
  wrong referenced column.
- **Breaking:** Existing databases need a migration. Columns get a required
  `Position` with a unique index on (`TableId`, `Position`); the old index and
  foreign key join tables are dropped and replaced by the `IndexColumns` and
  `ForeignKeyColumns` tables. The old data never stored an order, so the order of
  composite index and foreign key columns cannot be recovered from it: re-save the
  schemas from their source after migrating.
- **Breaking:** The column → column type foreign key uses `DeleteBehavior.Restrict`
  instead of cascade delete. Deleting a column type that a column still uses throws
  `DbUpdateException` and deletes nothing; previously it deleted every column of
  that type. The migration drops this foreign key and adds it again with
  `ON DELETE RESTRICT`; data is kept.
- **Breaking:** `Equals`, `GetHashCode` and `ToString` throw `NotSupportedException`
  on every model: compare the `Id` values instead. A navigation collection passed to
  a model you add to the context must be a `List<T>`.
- **Breaking:** The dependencies now bring `Pure.Primitives` 4.1.0 instead of 3.8.0.
  There, `Equals` throws `NotSupportedException` on every primitive and the
  `Current*` types read UTC.
