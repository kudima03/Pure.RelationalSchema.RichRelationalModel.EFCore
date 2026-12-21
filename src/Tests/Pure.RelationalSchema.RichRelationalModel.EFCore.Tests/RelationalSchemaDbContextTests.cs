using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Pure.RelationalSchema.RichRelationalModel.EFCore.Models;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Tests;

public sealed class RelationalSchemaDbContextTests(
    RelationalSchemaDbContextFixture fixture
) : IClassFixture<RelationalSchemaDbContextFixture>
{
    [Fact]
    public void SchemasDbSetIsNotNull()
    {
        Assert.NotNull(fixture.Context.Schemas);
    }

    [Fact]
    public void TablesDbSetIsNotNull()
    {
        Assert.NotNull(fixture.Context.Tables);
    }

    [Fact]
    public void ColumnsDbSetIsNotNull()
    {
        Assert.NotNull(fixture.Context.Columns);
    }

    [Fact]
    public void ColumnTypesDbSetIsNotNull()
    {
        Assert.NotNull(fixture.Context.ColumnTypes);
    }

    [Fact]
    public void ForeignKeysDbSetIsNotNull()
    {
        Assert.NotNull(fixture.Context.ForeignKeys);
    }

    [Fact]
    public void IndexesDbSetIsNotNull()
    {
        Assert.NotNull(fixture.Context.Indexes);
    }

    [Fact]
    public void IndexColumnsDbSetHoldsIndexColumns()
    {
        Assert.Equal(
            typeof(IndexColumnEFCoreModel),
            fixture.Context.IndexColumns.EntityType.ClrType
        );
    }

    [Fact]
    public void ForeignKeyColumnsDbSetHoldsForeignKeyColumns()
    {
        Assert.Equal(
            typeof(ForeignKeyColumnEFCoreModel),
            fixture.Context.ForeignKeyColumns.EntityType.ClrType
        );
    }

    [Fact]
    public void OnModelCreatingRegistersSchemaEntity()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(SchemaEFCoreModel)
        );
        Assert.NotNull(entityType);
    }

    [Fact]
    public void OnModelCreatingRegistersTableEntity()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(TableEFCoreModel)
        );
        Assert.NotNull(entityType);
    }

    [Fact]
    public void OnModelCreatingRegistersColumnEntity()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ColumnEFCoreModel)
        );
        Assert.NotNull(entityType);
    }

    [Fact]
    public void OnModelCreatingRegistersColumnTypeEntity()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ColumnTypeEFCoreModel)
        );
        Assert.NotNull(entityType);
    }

    [Fact]
    public void OnModelCreatingRegistersForeignKeyEntity()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ForeignKeyEFCoreModel)
        );
        Assert.NotNull(entityType);
    }

    [Fact]
    public void OnModelCreatingRegistersIndexEntity()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(IndexEFCoreModel)
        );
        Assert.NotNull(entityType);
    }

    [Fact]
    public void OnModelCreatingRegistersIndexColumnEntity()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(IndexColumnEFCoreModel)
        );
        Assert.NotNull(entityType);
    }

    [Fact]
    public void OnModelCreatingRegistersForeignKeyColumnEntity()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ForeignKeyColumnEFCoreModel)
        );
        Assert.NotNull(entityType);
    }

    [Fact]
    public void ModelHasNoJoinEntities()
    {
        Assert.Equal(
            [
                typeof(ColumnEFCoreModel),
                typeof(ColumnTypeEFCoreModel),
                typeof(ForeignKeyColumnEFCoreModel),
                typeof(ForeignKeyEFCoreModel),
                typeof(IndexColumnEFCoreModel),
                typeof(IndexEFCoreModel),
                typeof(SchemaEFCoreModel),
                typeof(TableEFCoreModel),
            ],
            fixture
                .Context.Model.GetEntityTypes()
                .Select(entityType => entityType.ClrType)
                .OrderBy(type => type.Name, StringComparer.Ordinal)
        );
    }

    [Fact]
    public void SchemaEntityHasPrimaryKey()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(SchemaEFCoreModel)
        );
        Assert.NotNull(entityType?.FindPrimaryKey());
    }

    [Fact]
    public void TableEntityHasPrimaryKey()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(TableEFCoreModel)
        );
        Assert.NotNull(entityType?.FindPrimaryKey());
    }

    [Fact]
    public void ColumnEntityHasPrimaryKey()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ColumnEFCoreModel)
        );
        Assert.NotNull(entityType?.FindPrimaryKey());
    }

    [Fact]
    public void ColumnTypeEntityHasPrimaryKey()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ColumnTypeEFCoreModel)
        );
        Assert.NotNull(entityType?.FindPrimaryKey());
    }

    [Fact]
    public void ForeignKeyEntityHasPrimaryKey()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ForeignKeyEFCoreModel)
        );
        Assert.NotNull(entityType?.FindPrimaryKey());
    }

    [Fact]
    public void IndexEntityHasPrimaryKey()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(IndexEFCoreModel)
        );
        Assert.NotNull(entityType?.FindPrimaryKey());
    }

    [Fact]
    public void IndexColumnEntityHasIndexAndColumnAsPrimaryKey()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(IndexColumnEFCoreModel)
        );
        Assert.Equal(
            [
                nameof(IndexColumnEFCoreModel.IndexId),
                nameof(IndexColumnEFCoreModel.ColumnId),
            ],
            entityType!.FindPrimaryKey()!.Properties.Select(property => property.Name)
        );
    }

    [Fact]
    public void ForeignKeyColumnEntityHasForeignKeyAndReferencingColumnAsPrimaryKey()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ForeignKeyColumnEFCoreModel)
        );
        Assert.Equal(
            [
                nameof(ForeignKeyColumnEFCoreModel.ForeignKeyId),
                nameof(ForeignKeyColumnEFCoreModel.ReferencingColumnId),
            ],
            entityType!.FindPrimaryKey()!.Properties.Select(property => property.Name)
        );
    }

    [Fact]
    public void TableEntityHasForeignKeyToSchema()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(TableEFCoreModel)
        );
        Assert.Contains(
            entityType!.GetForeignKeys(),
            fk => fk.PrincipalEntityType.ClrType == typeof(SchemaEFCoreModel)
        );
    }

    [Fact]
    public void ColumnEntityHasForeignKeyToTable()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ColumnEFCoreModel)
        );
        Assert.Contains(
            entityType!.GetForeignKeys(),
            fk => fk.PrincipalEntityType.ClrType == typeof(TableEFCoreModel)
        );
    }

    [Fact]
    public void ColumnEntityHasForeignKeyToColumnType()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ColumnEFCoreModel)
        );
        Assert.Contains(
            entityType!.GetForeignKeys(),
            fk => fk.PrincipalEntityType.ClrType == typeof(ColumnTypeEFCoreModel)
        );
    }

    [Fact]
    public void IndexEntityHasForeignKeyToTable()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(IndexEFCoreModel)
        );
        Assert.Contains(
            entityType!.GetForeignKeys(),
            fk => fk.PrincipalEntityType.ClrType == typeof(TableEFCoreModel)
        );
    }

    [Fact]
    public void ForeignKeyEntityHasForeignKeyToTable()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ForeignKeyEFCoreModel)
        );
        Assert.Contains(
            entityType!.GetForeignKeys(),
            fk => fk.PrincipalEntityType.ClrType == typeof(TableEFCoreModel)
        );
    }

    [Fact]
    public void ForeignKeyEntityHasForeignKeyToSchema()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ForeignKeyEFCoreModel)
        );
        Assert.Contains(
            entityType!.GetForeignKeys(),
            fk => fk.PrincipalEntityType.ClrType == typeof(SchemaEFCoreModel)
        );
    }

    [Fact]
    public void ColumnEntityForeignKeyToColumnTypeRestrictsDelete()
    {
        Assert.Equal(
            DeleteBehavior.Restrict,
            ForeignKey(
                typeof(ColumnEFCoreModel),
                nameof(ColumnEFCoreModel.TypeId)
            ).DeleteBehavior
        );
    }

    [Fact]
    public void IndexColumnEntityHasForeignKeyToIndex()
    {
        Assert.Equal(
            typeof(IndexEFCoreModel),
            ForeignKey(
                typeof(IndexColumnEFCoreModel),
                nameof(IndexColumnEFCoreModel.IndexId)
            ).PrincipalEntityType.ClrType
        );
    }

    [Fact]
    public void IndexColumnEntityHasForeignKeyToColumn()
    {
        Assert.Equal(
            typeof(ColumnEFCoreModel),
            ForeignKey(
                typeof(IndexColumnEFCoreModel),
                nameof(IndexColumnEFCoreModel.ColumnId)
            ).PrincipalEntityType.ClrType
        );
    }

    [Fact]
    public void ForeignKeyColumnEntityHasForeignKeyToForeignKey()
    {
        Assert.Equal(
            typeof(ForeignKeyEFCoreModel),
            ForeignKey(
                typeof(ForeignKeyColumnEFCoreModel),
                nameof(ForeignKeyColumnEFCoreModel.ForeignKeyId)
            ).PrincipalEntityType.ClrType
        );
    }

    [Fact]
    public void ForeignKeyColumnEntityHasForeignKeyToReferencingColumn()
    {
        Assert.Equal(
            typeof(ColumnEFCoreModel),
            ForeignKey(
                typeof(ForeignKeyColumnEFCoreModel),
                nameof(ForeignKeyColumnEFCoreModel.ReferencingColumnId)
            ).PrincipalEntityType.ClrType
        );
    }

    [Fact]
    public void ForeignKeyColumnEntityHasForeignKeyToReferencedColumn()
    {
        Assert.Equal(
            typeof(ColumnEFCoreModel),
            ForeignKey(
                typeof(ForeignKeyColumnEFCoreModel),
                nameof(ForeignKeyColumnEFCoreModel.ReferencedColumnId)
            ).PrincipalEntityType.ClrType
        );
    }

    [Fact]
    public void ColumnEntityHasUniqueIndexOnTableAndPosition()
    {
        Assert.True(
            Index(
                typeof(ColumnEFCoreModel),
                nameof(ColumnEFCoreModel.TableId),
                nameof(ColumnEFCoreModel.Position)
            ).IsUnique
        );
    }

    [Fact]
    public void IndexColumnEntityHasUniqueIndexOnIndexAndPosition()
    {
        Assert.True(
            Index(
                typeof(IndexColumnEFCoreModel),
                nameof(IndexColumnEFCoreModel.IndexId),
                nameof(IndexColumnEFCoreModel.Position)
            ).IsUnique
        );
    }

    [Fact]
    public void ForeignKeyColumnEntityHasUniqueIndexOnForeignKeyAndPosition()
    {
        Assert.True(
            Index(
                typeof(ForeignKeyColumnEFCoreModel),
                nameof(ForeignKeyColumnEFCoreModel.ForeignKeyId),
                nameof(ForeignKeyColumnEFCoreModel.Position)
            ).IsUnique
        );
    }

    private IForeignKey ForeignKey(Type entity, string property)
    {
        return Assert.Single(
            fixture.Context.Model.FindEntityType(entity)!.GetForeignKeys(),
            foreignKey => foreignKey.Properties.Single().Name == property
        );
    }

    private IIndex Index(Type entity, params string[] properties)
    {
        return Assert.Single(
            fixture.Context.Model.FindEntityType(entity)!.GetIndexes(),
            index =>
                index
                    .Properties.Select(property => property.Name)
                    .SequenceEqual(properties)
        );
    }
}
