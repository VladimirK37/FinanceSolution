using FluentMigrator;

namespace DbMigration.Migrations;

[Migration(202405210002)]
public class AddRefreshTokens : Migration
{
    public override void Up()
    {
        Create.Table("refresh_token")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("user_id").AsInt32().NotNullable()
            .WithColumn("token_hash").AsString(128).NotNullable().Unique()
            .WithColumn("expires_at").AsDateTime().NotNullable()
            .WithColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("revoked_at").AsDateTime().Nullable();

        Create.ForeignKey("fk_refresh_token_user")
            .FromTable("refresh_token").ForeignColumn("user_id")
            .ToTable("user").PrimaryColumn("id")
            .OnDelete(System.Data.Rule.Cascade);

        Create.Index("ix_refresh_token_user_id").OnTable("refresh_token").OnColumn("user_id");
    }

    public override void Down() => Delete.Table("refresh_token");
}
