using System;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Migrations;

namespace FlexiObject.DbProvider.Migrations;

internal static class MigrationScript
{
    internal static void Apply(MigrationBuilder builder, string resourceName)
    {
        using var stream = typeof(MigrationScript).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Missing migration resource: {resourceName}");
        using var reader = new StreamReader(stream);
        foreach (var batch in Regex.Split(reader.ReadToEnd(), @"^\s*GO\s*$", RegexOptions.Multiline))
            if (!string.IsNullOrWhiteSpace(batch))
                builder.Sql(batch);
    }
}
