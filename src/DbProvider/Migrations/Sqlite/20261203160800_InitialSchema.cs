using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlexiOject.DbProvider.Migrations.Sqlite;

/// <inheritdoc />
public partial class _20261203160800_InitialSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AppearRule",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                ViewId = table.Column<int>(type: "INTEGER", nullable: false),
                always = table.Column<bool>(type: "INTEGER", nullable: false),
                Position = table.Column<byte>(type: "INTEGER", nullable: false),
                ForeColor = table.Column<int>(type: "INTEGER", nullable: true),
                BackColor = table.Column<int>(type: "INTEGER", nullable: true),
                Picture = table.Column<int>(type: "INTEGER", nullable: true),
                FontName = table.Column<string>(type: "TEXT", maxLength: 254, nullable: true),
                FontWeight = table.Column<byte>(type: "INTEGER", nullable: true),
                Italic = table.Column<byte>(type: "INTEGER", nullable: true),
                TextDecoration = table.Column<byte>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppearRule", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AppearView",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                User = table.Column<long>(type: "INTEGER", nullable: false),
                ObjectType = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppearView", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AppFolderFields",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserField_Id = table.Column<int>(type: "INTEGER", nullable: false),
                AppField_id = table.Column<int>(type: "INTEGER", nullable: false),
                AppFolder = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppFolderFields", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AppFolders",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Folder_Id = table.Column<int>(type: "INTEGER", nullable: false),
                AppFolder_Id = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppFolders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AppUsers",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                LoginName = table.Column<string>(type: "TEXT", maxLength: 254, nullable: true),
                DisplayName = table.Column<string>(type: "TEXT", maxLength: 254, nullable: false),
                Department = table.Column<string>(type: "TEXT", maxLength: 254, nullable: true),
                Phone = table.Column<string>(type: "TEXT", maxLength: 254, nullable: true),
                Superuser = table.Column<bool>(type: "INTEGER", nullable: false),
                Password = table.Column<string>(type: "TEXT", fixedLength: true, maxLength: 254, nullable: true),
                EmailAddress = table.Column<string>(type: "TEXT", maxLength: 254, nullable: true),
                IsGroup = table.Column<bool>(type: "INTEGER", nullable: false),
                GroupMail = table.Column<byte>(type: "INTEGER", nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                LoginMode = table.Column<byte>(type: "INTEGER", nullable: false),
                DomainName = table.Column<string>(type: "TEXT", maxLength: 254, nullable: true),
                Object_Id = table.Column<long>(type: "INTEGER", nullable: true),
                Modified = table.Column<DateTime>(type: "TEXT", nullable: true),
                FirstName = table.Column<string>(type: "TEXT", maxLength: 254, nullable: true),
                LastName = table.Column<string>(type: "TEXT", maxLength: 254, nullable: true),
                IsLocked = table.Column<bool>(type: "INTEGER", nullable: false),
                Property = table.Column<string>(type: "TEXT", nullable: true),
                Calendar = table.Column<int>(type: "INTEGER", nullable: false),
                Pwd_enc_type = table.Column<byte>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AppUsers_UserGroups",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                User_Id = table.Column<int>(type: "INTEGER", nullable: false),
                User_Group = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppUsers_UserGroups", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Condition",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                Rule = table.Column<int>(type: "INTEGER", nullable: false),
                Operator = table.Column<byte>(type: "INTEGER", nullable: false),
                Property = table.Column<byte>(type: "INTEGER", nullable: false),
                KeyProperty = table.Column<int>(type: "INTEGER", nullable: false),
                Comparison = table.Column<byte>(type: "INTEGER", nullable: false),
                ParamName = table.Column<string>(type: "TEXT", fixedLength: true, maxLength: 40, nullable: true),
                MatchAll = table.Column<bool>(type: "INTEGER", nullable: true),
                PropertyFlag = table.Column<byte>(type: "INTEGER", nullable: true),
                ParamPos = table.Column<short>(type: "INTEGER", nullable: true),
                Parent = table.Column<int>(type: "INTEGER", nullable: false),
                AskUser = table.Column<bool>(type: "INTEGER", nullable: true),
                ParamSharedName = table.Column<string>(type: "TEXT", fixedLength: true, maxLength: 40, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Condition", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ConditionParams",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Value = table.Column<byte>(type: "INTEGER", nullable: false),
                LongValue = table.Column<long>(type: "INTEGER", nullable: false),
                StrValue = table.Column<string>(type: "TEXT", fixedLength: true, maxLength: 120, nullable: true),
                DoubleValue = table.Column<double>(type: "REAL", nullable: false),
                LongValueHigh = table.Column<int>(type: "INTEGER", nullable: false),
                ObjectType = table.Column<byte>(type: "INTEGER", nullable: false),
                Object = table.Column<int>(type: "INTEGER", nullable: false),
                Condition = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConditionParams", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ConditionStps",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Condition = table.Column<int>(type: "INTEGER", nullable: false),
                UserField = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConditionStps", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ConditionValueFlds",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                CondParams = table.Column<int>(type: "INTEGER", nullable: false),
                Field = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConditionValueFlds", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "DeletionLog",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ObjectId = table.Column<long>(type: "INTEGER", nullable: false),
                FolderId = table.Column<long>(type: "INTEGER", nullable: false),
                ObjectName = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                DeletedTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                DeletedBy = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DeletionLog", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Form",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                Type = table.Column<byte>(type: "INTEGER", nullable: false),
                Folder = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Form", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "FormCondition",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                Position = table.Column<short>(type: "INTEGER", nullable: false),
                Object = table.Column<bool>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", fixedLength: true, maxLength: 130, nullable: false),
                Folder = table.Column<int>(type: "INTEGER", nullable: false),
                Form = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FormCondition", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "FormProperty",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                RefType = table.Column<byte>(type: "INTEGER", nullable: false),
                Ref = table.Column<int>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                DataType = table.Column<int>(type: "INTEGER", nullable: false),
                Value = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FormProperty", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ImportColMapping",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                settings_id = table.Column<int>(type: "INTEGER", nullable: false),
                source = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                dest = table.Column<int>(type: "INTEGER", nullable: false),
                flags = table.Column<byte>(type: "INTEGER", nullable: false),
                attachment_option = table.Column<byte>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportColMapping", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ImportColMappStps",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false),
                col_mapping_id = table.Column<int>(type: "INTEGER", nullable: false),
                userfield = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportColMappStps", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ImportFldDestFld",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false),
                fld_settings_id = table.Column<int>(type: "INTEGER", nullable: false),
                dest_folder = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportFldDestFld", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ImportFldIdFields",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false),
                fld_settings_id = table.Column<int>(type: "INTEGER", nullable: false),
                ufd = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportFldIdFields", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ImportFolderSettgs",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                parent = table.Column<int>(type: "INTEGER", nullable: false),
                import_type = table.Column<short>(type: "INTEGER", nullable: false),
                use_creation_rule = table.Column<bool>(type: "INTEGER", nullable: false),
                cache_all_objects = table.Column<bool>(type: "INTEGER", nullable: false),
                include_subfolders = table.Column<bool>(type: "INTEGER", nullable: false),
                performance_flags = table.Column<int>(type: "INTEGER", nullable: true),
                bulk_size = table.Column<int>(type: "INTEGER", nullable: false),
                ignore_basefilter = table.Column<bool>(type: "INTEGER", nullable: false),
                compatibility_flag = table.Column<bool>(type: "INTEGER", nullable: false),
                id_fields_null = table.Column<bool>(type: "INTEGER", nullable: false),
                field = table.Column<int>(type: "INTEGER", nullable: false),
                setting_id = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportFolderSettgs", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ImportSettings",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                key = table.Column<int>(type: "INTEGER", nullable: false),
                name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                database_name = table.Column<string>(type: "TEXT", nullable: false),
                sql_statement = table.Column<string>(type: "TEXT", nullable: false),
                user_ = table.Column<int>(type: "INTEGER", nullable: false),
                data_source_type = table.Column<short>(type: "INTEGER", nullable: false),
                log_errors = table.Column<bool>(type: "INTEGER", nullable: false),
                logfile_prefix = table.Column<string>(type: "TEXT", maxLength: 80, nullable: true),
                logpath = table.Column<string>(type: "TEXT", maxLength: 250, nullable: true),
                use_sql = table.Column<bool>(type: "INTEGER", nullable: false),
                flags = table.Column<short>(type: "INTEGER", nullable: false),
                reflist_full = table.Column<bool>(type: "INTEGER", nullable: false),
                remove_refs = table.Column<bool>(type: "INTEGER", nullable: false),
                id_columns = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportSettings", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "InfrastructureProperties",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                area = table.Column<int>(type: "INTEGER", nullable: false),
                type = table.Column<short>(type: "INTEGER", nullable: false),
                data = table.Column<byte[]>(type: "BLOB", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InfrastructureProperties", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Notifications",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Sender_Id = table.Column<long>(type: "INTEGER", nullable: false),
                Reciver_Id = table.Column<long>(type: "INTEGER", nullable: false),
                IsReaded = table.Column<bool>(type: "INTEGER", nullable: false),
                Readed_date = table.Column<DateTime>(type: "TEXT", nullable: true),
                Linked_object = table.Column<long>(type: "INTEGER", nullable: true),
                Text = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Notifications", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ObjectTypes",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                Alias = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                name_scheme = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                inherit_ns = table.Column<bool>(type: "INTEGER", nullable: true),
                parent = table.Column<int>(type: "INTEGER", nullable: true),
                picture_open = table.Column<int>(type: "INTEGER", nullable: true),
                picture_close = table.Column<int>(type: "INTEGER", nullable: true),
                workflow_hist_fld = table.Column<int>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Permissions",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ObjectId = table.Column<int>(type: "INTEGER", nullable: false),
                RoleId = table.Column<Guid>(type: "TEXT", nullable: false),
                Access = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Permissions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Picture",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false),
                name = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                data = table.Column<byte[]>(type: "BLOB", nullable: true),
                is_icon = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Picture", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "Privilege",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                Level = table.Column<byte>(type: "INTEGER", nullable: false),
                AppUser = table.Column<int>(type: "INTEGER", nullable: false),
                FolderId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Privilege", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Rule",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                RuleType = table.Column<byte>(type: "INTEGER", nullable: false),
                RefId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Rule", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Schedule",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false),
                report = table.Column<int>(type: "INTEGER", nullable: false),
                ufd = table.Column<int>(type: "INTEGER", nullable: false),
                next_date = table.Column<DateTime>(type: "TEXT", nullable: true),
                start = table.Column<DateTime>(type: "TEXT", nullable: false),
                duration_num = table.Column<int>(type: "INTEGER", nullable: true),
                duration_units = table.Column<byte>(type: "INTEGER", nullable: true),
                leadtime_num = table.Column<int>(type: "INTEGER", nullable: true),
                leadtime_units = table.Column<byte>(type: "INTEGER", nullable: true),
                end_type = table.Column<byte>(type: "INTEGER", nullable: false),
                num_occurrences = table.Column<int>(type: "INTEGER", nullable: true),
                end_date = table.Column<DateTime>(type: "TEXT", nullable: true),
                pattern_type = table.Column<byte>(type: "INTEGER", nullable: false),
                subtype = table.Column<byte>(type: "INTEGER", nullable: true),
                repeat_num = table.Column<short>(type: "INTEGER", nullable: true),
                weekdays = table.Column<byte>(type: "INTEGER", nullable: true),
                day_num = table.Column<byte>(type: "INTEGER", nullable: true),
                weekday_rep = table.Column<byte>(type: "INTEGER", nullable: true),
                weekday_num = table.Column<byte>(type: "INTEGER", nullable: true),
                month_num = table.Column<byte>(type: "INTEGER", nullable: true),
                day_offset = table.Column<short>(type: "INTEGER", nullable: true),
                enabled = table.Column<bool>(type: "INTEGER", nullable: false),
                type = table.Column<byte>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Schedule", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ScheduledTask",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                type = table.Column<byte>(type: "INTEGER", nullable: false),
                result_handling = table.Column<byte>(type: "INTEGER", nullable: true),
                file_format = table.Column<byte>(type: "INTEGER", nullable: true),
                file_name = table.Column<string>(type: "TEXT", maxLength: 254, nullable: true),
                msg_template_id = table.Column<int>(type: "INTEGER", nullable: true),
                task_id = table.Column<int>(type: "INTEGER", nullable: true),
                import_id = table.Column<int>(type: "INTEGER", nullable: true),
                target_folder = table.Column<int>(type: "INTEGER", nullable: true),
                script_id = table.Column<int>(type: "INTEGER", nullable: true),
                script_execution = table.Column<byte>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ScheduledTask", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ScriptHistory",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                Script = table.Column<string>(type: "TEXT", nullable: true),
                CreatedBy = table.Column<int>(type: "INTEGER", nullable: false),
                ModifiedBy = table.Column<int>(type: "INTEGER", nullable: false),
                PublishedBy = table.Column<int>(type: "INTEGER", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                Modified = table.Column<DateTime>(type: "TEXT", nullable: false),
                Published = table.Column<DateTime>(type: "TEXT", nullable: true),
                IsPublished = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ScriptHistory", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "StChUserFields",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                Status_change = table.Column<int>(type: "INTEGER", nullable: false),
                User_field = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StChUserFields", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SynchRefFields",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                synch_option = table.Column<byte>(type: "INTEGER", nullable: false),
                field = table.Column<int>(type: "INTEGER", nullable: false),
                partner_field = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SynchRefFields", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "SysParamTable",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                TableName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                CachedInClient = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SysParamTable", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "UserFieldProp",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UsefFieldDef = table.Column<int>(type: "INTEGER", nullable: false),
                Folder = table.Column<int>(type: "INTEGER", nullable: false),
                Flag = table.Column<bool>(type: "INTEGER", nullable: false),
                Type = table.Column<byte>(type: "INTEGER", nullable: false),
                UseScript = table.Column<bool>(type: "INTEGER", nullable: false),
                Script = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserFieldProp", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ViewLayoutTmp",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Layout = table.Column<byte[]>(type: "BLOB", nullable: false),
                User_ = table.Column<long>(type: "INTEGER", nullable: false),
                Folder = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ViewLayoutTmp", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "WindowLayout",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                width = table.Column<int>(type: "INTEGER", nullable: true),
                height = table.Column<int>(type: "INTEGER", nullable: true),
                left = table.Column<int>(type: "INTEGER", nullable: true),
                top = table.Column<int>(type: "INTEGER", nullable: true),
                maximized = table.Column<bool>(type: "INTEGER", nullable: true),
                panes_stream = table.Column<byte[]>(type: "BLOB", nullable: true),
                user_ = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WindowLayout", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "Actions",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ActionType = table.Column<byte>(type: "INTEGER", nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                Script = table.Column<int>(type: "INTEGER", nullable: true),
                Folder = table.Column<int>(type: "INTEGER", nullable: false),
                Type = table.Column<byte>(type: "INTEGER", nullable: false),
                Condition = table.Column<int>(type: "INTEGER", nullable: true),
                ExecutionParams = table.Column<byte>(type: "INTEGER", nullable: false),
                Position = table.Column<int>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Actions", x => x.Id);
                table.ForeignKey(
                    name: "ObjectType_Actions",
                    column: x => x.Folder,
                    principalTable: "ObjectTypes",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "FieldDefinition",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                Alias = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                Type = table.Column<int>(type: "INTEGER", nullable: false),
                WriteHistory = table.Column<bool>(type: "INTEGER", nullable: false),
                Date_prop = table.Column<int>(type: "INTEGER", nullable: false),
                quicksearch_field = table.Column<int>(type: "INTEGER", nullable: false),
                min_size = table.Column<int>(type: "INTEGER", nullable: false),
                max_size = table.Column<int>(type: "INTEGER", nullable: false),
                indexDb = table.Column<bool>(type: "INTEGER", nullable: false),
                restriction = table.Column<bool>(type: "INTEGER", nullable: false),
                restrictionScript = table.Column<bool>(type: "INTEGER", nullable: false),
                restrictionScriptId = table.Column<int>(type: "INTEGER", nullable: false),
                restrictionErrMsg = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                must_match = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                syncronize_field = table.Column<bool>(type: "INTEGER", nullable: false),
                ObjectType = table.Column<int>(type: "INTEGER", nullable: false),
                ObjectTypeReference = table.Column<int>(type: "INTEGER", nullable: false),
                allow_deletion = table.Column<bool>(type: "INTEGER", nullable: false),
                cascade_delete_ops = table.Column<bool>(type: "INTEGER", nullable: false),
                cascade_copy_ops = table.Column<bool>(type: "INTEGER", nullable: false),
                modFlagRemove = table.Column<short>(type: "INTEGER", nullable: false),
                modFlagRestore = table.Column<short>(type: "INTEGER", nullable: false),
                modFlagSync = table.Column<short>(type: "INTEGER", nullable: false),
                allow_mod = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FieldDefinition", x => x.Id);
                table.ForeignKey(
                    name: "ObjectType_FieldDefinition",
                    column: x => x.ObjectType,
                    principalTable: "ObjectTypes",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Numbering",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                prefix = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                suffix = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                leading_zeroes = table.Column<bool>(type: "INTEGER", nullable: false),
                field_width = table.Column<int>(type: "INTEGER", nullable: true),
                minimum_value = table.Column<string>(type: "TEXT", fixedLength: true, maxLength: 16, nullable: false),
                share_numbers = table.Column<bool>(type: "INTEGER", nullable: false),
                area = table.Column<int>(type: "INTEGER", nullable: false),
                ufd = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Numbering", x => x.id);
                table.ForeignKey(
                    name: "ObjectType_Numbering",
                    column: x => x.area,
                    principalTable: "ObjectTypes",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "ObjectReport",
            columns: table => new
            {
                id = table.Column<long>(type: "INTEGER", nullable: false),
                temporary = table.Column<bool>(type: "INTEGER", nullable: false),
                created = table.Column<DateTime>(type: "TEXT", nullable: true),
                area = table.Column<int>(type: "INTEGER", nullable: false),
                deleted_by_user = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectReport", x => x.id);
                table.ForeignKey(
                    name: "ObjectType_ObjectReport",
                    column: x => x.area,
                    principalTable: "ObjectTypes",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "RunTimeTableDef",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false),
                tabname = table.Column<string>(type: "TEXT", maxLength: 17, nullable: false),
                deleted = table.Column<byte>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RunTimeTableDef", x => x.id);
                table.ForeignKey(
                    name: "ObjectType_RunTimeTableDef",
                    column: x => x.id,
                    principalTable: "ObjectTypes",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "SchemaHistory",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Type = table.Column<int>(type: "INTEGER", nullable: false),
                Reference = table.Column<int>(type: "INTEGER", nullable: false),
                EventDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                User_Id = table.Column<int>(type: "INTEGER", nullable: false),
                Folder_Id = table.Column<int>(type: "INTEGER", nullable: false),
                Folder_Name = table.Column<string>(type: "TEXT", fixedLength: true, maxLength: 200, nullable: true),
                Old_Name = table.Column<string>(type: "TEXT", nullable: true),
                New_Name = table.Column<string>(type: "TEXT", nullable: true),
                Action = table.Column<byte>(type: "INTEGER", nullable: false),
                Deleted_Reference = table.Column<int>(type: "INTEGER", nullable: false),
                Deleted_Area = table.Column<int>(type: "INTEGER", nullable: false),
                Version = table.Column<string>(type: "TEXT", fixedLength: true, maxLength: 50, nullable: false),
                Ip_Address = table.Column<string>(type: "TEXT", fixedLength: true, maxLength: 50, nullable: true),
                Username = table.Column<string>(type: "TEXT", fixedLength: true, maxLength: 128, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SchemaHistory", x => x.Id);
                table.ForeignKey(
                    name: "ObjectType_SchemaHistory",
                    column: x => x.Folder_Id,
                    principalTable: "ObjectTypes",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Scripts",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Folder = table.Column<int>(type: "INTEGER", nullable: false),
                Type = table.Column<byte>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 254, nullable: true),
                Script = table.Column<string>(type: "TEXT", nullable: true),
                Ref = table.Column<int>(type: "INTEGER", nullable: true),
                Num_params = table.Column<byte>(type: "INTEGER", nullable: true),
                DetermFldsValid = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Scripts", x => x.Id);
                table.ForeignKey(
                    name: "ObjectType_Script",
                    column: x => x.Folder,
                    principalTable: "ObjectTypes",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "SummaryDefinition",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                Type = table.Column<byte>(type: "INTEGER", nullable: false),
                RefField = table.Column<int>(type: "INTEGER", nullable: true),
                ScriptId = table.Column<int>(type: "INTEGER", nullable: true),
                ModifObjFlags = table.Column<int>(type: "INTEGER", nullable: true),
                RecalcAfterRemove = table.Column<bool>(type: "INTEGER", nullable: true),
                StoreZero = table.Column<bool>(type: "INTEGER", nullable: true),
                Folder = table.Column<int>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SummaryDefinition", x => x.Id);
                table.ForeignKey(
                    name: "ObjectType_SummaryDefinition",
                    column: x => x.Folder,
                    principalTable: "ObjectTypes",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "SysParam",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                ParamName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                TableId = table.Column<int>(type: "INTEGER", nullable: false),
                ValStr = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SysParam", x => x.Id);
                table.ForeignKey(
                    name: "SysParamTable_SysParam",
                    column: x => x.TableId,
                    principalTable: "SysParamTable",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "DefaultValues",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                type = table.Column<byte>(type: "INTEGER", nullable: false),
                val_bigint = table.Column<long>(type: "INTEGER", nullable: true),
                val_str = table.Column<string>(type: "TEXT", nullable: true),
                ufd = table.Column<int>(type: "INTEGER", nullable: false),
                folder = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DefaultValues", x => x.id);
                table.ForeignKey(
                    name: "FieldDefinition_DefaultValue",
                    column: x => x.ufd,
                    principalTable: "FieldDefinition",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "ObjectType_DefaultValue",
                    column: x => x.folder,
                    principalTable: "ObjectTypes",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "ListProperties",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Code = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Position = table.Column<int>(type: "INTEGER", nullable: true),
                ObjectType = table.Column<int>(type: "INTEGER", nullable: false),
                FieldId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ListProperties", x => x.Id);
                table.ForeignKey(
                    name: "FieldDefinition_ListProperty",
                    column: x => x.FieldId,
                    principalTable: "FieldDefinition",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "ObjectType_ListProperty",
                    column: x => x.ObjectType,
                    principalTable: "ObjectTypes",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "RunTimeFieldDef",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false),
                part_of_unique_idx = table.Column<bool>(type: "INTEGER", nullable: false),
                field_pos = table.Column<short>(type: "INTEGER", nullable: false),
                field_size = table.Column<short>(type: "INTEGER", nullable: false),
                fieldname = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                data_type = table.Column<int>(type: "INTEGER", nullable: false),
                has_index = table.Column<bool>(type: "INTEGER", nullable: false),
                tab_id = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RunTimeFieldDef", x => x.id);
                table.ForeignKey(
                    name: "FieldDefinition_RunTimeFieldDef",
                    column: x => x.id,
                    principalTable: "FieldDefinition",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Status",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Title = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                Initial = table.Column<bool>(type: "INTEGER", nullable: false),
                Alias = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                ObjectType = table.Column<int>(type: "INTEGER", nullable: true),
                FieldId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Status", x => x.Id);
                table.ForeignKey(
                    name: "FieldDefinition_Status",
                    column: x => x.FieldId,
                    principalTable: "FieldDefinition",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "StatusChange",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Old = table.Column<int>(type: "INTEGER", nullable: false),
                New = table.Column<int>(type: "INTEGER", nullable: false),
                ObjectType = table.Column<int>(type: "INTEGER", nullable: true),
                FieldId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StatusChange", x => x.Id);
                table.ForeignKey(
                    name: "FieldDefinition_StatusChange",
                    column: x => x.FieldId,
                    principalTable: "FieldDefinition",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "History",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ChangeDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                Attribute = table.Column<byte>(type: "INTEGER", nullable: false),
                UserField = table.Column<int>(type: "INTEGER", nullable: true),
                OldValue = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                NewValue = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                Format = table.Column<byte>(type: "INTEGER", nullable: false),
                ObjectId = table.Column<long>(type: "INTEGER", nullable: false),
                ModifiedBy = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_History", x => x.Id);
                table.ForeignKey(
                    name: "ObjectReport_History",
                    column: x => x.ObjectId,
                    principalTable: "ObjectReport",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "SummaryAddFields",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                SummaryDef = table.Column<int>(type: "INTEGER", nullable: false),
                UserFieldId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SummaryAddFields", x => x.Id);
                table.ForeignKey(
                    name: "SummaryDefinition_SummaryAddFields",
                    column: x => x.SummaryDef,
                    principalTable: "SummaryDefinition",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "SummaryFieldSteps",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                SummaryDefId = table.Column<int>(type: "INTEGER", nullable: false),
                UserFieldDef = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SummaryFieldSteps", x => x.Id);
                table.ForeignKey(
                    name: "SummaryDefinition_SummaryFieldSteps",
                    column: x => x.SummaryDefId,
                    principalTable: "SummaryDefinition",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "SummaryResultFields",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                SummaryDefId = table.Column<int>(type: "INTEGER", nullable: false),
                UserFieldDef = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SummaryResultFields", x => x.Id);
                table.ForeignKey(
                    name: "SummaryDefinition_SummaryResultFields",
                    column: x => x.SummaryDefId,
                    principalTable: "SummaryDefinition",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "SummaryAddFieldsStps",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserFieldDef = table.Column<int>(type: "INTEGER", nullable: false),
                AddFieldId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SummaryAddFieldsStps", x => x.Id);
                table.ForeignKey(
                    name: "SummaryAddFields_SummaryAddFieldsStps",
                    column: x => x.AddFieldId,
                    principalTable: "SummaryAddFields",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_Actions_Folder",
            table: "Actions",
            column: "Folder");

        migrationBuilder.CreateIndex(
            name: "IX_DefaultValues_folder",
            table: "DefaultValues",
            column: "folder");

        migrationBuilder.CreateIndex(
            name: "IX_DefaultValues_ufd",
            table: "DefaultValues",
            column: "ufd");

        migrationBuilder.CreateIndex(
            name: "IX_FieldDefinition_ObjectType",
            table: "FieldDefinition",
            column: "ObjectType");

        migrationBuilder.CreateIndex(
            name: "IX_History_ObjectId",
            table: "History",
            column: "ObjectId");

        migrationBuilder.CreateIndex(
            name: "IX_ListProperties_FieldId",
            table: "ListProperties",
            column: "FieldId");

        migrationBuilder.CreateIndex(
            name: "IX_ListProperties_ObjectType",
            table: "ListProperties",
            column: "ObjectType");

        migrationBuilder.CreateIndex(
            name: "IX_Numbering_area",
            table: "Numbering",
            column: "area");

        migrationBuilder.CreateIndex(
            name: "IX_ObjectReport_area",
            table: "ObjectReport",
            column: "area");

        migrationBuilder.CreateIndex(
            name: "IX_SchemaHistory_Folder_Id",
            table: "SchemaHistory",
            column: "Folder_Id");

        migrationBuilder.CreateIndex(
            name: "IX_Scripts_Folder",
            table: "Scripts",
            column: "Folder");

        migrationBuilder.CreateIndex(
            name: "IX_Status_FieldId",
            table: "Status",
            column: "FieldId");

        migrationBuilder.CreateIndex(
            name: "IX_StatusChange_FieldId",
            table: "StatusChange",
            column: "FieldId");

        migrationBuilder.CreateIndex(
            name: "IX_SummaryAddFields_SummaryDef",
            table: "SummaryAddFields",
            column: "SummaryDef");

        migrationBuilder.CreateIndex(
            name: "IX_SummaryAddFieldsStps_AddFieldId",
            table: "SummaryAddFieldsStps",
            column: "AddFieldId");

        migrationBuilder.CreateIndex(
            name: "IX_SummaryDefinition_Folder",
            table: "SummaryDefinition",
            column: "Folder");

        migrationBuilder.CreateIndex(
            name: "IX_SummaryFieldSteps_SummaryDefId",
            table: "SummaryFieldSteps",
            column: "SummaryDefId");

        migrationBuilder.CreateIndex(
            name: "IX_SummaryResultFields_SummaryDefId",
            table: "SummaryResultFields",
            column: "SummaryDefId");

        migrationBuilder.CreateIndex(
            name: "IX_SysParam_TableId",
            table: "SysParam",
            column: "TableId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Actions");

        migrationBuilder.DropTable(
            name: "AppearRule");

        migrationBuilder.DropTable(
            name: "AppearView");

        migrationBuilder.DropTable(
            name: "AppFolderFields");

        migrationBuilder.DropTable(
            name: "AppFolders");

        migrationBuilder.DropTable(
            name: "AppUsers");

        migrationBuilder.DropTable(
            name: "AppUsers_UserGroups");

        migrationBuilder.DropTable(
            name: "Condition");

        migrationBuilder.DropTable(
            name: "ConditionParams");

        migrationBuilder.DropTable(
            name: "ConditionStps");

        migrationBuilder.DropTable(
            name: "ConditionValueFlds");

        migrationBuilder.DropTable(
            name: "DefaultValues");

        migrationBuilder.DropTable(
            name: "DeletionLog");

        migrationBuilder.DropTable(
            name: "Form");

        migrationBuilder.DropTable(
            name: "FormCondition");

        migrationBuilder.DropTable(
            name: "FormProperty");

        migrationBuilder.DropTable(
            name: "History");

        migrationBuilder.DropTable(
            name: "ImportColMapping");

        migrationBuilder.DropTable(
            name: "ImportColMappStps");

        migrationBuilder.DropTable(
            name: "ImportFldDestFld");

        migrationBuilder.DropTable(
            name: "ImportFldIdFields");

        migrationBuilder.DropTable(
            name: "ImportFolderSettgs");

        migrationBuilder.DropTable(
            name: "ImportSettings");

        migrationBuilder.DropTable(
            name: "InfrastructureProperties");

        migrationBuilder.DropTable(
            name: "ListProperties");

        migrationBuilder.DropTable(
            name: "Notifications");

        migrationBuilder.DropTable(
            name: "Numbering");

        migrationBuilder.DropTable(
            name: "Permissions");

        migrationBuilder.DropTable(
            name: "Picture");

        migrationBuilder.DropTable(
            name: "Privilege");

        migrationBuilder.DropTable(
            name: "Rule");

        migrationBuilder.DropTable(
            name: "RunTimeFieldDef");

        migrationBuilder.DropTable(
            name: "RunTimeTableDef");

        migrationBuilder.DropTable(
            name: "Schedule");

        migrationBuilder.DropTable(
            name: "ScheduledTask");

        migrationBuilder.DropTable(
            name: "SchemaHistory");

        migrationBuilder.DropTable(
            name: "ScriptHistory");

        migrationBuilder.DropTable(
            name: "Scripts");

        migrationBuilder.DropTable(
            name: "Status");

        migrationBuilder.DropTable(
            name: "StatusChange");

        migrationBuilder.DropTable(
            name: "StChUserFields");

        migrationBuilder.DropTable(
            name: "SummaryAddFieldsStps");

        migrationBuilder.DropTable(
            name: "SummaryFieldSteps");

        migrationBuilder.DropTable(
            name: "SummaryResultFields");

        migrationBuilder.DropTable(
            name: "SynchRefFields");

        migrationBuilder.DropTable(
            name: "SysParam");

        migrationBuilder.DropTable(
            name: "UserFieldProp");

        migrationBuilder.DropTable(
            name: "ViewLayoutTmp");

        migrationBuilder.DropTable(
            name: "WindowLayout");

        migrationBuilder.DropTable(
            name: "ObjectReport");

        migrationBuilder.DropTable(
            name: "FieldDefinition");

        migrationBuilder.DropTable(
            name: "SummaryAddFields");

        migrationBuilder.DropTable(
            name: "SysParamTable");

        migrationBuilder.DropTable(
            name: "SummaryDefinition");

        migrationBuilder.DropTable(
            name: "ObjectTypes");
    }
}
