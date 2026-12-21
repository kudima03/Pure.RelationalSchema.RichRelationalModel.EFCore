using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Bool;
using Pure.Primitives.Number;
using Pure.RelationalSchema.RichRelationalModel.EFCore.Models;
using Guid = Pure.Primitives.Guid.Guid;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Tests;

public sealed class RelationalSchemaDbContextPersistenceTests : IDisposable
{
    private readonly SqliteConnection _connection;

    private readonly IGuid _intTypeId = new Guid();

    private readonly IGuid _textTypeId = new Guid();

    private readonly IGuid _schemaId = new Guid();

    private readonly IGuid _usersId = new Guid();

    private readonly IGuid _ordersId = new Guid();

    private readonly IGuid _indexId = new Guid();

    private readonly IGuid _foreignKeyId = new Guid();

    public RelationalSchemaDbContextPersistenceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        using RelationalSchemaDbContext context = Context();
        _ = context.Database.EnsureCreated();
        Seed(context);
    }

    [Fact]
    public void TableColumnsKeepTheirOrder()
    {
        using RelationalSchemaDbContext context = Context();
        TableEFCoreModel users = context
            .Tables.Include(table => table.ColumnsNavigation)
            .AsEnumerable()
            .Single(table => table.Id.GuidValue == _usersId.GuidValue);
        Assert.Equal(
            ["Id", "Region", "Name"],
            users.Columns.Select(column => column.Name.TextValue)
        );
    }

    [Fact]
    public void IndexColumnsKeepTheirOrder()
    {
        using RelationalSchemaDbContext context = Context();
        IndexEFCoreModel index = context
            .Indexes.Include(index => index.ColumnsNavigation)
                .ThenInclude(column => column.ColumnNavigation)
            .AsEnumerable()
            .Single(index => index.Id.GuidValue == _indexId.GuidValue);
        Assert.Equal(
            ["Region", "Id"],
            index.Columns.Select(column => column.Name.TextValue)
        );
    }

    [Fact]
    public void ForeignKeyKeepsItsColumnPairs()
    {
        using RelationalSchemaDbContext context = Context();
        ForeignKeyEFCoreModel foreignKey = context
            .ForeignKeys.Include(foreignKey => foreignKey.ColumnsNavigation)
                .ThenInclude(column => column.ReferencingColumnNavigation)
            .Include(foreignKey => foreignKey.ColumnsNavigation)
                .ThenInclude(column => column.ReferencedColumnNavigation)
            .AsEnumerable()
            .Single(foreignKey => foreignKey.Id.GuidValue == _foreignKeyId.GuidValue);
        Assert.Equal(
            ["UserId -> Id", "Region -> Region"],
            foreignKey.ReferencingColumns.Zip(
                foreignKey.ReferencedColumns,
                (referencing, referenced) =>
                    $"{referencing.Name.TextValue} -> {referenced.Name.TextValue}"
            )
        );
    }

    [Fact]
    public void IndexColumnsDbSetReadsStoredIndexColumns()
    {
        using RelationalSchemaDbContext context = Context();
        Assert.Equal(
            ["0 Region", "1 Id"],
            context
                .IndexColumns.Include(column => column.ColumnNavigation)
                .AsEnumerable()
                .Where(column => column.IndexId.GuidValue == _indexId.GuidValue)
                .Select(column =>
                    $"{column.Position.NumberValue} {column.ColumnNavigation.Name.TextValue}"
                )
                .Order(StringComparer.Ordinal)
        );
    }

    [Fact]
    public void ForeignKeyColumnsDbSetReadsStoredColumnPairs()
    {
        using RelationalSchemaDbContext context = Context();
        Assert.Equal(
            ["0 UserId -> Id", "1 Region -> Region"],
            context
                .ForeignKeyColumns.Include(column => column.ReferencingColumnNavigation)
                .Include(column => column.ReferencedColumnNavigation)
                .AsEnumerable()
                .Where(column => column.ForeignKeyId.GuidValue == _foreignKeyId.GuidValue)
                .Select(column =>
                    $"{column.Position.NumberValue} "
                    + $"{column.ReferencingColumnNavigation.Name.TextValue} -> "
                    + $"{column.ReferencedColumnNavigation.Name.TextValue}"
                )
                .Order(StringComparer.Ordinal)
        );
    }

    [Fact]
    public void DuplicateColumnPositionInTableIsRejected()
    {
        using RelationalSchemaDbContext context = Context();
        _ = context.Columns.Add(
            new ColumnEFCoreModel(
                new Guid(),
                _usersId,
                new Int(2),
                new String("Duplicate"),
                _textTypeId
            )
        );
        DbUpdateException exception = Assert.Throws<DbUpdateException>(() =>
            context.SaveChanges()
        );
        Assert.Contains(
            "UNIQUE constraint failed: Columns.TableId, Columns.Position",
            exception.InnerException!.Message,
            StringComparison.Ordinal
        );
    }

    [Fact]
    public void UsedColumnTypeCannotBeDeleted()
    {
        using (RelationalSchemaDbContext context = Context())
        {
            _ = context.ColumnTypes.Remove(
                context
                    .ColumnTypes.AsEnumerable()
                    .Single(type => type.Id.GuidValue == _intTypeId.GuidValue)
            );
            DbUpdateException exception = Assert.Throws<DbUpdateException>(() =>
                context.SaveChanges()
            );
            Assert.Contains(
                "FOREIGN KEY constraint failed",
                exception.InnerException!.Message,
                StringComparison.Ordinal
            );
        }
        using RelationalSchemaDbContext verification = Context();
        Assert.Equal(2, verification.ColumnTypes.Count());
        Assert.Equal(6, verification.Columns.Count());
    }

    [Fact]
    public void DeletedSchemaTakesItsContentButKeepsColumnTypes()
    {
        using (RelationalSchemaDbContext context = Context())
        {
            _ = context.Schemas.Remove(
                context
                    .Schemas.AsEnumerable()
                    .Single(schema => schema.Id.GuidValue == _schemaId.GuidValue)
            );
            _ = context.SaveChanges();
        }
        using RelationalSchemaDbContext verification = Context();
        Assert.Equal(0, verification.Tables.Count());
        Assert.Equal(0, verification.Columns.Count());
        Assert.Equal(0, verification.Indexes.Count());
        Assert.Equal(0, verification.IndexColumns.Count());
        Assert.Equal(0, verification.ForeignKeys.Count());
        Assert.Equal(0, verification.ForeignKeyColumns.Count());
        Assert.Equal(2, verification.ColumnTypes.Count());
    }

    public void Dispose()
    {
        _connection.Dispose();
    }

    private static ColumnEFCoreModel Column(
        IGuid tableId,
        int position,
        string name,
        ColumnTypeEFCoreModel type
    )
    {
        return new ColumnEFCoreModel(
            new Guid(),
            tableId,
            new Int(position),
            new String(name),
            type.Id,
            type
        );
    }

    private RelationalSchemaDbContext Context()
    {
        return new RelationalSchemaDbContext(
            new DbContextOptionsBuilder<RelationalSchemaDbContext>()
                .UseSqlite(_connection)
                .Options
        );
    }

    private void Seed(RelationalSchemaDbContext context)
    {
        ColumnTypeEFCoreModel intType = new ColumnTypeEFCoreModel(
            _intTypeId,
            new String("int")
        );
        ColumnTypeEFCoreModel textType = new ColumnTypeEFCoreModel(
            _textTypeId,
            new String("text")
        );
        ColumnEFCoreModel userId = Column(_usersId, 0, "Id", intType);
        ColumnEFCoreModel userRegion = Column(_usersId, 1, "Region", textType);
        ColumnEFCoreModel userName = Column(_usersId, 2, "Name", textType);
        ColumnEFCoreModel orderId = Column(_ordersId, 0, "Id", intType);
        ColumnEFCoreModel orderUserId = Column(_ordersId, 1, "UserId", intType);
        ColumnEFCoreModel orderRegion = Column(_ordersId, 2, "Region", textType);
        TableEFCoreModel users = new TableEFCoreModel(
            _usersId,
            _schemaId,
            new String("Users"),
            [userName, userRegion, userId],
            [
                new IndexEFCoreModel(
                    _indexId,
                    _usersId,
                    new True(),
                    [
                        new IndexColumnEFCoreModel(
                            _indexId,
                            new Int(1),
                            userId.Id,
                            userId
                        ),
                        new IndexColumnEFCoreModel(
                            _indexId,
                            new Int(0),
                            userRegion.Id,
                            userRegion
                        ),
                    ]
                ),
            ]
        );
        TableEFCoreModel orders = new TableEFCoreModel(
            _ordersId,
            _schemaId,
            new String("Orders"),
            [orderRegion, orderUserId, orderId],
            []
        );
        List<ForeignKeyEFCoreModel> foreignKeys =
        [
            new ForeignKeyEFCoreModel(
                _foreignKeyId,
                _schemaId,
                _ordersId,
                orders,
                _usersId,
                users,
                [
                    new ForeignKeyColumnEFCoreModel(
                        _foreignKeyId,
                        new Int(1),
                        orderRegion.Id,
                        orderRegion,
                        userRegion.Id,
                        userRegion
                    ),
                    new ForeignKeyColumnEFCoreModel(
                        _foreignKeyId,
                        new Int(0),
                        orderUserId.Id,
                        orderUserId,
                        userId.Id,
                        userId
                    ),
                ]
            ),
        ];
        _ = context.Schemas.Add(
            new SchemaEFCoreModel(
                _schemaId,
                new String("shop"),
                [orders, users],
                foreignKeys
            )
        );
        _ = context.SaveChanges();
    }
}
