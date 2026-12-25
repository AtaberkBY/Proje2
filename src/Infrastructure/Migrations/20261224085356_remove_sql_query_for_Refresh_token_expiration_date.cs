using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261224085356_remove_sql_query_for_Refresh_token_expiration_date : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<DateTime>(
            name: "ExpirationDate",
            table: "RefreshTokens",
            type: "timestamp with time zone",
            nullable: false,
            oldClrType: typeof(DateTime),
            oldType: "timestamp with time zone",
            oldDefaultValueSql: "now() + interval '7 days'");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<DateTime>(
            name: "ExpirationDate",
            table: "RefreshTokens",
            type: "timestamp with time zone",
            nullable: false,
            defaultValueSql: "now() + interval '7 days'",
            oldClrType: typeof(DateTime),
            oldType: "timestamp with time zone");
    }
}
