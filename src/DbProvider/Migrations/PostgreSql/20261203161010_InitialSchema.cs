using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace FlexiOject.DbProvider.Migrations.PostgreSql;

/// <inheritdoc />
public partial class _20261203161010_InitialSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AppearRule",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                ViewId = table.Column<int>(type: "integer", nullable: false),
                always = table.Column<bool>(type: "boolean", nullable: false),
                Position = table.Column<byte>(type: "smallint", nullable: false),
                ForeColor = table.Column<int>(type: "integer", nullable: true),
                BackColor = table.Column<int>(type: "integer", nullable: true),
                Picture = table.Column<int>(type: "integer", nullable: true),
                FontName = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                FontWeight = table.Column<byte>(type: "smallint", nullable: true),
                Italic = table.Column<byte>(type: "smallint", nullable: true),
                TextDecoration = table.Column<byte>(type: "smallint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppearRule", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AppearView",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                User = table.Column<long>(type: "bigint", nullable: false),
                ObjectType = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppearView", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AppFolderFields",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserField_Id = table.Column<int>(type: "integer", nullable: false),
                AppField_id = table.Column<int>(type: "integer", nullable: false),
                AppFolder = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppFolderFields", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AppFolders",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Folder_Id = table.Column<int>(type: "integer", nullable: false),
                AppFolder_Id = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppFolders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AppUsers",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                LoginName = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                DisplayName = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                Department = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                Phone = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                Superuser = table.Column<bool>(type: "boolean", nullable: false),
                Password = table.Column<string>(type: "character(254)", fixedLength: true, maxLength: 254, nullable: true),
                EmailAddress = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                IsGroup = table.Column<bool>(type: "boolean", nullable: false),
                GroupMail = table.Column<byte>(type: "smallint", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                LoginMode = table.Column<byte>(type: "smallint", nullable: false),
                DomainName = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                Object_Id = table.Column<long>(type: "bigint", nullable: true),
                Modified = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                FirstName = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                LastName = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                Property = table.Column<string>(type: "text", nullable: true),
                Calendar = table.Column<int>(type: "integer", nullable: false),
                Pwd_enc_type = table.Column<byte>(type: "smallint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AppUsers_UserGroups",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                User_Id = table.Column<int>(type: "integer", nullable: false),
                User_Group = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppUsers_UserGroups", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Condition",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                Rule = table.Column<int>(type: "integer", nullable: false),
                Operator = table.Column<byte>(type: "smallint", nullable: false),
                Property = table.Column<byte>(type: "smallint", nullable: false),
                KeyProperty = table.Column<int>(type: "integer", nullable: false),
                Comparison = table.Column<byte>(type: "smallint", nullable: false),
                ParamName = table.Column<string>(type: "character(40)", fixedLength: true, maxLength: 40, nullable: true),
                MatchAll = table.Column<bool>(type: "boolean", nullable: true),
                PropertyFlag = table.Column<byte>(type: "smallint", nullable: true),
                ParamPos = table.Column<short>(type: "smallint", nullable: true),
                Parent = table.Column<int>(type: "integer", nullable: false),
                AskUser = table.Column<bool>(type: "boolean", nullable: true),
                ParamSharedName = table.Column<string>(type: "character(40)", fixedLength: true, maxLength: 40, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Condition", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ConditionParams",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Value = table.Column<byte>(type: "smallint", nullable: false),
                LongValue = table.Column<long>(type: "bigint", nullable: false),
                StrValue = table.Column<string>(type: "character(120)", fixedLength: true, maxLength: 120, nullable: true),
                DoubleValue = table.Column<double>(type: "double precision", nullable: false),
                LongValueHigh = table.Column<int>(type: "integer", nullable: false),
                ObjectType = table.Column<byte>(type: "smallint", nullable: false),
                Object = table.Column<int>(type: "integer", nullable: false),
                Condition = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConditionParams", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ConditionStps",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Condition = table.Column<int>(type: "integer", nullable: false),
                UserField = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConditionStps", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ConditionValueFlds",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CondParams = table.Column<int>(type: "integer", nullable: false),
                Field = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConditionValueFlds", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "DeletionLog",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ObjectId = table.Column<long>(type: "bigint", nullable: false),
                FolderId = table.Column<long>(type: "bigint", nullable: false),
                ObjectName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                DeletedTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                DeletedBy = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DeletionLog", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Form",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Type = table.Column<byte>(type: "smallint", nullable: false),
                Folder = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Form", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "FormCondition",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                Position = table.Column<short>(type: "smallint", nullable: false),
                Object = table.Column<bool>(type: "boolean", nullable: false),
                Name = table.Column<string>(type: "character(130)", fixedLength: true, maxLength: 130, nullable: false),
                Folder = table.Column<int>(type: "integer", nullable: false),
                Form = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FormCondition", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "FormProperty",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                RefType = table.Column<byte>(type: "smallint", nullable: false),
                Ref = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                DataType = table.Column<int>(type: "integer", nullable: false),
                Value = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FormProperty", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ImportColMapping",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                settings_id = table.Column<int>(type: "integer", nullable: false),
                source = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                dest = table.Column<int>(type: "integer", nullable: false),
                flags = table.Column<byte>(type: "smallint", nullable: false),
                attachment_option = table.Column<byte>(type: "smallint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportColMapping", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ImportColMappStps",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false),
                col_mapping_id = table.Column<int>(type: "integer", nullable: false),
                userfield = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportColMappStps", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ImportFldDestFld",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false),
                fld_settings_id = table.Column<int>(type: "integer", nullable: false),
                dest_folder = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportFldDestFld", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ImportFldIdFields",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false),
                fld_settings_id = table.Column<int>(type: "integer", nullable: false),
                ufd = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportFldIdFields", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ImportFolderSettgs",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                parent = table.Column<int>(type: "integer", nullable: false),
                import_type = table.Column<short>(type: "smallint", nullable: false),
                use_creation_rule = table.Column<bool>(type: "boolean", nullable: false),
                cache_all_objects = table.Column<bool>(type: "boolean", nullable: false),
                include_subfolders = table.Column<bool>(type: "boolean", nullable: false),
                performance_flags = table.Column<int>(type: "integer", nullable: true),
                bulk_size = table.Column<int>(type: "integer", nullable: false),
                ignore_basefilter = table.Column<bool>(type: "boolean", nullable: false),
                compatibility_flag = table.Column<bool>(type: "boolean", nullable: false),
                id_fields_null = table.Column<bool>(type: "boolean", nullable: false),
                field = table.Column<int>(type: "integer", nullable: false),
                setting_id = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportFolderSettgs", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ImportSettings",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                key = table.Column<int>(type: "integer", nullable: false),
                name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                database_name = table.Column<string>(type: "text", nullable: false),
                sql_statement = table.Column<string>(type: "text", nullable: false),
                user_ = table.Column<int>(type: "integer", nullable: false),
                data_source_type = table.Column<short>(type: "smallint", nullable: false),
                log_errors = table.Column<bool>(type: "boolean", nullable: false),
                logfile_prefix = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                logpath = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                use_sql = table.Column<bool>(type: "boolean", nullable: false),
                flags = table.Column<short>(type: "smallint", nullable: false),
                reflist_full = table.Column<bool>(type: "boolean", nullable: false),
                remove_refs = table.Column<bool>(type: "boolean", nullable: false),
                id_columns = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportSettings", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "InfrastructureProperties",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                area = table.Column<int>(type: "integer", nullable: false),
                type = table.Column<short>(type: "smallint", nullable: false),
                data = table.Column<byte[]>(type: "bytea", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InfrastructureProperties", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Notifications",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Created = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                Sender_Id = table.Column<long>(type: "bigint", nullable: false),
                Reciver_Id = table.Column<long>(type: "bigint", nullable: false),
                IsReaded = table.Column<bool>(type: "boolean", nullable: false),
                Readed_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                Linked_object = table.Column<long>(type: "bigint", nullable: true),
                Text = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Notifications", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ObjectTypes",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                Alias = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                name_scheme = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                inherit_ns = table.Column<bool>(type: "boolean", nullable: true),
                parent = table.Column<int>(type: "integer", nullable: true),
                picture_open = table.Column<int>(type: "integer", nullable: true),
                picture_close = table.Column<int>(type: "integer", nullable: true),
                workflow_hist_fld = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObjectTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Permissions",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ObjectId = table.Column<int>(type: "integer", nullable: false),
                RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                Access = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Permissions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Picture",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false),
                name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                data = table.Column<byte[]>(type: "bytea", nullable: true),
                is_icon = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Picture", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "Privilege",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                Level = table.Column<byte>(type: "smallint", nullable: false),
                AppUser = table.Column<int>(type: "integer", nullable: false),
                FolderId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Privilege", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Rule",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                RuleType = table.Column<byte>(type: "smallint", nullable: false),
                RefId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Rule", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Schedule",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false),
                report = table.Column<int>(type: "integer", nullable: false),
                ufd = table.Column<int>(type: "integer", nullable: false),
                next_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                start = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                duration_num = table.Column<int>(type: "integer", nullable: true),
                duration_units = table.Column<byte>(type: "smallint", nullable: true),
                leadtime_num = table.Column<int>(type: "integer", nullable: true),
                leadtime_units = table.Column<byte>(type: "smallint", nullable: true),
                end_type = table.Column<byte>(type: "smallint", nullable: false),
                num_occurrences = table.Column<int>(type: "integer", nullable: true),
                end_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                pattern_type = table.Column<byte>(type: "smallint", nullable: false),
                subtype = table.Column<byte>(type: "smallint", nullable: true),
                repeat_num = table.Column<short>(type: "smallint", nullable: true),
                weekdays = table.Column<byte>(type: "smallint", nullable: true),
                day_num = table.Column<byte>(type: "smallint", nullable: true),
                weekday_rep = table.Column<byte>(type: "smallint", nullable: true),
                weekday_num = table.Column<byte>(type: "smallint", nullable: true),
                month_num = table.Column<byte>(type: "smallint", nullable: true),
                day_offset = table.Column<short>(type: "smallint", nullable: true),
                enabled = table.Column<bool>(type: "boolean", nullable: false),
                type = table.Column<byte>(type: "smallint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Schedule", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ScheduledTask",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                type = table.Column<byte>(type: "smallint", nullable: false),
                result_handling = table.Column<byte>(type: "smallint", nullable: true),
                file_format = table.Column<byte>(type: "smallint", nullable: true),
                file_name = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                msg_template_id = table.Column<int>(type: "integer", nullable: true),
                task_id = table.Column<int>(type: "integer", nullable: true),
                import_id = table.Column<int>(type: "integer", nullable: true),
                target_folder = table.Column<int>(type: "integer", nullable: true),
                script_id = table.Column<int>(type: "integer", nullable: true),
                script_execution = table.Column<byte>(type: "smallint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ScheduledTask", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ScriptHistory",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                Script = table.Column<string>(type: "text", nullable: true),
                CreatedBy = table.Column<int>(type: "integer", nullable: false),
                ModifiedBy = table.Column<int>(type: "integer", nullable: false),
                PublishedBy = table.Column<int>(type: "integer", nullable: true),
                Created = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                Modified = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                Published = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                IsPublished = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ScriptHistory", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "StChUserFields",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                Status_change = table.Column<int>(type: "integer", nullable: false),
                User_field = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StChUserFields", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SynchRefFields",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                synch_option = table.Column<byte>(type: "smallint", nullable: false),
                field = table.Column<int>(type: "integer", nullable: false),
                partner_field = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SynchRefFields", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "SysParamTable",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                TableName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                CachedInClient = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SysParamTable", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "UserFieldProp",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UsefFieldDef = table.Column<int>(type: "integer", nullable: false),
                Folder = table.Column<int>(type: "integer", nullable: false),
                Flag = table.Column<bool>(type: "boolean", nullable: false),
                Type = table.Column<byte>(type: "smallint", nullable: false),
                UseScript = table.Column<bool>(type: "boolean", nullable: false),
                Script = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserFieldProp", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ViewLayoutTmp",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Layout = table.Column<byte[]>(type: "bytea", nullable: false),
                User_ = table.Column<long>(type: "bigint", nullable: false),
                Folder = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ViewLayoutTmp", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "WindowLayout",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                width = table.Column<int>(type: "integer", nullable: true),
                height = table.Column<int>(type: "integer", nullable: true),
                left = table.Column<int>(type: "integer", nullable: true),
                top = table.Column<int>(type: "integer", nullable: true),
                maximized = table.Column<bool>(type: "boolean", nullable: true),
                panes_stream = table.Column<byte[]>(type: "bytea", nullable: true),
                user_ = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WindowLayout", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "Actions",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ActionType = table.Column<byte>(type: "smallint", nullable: false),
                Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                Script = table.Column<int>(type: "integer", nullable: true),
                Folder = table.Column<int>(type: "integer", nullable: false),
                Type = table.Column<byte>(type: "smallint", nullable: false),
                Condition = table.Column<int>(type: "integer", nullable: true),
                ExecutionParams = table.Column<byte>(type: "smallint", nullable: false),
                Position = table.Column<int>(type: "integer", nullable: true)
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
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Alias = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Type = table.Column<int>(type: "integer", nullable: false),
                WriteHistory = table.Column<bool>(type: "boolean", nullable: false),
                Date_prop = table.Column<int>(type: "integer", nullable: false),
                quicksearch_field = table.Column<int>(type: "integer", nullable: false),
                min_size = table.Column<int>(type: "integer", nullable: false),
                max_size = table.Column<int>(type: "integer", nullable: false),
                indexDb = table.Column<bool>(type: "boolean", nullable: false),
                restriction = table.Column<bool>(type: "boolean", nullable: false),
                restrictionScript = table.Column<bool>(type: "boolean", nullable: false),
                restrictionScriptId = table.Column<int>(type: "integer", nullable: false),
                restrictionErrMsg = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                must_match = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                syncronize_field = table.Column<bool>(type: "boolean", nullable: false),
                ObjectType = table.Column<int>(type: "integer", nullable: false),
                ObjectTypeReference = table.Column<int>(type: "integer", nullable: false),
                allow_deletion = table.Column<bool>(type: "boolean", nullable: false),
                cascade_delete_ops = table.Column<bool>(type: "boolean", nullable: false),
                cascade_copy_ops = table.Column<bool>(type: "boolean", nullable: false),
                modFlagRemove = table.Column<short>(type: "smallint", nullable: false),
                modFlagRestore = table.Column<short>(type: "smallint", nullable: false),
                modFlagSync = table.Column<short>(type: "smallint", nullable: false),
                allow_mod = table.Column<bool>(type: "boolean", nullable: false)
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
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                prefix = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                suffix = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                leading_zeroes = table.Column<bool>(type: "boolean", nullable: false),
                field_width = table.Column<int>(type: "integer", nullable: true),
                minimum_value = table.Column<string>(type: "character(16)", fixedLength: true, maxLength: 16, nullable: false),
                share_numbers = table.Column<bool>(type: "boolean", nullable: false),
                area = table.Column<int>(type: "integer", nullable: false),
                ufd = table.Column<int>(type: "integer", nullable: false)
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
                id = table.Column<long>(type: "bigint", nullable: false),
                temporary = table.Column<bool>(type: "boolean", nullable: false),
                created = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                area = table.Column<int>(type: "integer", nullable: false),
                deleted_by_user = table.Column<int>(type: "integer", nullable: false)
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
                id = table.Column<int>(type: "integer", nullable: false),
                tabname = table.Column<string>(type: "character varying(17)", maxLength: 17, nullable: false),
                deleted = table.Column<byte>(type: "smallint", nullable: true)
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
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Type = table.Column<int>(type: "integer", nullable: false),
                Reference = table.Column<int>(type: "integer", nullable: false),
                EventDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                User_Id = table.Column<int>(type: "integer", nullable: false),
                Folder_Id = table.Column<int>(type: "integer", nullable: false),
                Folder_Name = table.Column<string>(type: "character(200)", fixedLength: true, maxLength: 200, nullable: true),
                Old_Name = table.Column<string>(type: "text", nullable: true),
                New_Name = table.Column<string>(type: "text", nullable: true),
                Action = table.Column<byte>(type: "smallint", nullable: false),
                Deleted_Reference = table.Column<int>(type: "integer", nullable: false),
                Deleted_Area = table.Column<int>(type: "integer", nullable: false),
                Version = table.Column<string>(type: "character(50)", fixedLength: true, maxLength: 50, nullable: false),
                Ip_Address = table.Column<string>(type: "character(50)", fixedLength: true, maxLength: 50, nullable: true),
                Username = table.Column<string>(type: "character(128)", fixedLength: true, maxLength: 128, nullable: true)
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
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Folder = table.Column<int>(type: "integer", nullable: false),
                Type = table.Column<byte>(type: "smallint", nullable: false),
                Name = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                Script = table.Column<string>(type: "text", nullable: true),
                Ref = table.Column<int>(type: "integer", nullable: true),
                Num_params = table.Column<byte>(type: "smallint", nullable: true),
                DetermFldsValid = table.Column<bool>(type: "boolean", nullable: false)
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
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Type = table.Column<byte>(type: "smallint", nullable: false),
                RefField = table.Column<int>(type: "integer", nullable: true),
                ScriptId = table.Column<int>(type: "integer", nullable: true),
                ModifObjFlags = table.Column<int>(type: "integer", nullable: true),
                RecalcAfterRemove = table.Column<bool>(type: "boolean", nullable: true),
                StoreZero = table.Column<bool>(type: "boolean", nullable: true),
                Folder = table.Column<int>(type: "integer", nullable: true)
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
                Id = table.Column<int>(type: "integer", nullable: false),
                ParamName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                TableId = table.Column<int>(type: "integer", nullable: false),
                ValStr = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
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
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                type = table.Column<byte>(type: "smallint", nullable: false),
                val_bigint = table.Column<long>(type: "bigint", nullable: true),
                val_str = table.Column<string>(type: "text", nullable: true),
                ufd = table.Column<int>(type: "integer", nullable: false),
                folder = table.Column<int>(type: "integer", nullable: false)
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
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Title = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Description = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                Position = table.Column<int>(type: "integer", nullable: true),
                ObjectType = table.Column<int>(type: "integer", nullable: false),
                FieldId = table.Column<int>(type: "integer", nullable: false)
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
                id = table.Column<int>(type: "integer", nullable: false),
                part_of_unique_idx = table.Column<bool>(type: "boolean", nullable: false),
                field_pos = table.Column<short>(type: "smallint", nullable: false),
                field_size = table.Column<short>(type: "smallint", nullable: false),
                fieldname = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                data_type = table.Column<int>(type: "integer", nullable: false),
                has_index = table.Column<bool>(type: "boolean", nullable: false),
                tab_id = table.Column<int>(type: "integer", nullable: false)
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
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Title = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Initial = table.Column<bool>(type: "boolean", nullable: false),
                Alias = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                ObjectType = table.Column<int>(type: "integer", nullable: true),
                FieldId = table.Column<int>(type: "integer", nullable: false)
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
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Old = table.Column<int>(type: "integer", nullable: false),
                New = table.Column<int>(type: "integer", nullable: false),
                ObjectType = table.Column<int>(type: "integer", nullable: true),
                FieldId = table.Column<int>(type: "integer", nullable: false)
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
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ChangeDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                Attribute = table.Column<byte>(type: "smallint", nullable: false),
                UserField = table.Column<int>(type: "integer", nullable: true),
                OldValue = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NewValue = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                State = table.Column<int>(type: "integer", nullable: false),
                Format = table.Column<byte>(type: "smallint", nullable: false),
                ObjectId = table.Column<long>(type: "bigint", nullable: false),
                ModifiedBy = table.Column<int>(type: "integer", nullable: false)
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
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SummaryDef = table.Column<int>(type: "integer", nullable: false),
                UserFieldId = table.Column<int>(type: "integer", nullable: false)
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
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SummaryDefId = table.Column<int>(type: "integer", nullable: false),
                UserFieldDef = table.Column<int>(type: "integer", nullable: false)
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
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SummaryDefId = table.Column<int>(type: "integer", nullable: false),
                UserFieldDef = table.Column<int>(type: "integer", nullable: false)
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
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserFieldDef = table.Column<int>(type: "integer", nullable: false),
                AddFieldId = table.Column<int>(type: "integer", nullable: false)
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
