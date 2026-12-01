// Additional properties and entities retained from the legacy schema.
namespace FlexiObject.DbProvider.Entities
{
    public partial class AppearRule
    {
        public int @Id { get; set; }
        public int @ViewId { get; set; }
        public bool @always { get; set; }
        public byte @Position { get; set; }
        public int? @ForeColor { get; set; }
        public int? @BackColor { get; set; }
        public int? @Picture { get; set; }
        public string @FontName { get; set; }
        public byte? @FontWeight { get; set; }
        public byte? @Italic { get; set; }
        public byte? @TextDecoration { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class AppearView
    {
        public long @UserId { get; set; }
        public int @FolderId { get; set; }
    }
}
namespace FlexiObject.DbProvider
{
    public partial class FormCondition
    {
        public int @FolderId { get; set; }
        public int @FormId { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class Permission
    {
        public int @Id { get; set; }
        public int @ObjectId { get; set; }
        public System.Guid @RoleId { get; set; }
        public int @Access { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class SchemaFieldDefinition
    {
        public bool @part_of_unique_idx { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class Script
    {
        public int @FolderId { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class FieldDefinition
    {
        public int @FolderReferenceId { get; set; }
        public bool @allow_deletion { get; set; }
        public bool @cascade_delete_ops { get; set; }
        public bool @cascade_copy_ops { get; set; }
        public short @modFlagRemove { get; set; }
        public short @modFlagRestore { get; set; }
        public short @modFlagSync { get; set; }
        public bool @allow_mod { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class StChUserField
    {
        public int @Id { get; set; }
        public int @Status_change { get; set; }
        public int @User_field { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class SysParamTable
    {
        public int @Id { get; set; }
        public string @TableName { get; set; }
        public bool @CachedInClient { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class SysParam
    {
        public int @Id { get; set; }
        public string @ParamName { get; set; }
        public int @TableId { get; set; }
        public string @ValStr { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class ScheduledTask
    {
        public int @id { get; set; }
        public string @name { get; set; }
        public byte @type { get; set; }
        public byte? @result_handling { get; set; }
        public byte? @file_format { get; set; }
        public string @file_name { get; set; }
        public int? @msg_template_id { get; set; }
        public int? @task_id { get; set; }
        public int? @import_id { get; set; }
        public int? @target_folder { get; set; }
        public int? @script_id { get; set; }
        public byte? @script_execution { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class Schedule
    {
        public int @id { get; set; }
        public int @report { get; set; }
        public int @ufd { get; set; }
        public System.DateTime? @next_date { get; set; }
        public System.DateTime @start { get; set; }
        public int? @duration_num { get; set; }
        public byte? @duration_units { get; set; }
        public int? @leadtime_num { get; set; }
        public byte? @leadtime_units { get; set; }
        public byte @end_type { get; set; }
        public int? @num_occurrences { get; set; }
        public System.DateTime? @end_date { get; set; }
        public byte @pattern_type { get; set; }
        public byte? @subtype { get; set; }
        public short? @repeat_num { get; set; }
        public byte? @weekdays { get; set; }
        public byte? @day_num { get; set; }
        public byte? @weekday_rep { get; set; }
        public byte? @weekday_num { get; set; }
        public byte? @month_num { get; set; }
        public short? @day_offset { get; set; }
        public bool @enabled { get; set; }
        public byte @type { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class InfrastructureProperty
    {
        public int @Id { get; set; }
        public int @area { get; set; }
        public short @type { get; set; }
        public byte[] @data { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class ModifyAction
    {
        public byte @Type { get; set; }
        public int? @Condition { get; set; }
        public byte @ExecutionParams { get; set; }
        public int? @Position { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class ObjectDef
    {
        public bool @temporary { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class Condition
    {
        public int @ParentId { get; set; }
        public bool? @AskUser { get; set; }
        public string @ParamSharedName { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class ConditionStps
    {
        public int @ConditionId { get; set; }
        public int @UserFieldId { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class UserFieldProp
    {
        public int @FieldId { get; set; }
        public int @FolderId { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class ConditionParam
    {
        public int @ObjectId { get; set; }
        public int @ConditionId { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class SummaryResultFields
    {
        public int @FieldDefId { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class Notifications
    {
        public int @Id { get; set; }
        public System.DateTime @Created { get; set; }
        public long @Sender_Id { get; set; }
        public long @Reciver_Id { get; set; }
        public bool @IsReaded { get; set; }
        public System.DateTime? @Readed_date { get; set; }
        public long? @Linked_object { get; set; }
        public string @Text { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class Form
    {
        public int @FolderId { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class AppFolderField
    {
        public int @AppFolderId { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class AppUser
    {
        public string @FirstName { get; set; }
        public string @LastName { get; set; }
        public bool @IsLocked { get; set; }
        public string @Property { get; set; }
        public int @Calendar { get; set; }
        public byte @Pwd_enc_type { get; set; }
    }
}
namespace FlexiObject.DbProvider
{
    public partial class Privilege
    {
        public int @AppUserId { get; set; }
        public int @FolderId { get; set; }
    }
}
namespace FlexiObject.DbProvider.Entities
{
    public partial class ConditionValueFields
    {
        public int @CondParamsId { get; set; }
        public int @FieldId { get; set; }
    }
}
