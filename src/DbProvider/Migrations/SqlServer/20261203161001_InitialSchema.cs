using System;
using FlexiObject.DbProvider.Migrations;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlexiOject.DbProvider.Migrations.SqlServer;

public partial class _20261203161001_InitialSchema : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        MigrationScript.Apply(migrationBuilder, "FlexiObject.DbProvider.Migrations.SqlServer.InitialSchema.sql");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        throw new NotSupportedException("This migration adopts existing legacy data. Automatic rollback to an empty schema is not supported.");
    }
}
