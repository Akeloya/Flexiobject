using System;
using System.CommandLine;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FlexiObject.DbProvider;
using FlexiObject.DbProvider.Administration;
using FlexiOject.DbProvider;
using Microsoft.Data.SqlClient;
using Npgsql;

namespace FlexiObject.AppServer.Commands;

public static class ServerCommands
{
    public static Task<int> RunAsync(string[] args, Func<CancellationToken, Task> runServer)
        => Create(runServer).Parse(args).InvokeAsync();

    public static RootCommand Create(Func<CancellationToken, Task> runServer)
    {
        var root = new RootCommand("FlexiObject AppServer");
        root.SetAction(async (_, token) => { await runServer(token); return 0; });
        var serve = new Command("serve", "Запустить сервер с сохранёнными настройками.");
        serve.SetAction(async (_, token) => { await runServer(token); return 0; });
        root.Subcommands.Add(serve);
        var init = new Command("init-db", "Создать схему и начальные данные пустой БД.");
        var (provider, connection) = AddConnectionOptions(init);
        var password = new Option<string>("--admin-password") { Description = "Пароль Administrator.", DefaultValueFactory = _ => "Administrator" };
        init.Options.Add(password);
        init.SetAction(async (result, token) => await ExecuteAsync(async () =>
        {
            var factory = new DbContextFactory(Settings(result.GetValue(provider), result.GetValue(connection)));
            await new DatabaseInitializer(factory, new DatabaseMigrator(factory)).InitializeAsync(result.GetValue(password), token);
            Console.WriteLine("БД инициализирована. Пользователь: Administrator. Группа: Administrators.");
        }));
        root.Subcommands.Add(init);
        var clear = new Command("clear-db", "Удалить данные и прикладные таблицы, сохранив системную схему.");
        var (clearProvider, clearConnection) = AddConnectionOptions(clear);
        var backup = new Option<string>("--backup-path") { Description = "Новый файл бэкапа (для SQL Server путь на сервере БД)." };
        var noBackup = new Option<bool>("--no-backup") { Description = "Явно отключить резервное копирование." };
        var confirm = new Option<string>("--confirm") { Description = "Имя БД (для SQLite полный путь к файлу) вместо интерактивного подтверждения." };
        clear.Options.Add(backup);
        clear.Options.Add(noBackup);
        clear.Options.Add(confirm);
        clear.SetAction(async (result, token) => await ExecuteAsync(async () =>
        {
            var skip = result.GetValue(noBackup);
            var path = result.GetValue(backup);
            if (skip == !string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Укажите либо --backup-path, либо --no-backup.");
            var settings = Settings(result.GetValue(clearProvider), result.GetValue(clearConnection));
            var maintenance = new DatabaseMaintenance(settings);
            var expected = maintenance.DatabaseName;
            var confirmation = result.GetValue(confirm);
            if (confirmation == null)
            {
                if (Console.IsInputRedirected) throw new ArgumentException("Для неинтерактивного запуска требуется --confirm с именем БД.");
                Console.WriteLine($"Будут удалены все данные и прикладные таблицы БД: {expected}");
                Console.Write("Для подтверждения введите это имя: ");
                confirmation = Console.ReadLine();
            }
            if (!string.Equals(confirmation, expected, StringComparison.Ordinal))
                throw new ArgumentException("Подтверждение не совпадает с именем БД. Очистка отменена.");
            await maintenance.ClearAsync(path, skip, token);
            Console.WriteLine("БД очищена. Системная схема сохранена; можно выполнить init-db.");
        }));
        root.Subcommands.Add(clear);
        return root;
    }

    private static (Option<string>, Option<string>) AddConnectionOptions(Command command)
    {
        var provider = new Option<string>("--provider") { Required = true, Description = "Sqlite, SqlServer или PostgreSql." };
        provider.AcceptOnlyFromAmong("Sqlite", "SqlServer", "PostgreSql");
        var connection = new Option<string>("--connection-string") { Required = true, Description = "Строка подключения к целевой БД." };
        command.Options.Add(provider);
        command.Options.Add(connection);
        return (provider, connection);
    }

    private static AppDbSettings Settings(string provider, string connection)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connection);
        var settings = new AppDbSettings { DbType = provider switch {
            "Sqlite" => DbTypes.SQLight, "SqlServer" => DbTypes.MsSqlServer, "PostgreSql" => DbTypes.PostgreSql,
            _ => throw new ArgumentException("Неизвестная СУБД.") }, ConnectionString = connection };
        // Validate an explicit persistent target before either command opens a connection.
        _ = new DatabaseMaintenance(settings);
        return settings;
    }

    private static async Task<int> ExecuteAsync(Func<Task> action)
    {
        try { await action(); return 0; }
        catch (OperationCanceledException) { Console.Error.WriteLine("Операция отменена."); return 130; }
        catch (Exception exception) { Console.Error.WriteLine(ErrorMessage(exception)); return 1; }
    }

    internal static string ErrorMessage(Exception error) => error switch
    {
        SqlException sql when sql.Number == 50001 => "Файл резервной копии уже существует. Укажите новый путь; очистка отменена.",
        SqlException sql when sql.Number is 262 or 15247 or 229 or 916 or 4060 =>
            "SQL Server: недостаточно прав или БД недоступна. Для создания БД требуется CREATE DATABASE (например, роль dbcreator); для существующей БД — доступ и права изменения схемы. Для бэкапа требуется BACKUP DATABASE и доступ службы SQL Server к файлу.",
        SqlException sql => $"SQL Server: операция не выполнена (код {sql.Number}). Проверьте подключение, права и схему БД.",
        PostgresException pg when pg.SqlState == "42501" =>
            "PostgreSQL: недостаточно прав. Для создания БД требуется CREATEDB; для существующей БД — CONNECT и права изменения её схемы и таблиц.",
        PostgresException pg => $"PostgreSQL: операция не выполнена (SQLSTATE {pg.SqlState}). Проверьте подключение, права и схему БД.",
        NpgsqlException => "PostgreSQL: не удалось выполнить операцию. Проверьте доступность сервера и параметры подключения.",
        Microsoft.Data.Sqlite.SqliteException sqlite => $"SQLite: операция не выполнена (код {sqlite.SqliteErrorCode}). Проверьте путь, права доступа и блокировки файла.",
        ArgumentException or InvalidOperationException => error.Message,
        IOException => "Ошибка файловой операции. Проверьте путь, свободное место и права доступа.",
        _ => $"Операция не выполнена ({error.GetType().Name}). Данные подключения и пароль не выводятся."
    };
}
