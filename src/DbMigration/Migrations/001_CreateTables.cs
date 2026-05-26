using FluentMigrator;

namespace DbMigration.Migrations;

[Migration(202405210001)]
public class CreateTables : Migration
{
    public override void Up()
    {
        Create.Table("currency")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("name").AsString(50).NotNullable().Unique()
            .WithColumn("rate").AsDecimal(18, 6).NotNullable();

        Create.Table("user")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("name").AsString(100).NotNullable().Unique()
            .WithColumn("password").AsString(200).NotNullable();

        Create.Table("user_favorite")
            .WithColumn("user_id").AsInt32().NotNullable()
            .WithColumn("currency_id").AsInt32().NotNullable();

        Create.PrimaryKey("pk_user_favorite")
            .OnTable("user_favorite")
            .Columns("user_id", "currency_id");

        Create.ForeignKey("fk_user_favorite_user")
            .FromTable("user_favorite").ForeignColumn("user_id")
            .ToTable("user").PrimaryColumn("id")
            .OnDelete(System.Data.Rule.Cascade);

        Create.ForeignKey("fk_user_favorite_currency")
            .FromTable("user_favorite").ForeignColumn("currency_id")
            .ToTable("currency").PrimaryColumn("id")
            .OnDelete(System.Data.Rule.Cascade);

        Create.Table("revoked_token")
            .WithColumn("jti").AsString(64).PrimaryKey()
            .WithColumn("expires_at").AsDateTime().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("revoked_token");
        Delete.Table("user_favorite");
        Delete.Table("user");
        Delete.Table("currency");
    }
}
