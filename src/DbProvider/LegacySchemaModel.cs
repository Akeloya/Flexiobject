// Mapping established from DBML plus the three selected SQL tables during the port.
using Microsoft.EntityFrameworkCore;
using System.Linq;
namespace FlexiObject.DbProvider;
public partial class AppDbContext
{
    private void ConfigureLegacySchema(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.AppearRule>(entity =>
        {
            entity.ToTable("AppearRule");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.AppearRule).GetProperties())
                if (!new[] { "Id", "ViewId", "always", "Position", "ForeColor", "BackColor", "Picture", "FontName", "FontWeight", "Italic", "TextDecoration" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("ViewId").HasColumnName("ViewId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ViewId").HasColumnType("int");
            entity.Property("always").HasColumnName("always").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("always").HasColumnType("bit");
            entity.Property("Position").HasColumnName("Position").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Position").HasColumnType("tinyint");
            entity.Property("ForeColor").HasColumnName("ForeColor").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ForeColor").HasColumnType("int");
            entity.Property("BackColor").HasColumnName("BackColor").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("BackColor").HasColumnType("int");
            entity.Property("Picture").HasColumnName("Picture").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Picture").HasColumnType("int");
            entity.Property("FontName").HasColumnName("FontName").IsRequired(false).HasMaxLength(254).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FontName").HasColumnType("nvarchar(254)");
            entity.Property("FontWeight").HasColumnName("FontWeight").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FontWeight").HasColumnType("tinyint");
            entity.Property("Italic").HasColumnName("Italic").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Italic").HasColumnType("tinyint");
            entity.Property("TextDecoration").HasColumnName("TextDecoration").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("TextDecoration").HasColumnType("tinyint");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.AppearView>(entity =>
        {
            entity.ToTable("AppearView");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.AppearView).GetProperties())
                if (!new[] { "Id", "UserId", "FolderId" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("UserId").HasColumnName("User").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("UserId").HasColumnType("bigint");
            entity.Property("FolderId").HasColumnName("ObjectType").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.DefaultValue>(entity =>
        {
            entity.ToTable("DefaultValues");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.DefaultValue).GetProperties())
                if (!new[] { "Id", "UserFieldId", "FolderId", "Type", "ValBigint", "ValStr", "Folder", "UserField" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("UserFieldId").HasColumnName("ufd").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("UserFieldId").HasColumnType("int");
            entity.Property("FolderId").HasColumnName("folder").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
            entity.Property("Type").HasColumnName("type").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Type").HasColumnType("tinyint");
            entity.Property("ValBigint").HasColumnName("val_bigint").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ValBigint").HasColumnType("bigint");
            entity.Property("ValStr").HasColumnName("val_str").IsRequired(false).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ValStr").HasColumnType("nvarchar(max)");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.FormCondition>(entity =>
        {
            entity.ToTable("FormCondition");
            foreach (var property in typeof(global::FlexiObject.DbProvider.FormCondition).GetProperties())
                if (!new[] { "Id", "FolderId", "Position", "FormId", "Object", "Name" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("FolderId").HasColumnName("Folder").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
            entity.Property("Position").HasColumnName("Position").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Position").HasColumnType("smallint");
            entity.Property("FormId").HasColumnName("Form").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FormId").HasColumnType("int");
            entity.Property("Object").HasColumnName("Object").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Object").HasColumnType("bit");
            entity.Property("Name").HasColumnName("Name").IsRequired(true).HasMaxLength(130).IsUnicode(true).IsFixedLength(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Name").HasColumnType("nchar(130)");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.Numbering>(entity =>
        {
            entity.ToTable("Numbering");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.Numbering).GetProperties())
                if (!new[] { "Id", "FolderId", "Prefix", "Suffix", "FillWithZeros", "FieldWidth", "MinimumValue", "ShareNumbers", "FieldId", "Folder" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("FolderId").HasColumnName("area").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
            entity.Property("Prefix").HasColumnName("prefix").IsRequired(false).HasMaxLength(20).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Prefix").HasColumnType("nvarchar(20)");
            entity.Property("Suffix").HasColumnName("suffix").IsRequired(false).HasMaxLength(20).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Suffix").HasColumnType("nvarchar(20)");
            entity.Property("FillWithZeros").HasColumnName("leading_zeroes").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FillWithZeros").HasColumnType("bit");
            entity.Property("FieldWidth").HasColumnName("field_width").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldWidth").HasColumnType("int");
            entity.Property("MinimumValue").HasColumnName("minimum_value").IsRequired(true).HasMaxLength(16).IsUnicode(true).IsFixedLength(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("MinimumValue").HasColumnType("nchar(16)");
            entity.Property("ShareNumbers").HasColumnName("share_numbers").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ShareNumbers").HasColumnType("bit");
            entity.Property("FieldId").HasColumnName("ufd").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.ObjectFolder>(entity =>
        {
            entity.ToTable("ObjectTypes");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.ObjectFolder).GetProperties())
                if (!new[] { "Id", "Alias", "Name", "NamingScheme", "OpenPictureId", "ClosePictureId", "ParentId", "InheritNs", "WfHistoryFieldId", "FieldDefinitions", "ListProperties", "Actions", "Objects", "SummaryDefinition", "HistoriEntries" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("Alias").HasColumnName("Alias").IsRequired(false).HasMaxLength(20).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Alias").HasColumnType("nvarchar(20)");
            entity.Property("Name").HasColumnName("Name").IsRequired(true).HasMaxLength(100).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Name").HasColumnType("nvarchar(100)");
            entity.Property("NamingScheme").HasColumnName("name_scheme").IsRequired(false).HasMaxLength(100).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("NamingScheme").HasColumnType("nvarchar(100)");
            entity.Property("OpenPictureId").HasColumnName("picture_open").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("OpenPictureId").HasColumnType("int");
            entity.Property("ClosePictureId").HasColumnName("picture_close").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ClosePictureId").HasColumnType("int");
            entity.Property("ParentId").HasColumnName("parent").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ParentId").HasColumnType("int");
            entity.Property("InheritNs").HasColumnName("inherit_ns").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("InheritNs").HasColumnType("bit");
            entity.Property("WfHistoryFieldId").HasColumnName("workflow_hist_fld").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("WfHistoryFieldId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.Permission>(entity =>
        {
            entity.ToTable("Permissions");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.Permission).GetProperties())
                if (!new[] { "Id", "ObjectId", "RoleId", "Access" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("ObjectId").HasColumnName("ObjectId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ObjectId").HasColumnType("int");
            entity.Property("RoleId").HasColumnName("RoleId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("RoleId").HasColumnType("uniqueidentifier");
            entity.Property("Access").HasColumnName("Access").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Access").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.Picture>(entity =>
        {
            entity.ToTable("Picture");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.Picture).GetProperties())
                if (!new[] { "Id", "Name", "Data", "IsIcon" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("Name").HasColumnName("name").IsRequired(true).HasMaxLength(40).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Name").HasColumnType("nvarchar(40)");
            entity.Property("Data").HasColumnName("data").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Data").HasColumnType("varbinary(max)");
            entity.Property("IsIcon").HasColumnName("is_icon").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("IsIcon").HasColumnType("bit");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SchemaFieldDefinition>(entity =>
        {
            entity.ToTable("RunTimeFieldDef");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.SchemaFieldDefinition).GetProperties())
                if (!new[] { "Id", "SchemaDefId", "FieldPosition", "FieldName", "DataType", "FieldSize", "HasIndex", "part_of_unique_idx" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("SchemaDefId").HasColumnName("tab_id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("SchemaDefId").HasColumnType("int");
            entity.Property("FieldPosition").HasColumnName("field_pos").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldPosition").HasColumnType("smallint");
            entity.Property("FieldName").HasColumnName("fieldname").IsRequired(true).HasMaxLength(20).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldName").HasColumnType("nvarchar(20)");
            entity.Property("DataType").HasColumnName("data_type").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("DataType").HasColumnType("int");
            entity.Property("FieldSize").HasColumnName("field_size").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldSize").HasColumnType("smallint");
            entity.Property("HasIndex").HasColumnName("has_index").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("HasIndex").HasColumnType("bit");
            entity.Property("part_of_unique_idx").HasColumnName("part_of_unique_idx").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("part_of_unique_idx").HasColumnType("bit");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SchemeTableDefinition>(entity =>
        {
            entity.ToTable("RunTimeTableDef");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.SchemeTableDefinition).GetProperties())
                if (!new[] { "Id", "TableName", "Deleted" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("TableName").HasColumnName("tabname").IsRequired(true).HasMaxLength(17).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("TableName").HasColumnType("nvarchar(17)");
            entity.Property("Deleted").HasColumnName("deleted").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Deleted").HasColumnType("tinyint");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.Script>(entity =>
        {
            entity.ToTable("Scripts");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.Script).GetProperties())
                if (!new[] { "Id", "FolderId", "Type", "Name", "ScriptCode", "Ref", "NumParams", "DetermFldsValid", "Folder" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("FolderId").HasColumnName("Folder").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
            entity.Property("Type").HasColumnName("Type").IsRequired(true).HasConversion<byte>().ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Type").HasColumnType("tinyint");
            entity.Property("Name").HasColumnName("Name").IsRequired(false).HasMaxLength(254).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Name").HasColumnType("nvarchar(254)");
            entity.Property("ScriptCode").HasColumnName("Script").IsRequired(false).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ScriptCode").HasColumnType("nvarchar(max)");
            entity.Property("Ref").HasColumnName("Ref").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Ref").HasColumnType("int");
            entity.Property("NumParams").HasColumnName("Num_params").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("NumParams").HasColumnType("tinyint");
            entity.Property("DetermFldsValid").HasColumnName("DetermFldsValid").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("DetermFldsValid").HasColumnType("bit");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SynchRefFields>(entity =>
        {
            entity.ToTable("SynchRefFields");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.SynchRefFields).GetProperties())
                if (!new[] { "Id", "FieldId", "PartnerFieldId", "SynchOption" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("FieldId").HasColumnName("field").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldId").HasColumnType("int");
            entity.Property("PartnerFieldId").HasColumnName("partner_field").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("PartnerFieldId").HasColumnType("int");
            entity.Property("SynchOption").HasColumnName("synch_option").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("SynchOption").HasColumnType("tinyint");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.FieldDefinition>(entity =>
        {
            entity.ToTable("FieldDefinition");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.FieldDefinition).GetProperties())
                if (!new[] { "Id", "FolderId", "Name", "Alias", "Type", "WriteHistory", "FolderReferenceId", "DataProperty", "allow_deletion", "cascade_delete_ops", "cascade_copy_ops", "IsSyncronized", "modFlagRemove", "modFlagRestore", "modFlagSync", "QuicksearchField", "MinSize", "MaxSize", "IndexDb", "allow_mod", "Restriction", "RestrictionScript", "RestrictionScriptId", "RestrictionErrMsg", "RestrictionMutch", "Folder", "StateTransitions", "Status", "ListProperties" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("FolderId").HasColumnName("ObjectType").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
            entity.Property("Name").HasColumnName("Name").IsRequired(true).HasMaxLength(50).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Name").HasColumnType("nvarchar(50)");
            entity.Property("Alias").HasColumnName("Alias").IsRequired(true).HasMaxLength(50).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Alias").HasColumnType("nvarchar(50)");
            entity.Property("Type").HasColumnName("Type").IsRequired(true).HasConversion<int>().ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Type").HasColumnType("int");
            entity.Property("WriteHistory").HasColumnName("WriteHistory").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("WriteHistory").HasColumnType("bit");
            entity.Property("FolderReferenceId").HasColumnName("ObjectTypeReference").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderReferenceId").HasColumnType("int");
            entity.Property("DataProperty").HasColumnName("Date_prop").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("DataProperty").HasColumnType("int");
            entity.Property("allow_deletion").HasColumnName("allow_deletion").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("allow_deletion").HasColumnType("bit");
            entity.Property("cascade_delete_ops").HasColumnName("cascade_delete_ops").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("cascade_delete_ops").HasColumnType("bit");
            entity.Property("cascade_copy_ops").HasColumnName("cascade_copy_ops").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("cascade_copy_ops").HasColumnType("bit");
            entity.Property("IsSyncronized").HasColumnName("syncronize_field").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("IsSyncronized").HasColumnType("bit");
            entity.Property("modFlagRemove").HasColumnName("modFlagRemove").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("modFlagRemove").HasColumnType("smallint");
            entity.Property("modFlagRestore").HasColumnName("modFlagRestore").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("modFlagRestore").HasColumnType("smallint");
            entity.Property("modFlagSync").HasColumnName("modFlagSync").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("modFlagSync").HasColumnType("smallint");
            entity.Property("QuicksearchField").HasColumnName("quicksearch_field").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("QuicksearchField").HasColumnType("int");
            entity.Property("MinSize").HasColumnName("min_size").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("MinSize").HasColumnType("int");
            entity.Property("MaxSize").HasColumnName("max_size").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("MaxSize").HasColumnType("int");
            entity.Property("IndexDb").HasColumnName("indexDb").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("IndexDb").HasColumnType("bit");
            entity.Property("allow_mod").HasColumnName("allow_mod").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("allow_mod").HasColumnType("bit");
            entity.Property("Restriction").HasColumnName("restriction").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Restriction").HasColumnType("bit");
            entity.Property("RestrictionScript").HasColumnName("restrictionScript").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("RestrictionScript").HasColumnType("bit");
            entity.Property("RestrictionScriptId").HasColumnName("restrictionScriptId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("RestrictionScriptId").HasColumnType("int");
            entity.Property("RestrictionErrMsg").HasColumnName("restrictionErrMsg").IsRequired(false).HasMaxLength(256).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("RestrictionErrMsg").HasColumnType("nvarchar(256)");
            entity.Property("RestrictionMutch").HasColumnName("must_match").IsRequired(false).HasMaxLength(100).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("RestrictionMutch").HasColumnType("nvarchar(100)");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.StChUserField>(entity =>
        {
            entity.ToTable("StChUserFields");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.StChUserField).GetProperties())
                if (!new[] { "Id", "Status_change", "User_field" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("Status_change").HasColumnName("Status_change").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Status_change").HasColumnType("int");
            entity.Property("User_field").HasColumnName("User_field").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("User_field").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.WfStateTransition>(entity =>
        {
            entity.ToTable("StatusChange");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.WfStateTransition).GetProperties())
                if (!new[] { "Id", "FieldId", "Old", "New", "FolderId", "Field" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("FieldId").HasColumnName("FieldId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldId").HasColumnType("int");
            entity.Property("Old").HasColumnName("Old").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Old").HasColumnType("int");
            entity.Property("New").HasColumnName("New").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("New").HasColumnType("int");
            entity.Property("FolderId").HasColumnName("ObjectType").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.WfState>(entity =>
        {
            entity.ToTable("Status");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.WfState).GetProperties())
                if (!new[] { "Id", "Title", "FieldId", "Initial", "Alias", "FolderId", "Field" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("Title").HasColumnName("Title").IsRequired(true).HasMaxLength(50).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Title").HasColumnType("nvarchar(50)");
            entity.Property("FieldId").HasColumnName("FieldId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldId").HasColumnType("int");
            entity.Property("Initial").HasColumnName("Initial").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Initial").HasColumnType("bit");
            entity.Property("Alias").HasColumnName("Alias").IsRequired(true).HasMaxLength(50).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Alias").HasColumnType("nvarchar(50)");
            entity.Property("FolderId").HasColumnName("ObjectType").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SysParamTable>(entity =>
        {
            entity.ToTable("SysParamTable");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.SysParamTable).GetProperties())
                if (!new[] { "Id", "TableName", "CachedInClient" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("TableName").HasColumnName("TableName").IsRequired(true).HasMaxLength(100).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("TableName").HasColumnType("nvarchar(100)");
            entity.Property("CachedInClient").HasColumnName("CachedInClient").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("CachedInClient").HasColumnType("bit");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SysParam>(entity =>
        {
            entity.ToTable("SysParam");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.SysParam).GetProperties())
                if (!new[] { "Id", "ParamName", "TableId", "ValStr" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("ParamName").HasColumnName("ParamName").IsRequired(true).HasMaxLength(100).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ParamName").HasColumnType("nvarchar(100)");
            entity.Property("TableId").HasColumnName("TableId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("TableId").HasColumnType("int");
            entity.Property("ValStr").HasColumnName("ValStr").IsRequired(false).HasMaxLength(500).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ValStr").HasColumnType("nvarchar(500)");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.ListProperty>(entity =>
        {
            entity.ToTable("ListProperties");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.ListProperty).GetProperties())
                if (!new[] { "Id", "FolderId", "FieldId", "Code", "Title", "Description", "Position", "Field", "Folder" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("FolderId").HasColumnName("ObjectType").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
            entity.Property("FieldId").HasColumnName("FieldId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldId").HasColumnType("int");
            entity.Property("Code").HasColumnName("Code").IsRequired(true).HasMaxLength(50).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Code").HasColumnType("nvarchar(50)");
            entity.Property("Title").HasColumnName("Title").IsRequired(true).HasMaxLength(256).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Title").HasColumnType("nvarchar(256)");
            entity.Property("Description").HasColumnName("Description").IsRequired(false).HasMaxLength(256).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Description").HasColumnType("nvarchar(256)");
            entity.Property("Position").HasColumnName("Position").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Position").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.ImportFldIdFields>(entity =>
        {
            entity.ToTable("ImportFldIdFields");
            foreach (var property in typeof(global::FlexiObject.DbProvider.ImportFldIdFields).GetProperties())
                if (!new[] { "Id", "FldSettingsId", "FieldId" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("FldSettingsId").HasColumnName("fld_settings_id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FldSettingsId").HasColumnType("int");
            entity.Property("FieldId").HasColumnName("ufd").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.ImportSettings>(entity =>
        {
            entity.ToTable("ImportSettings");
            foreach (var property in typeof(global::FlexiObject.DbProvider.ImportSettings).GetProperties())
                if (!new[] { "Id", "Key", "Name", "DatabaseName", "SqlStatement", "User", "DataSourceType", "LogErrors", "LogfilePrefix", "Logpath", "UseSql", "Flags", "ReflistFull", "RemoveRefs", "IdColumns" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("Key").HasColumnName("key").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Key").HasColumnType("int");
            entity.Property("Name").HasColumnName("name").IsRequired(true).HasMaxLength(80).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Name").HasColumnType("nvarchar(80)");
            entity.Property("DatabaseName").HasColumnName("database_name").IsRequired(true).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("DatabaseName").HasColumnType("nvarchar(max)");
            entity.Property("SqlStatement").HasColumnName("sql_statement").IsRequired(true).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("SqlStatement").HasColumnType("nvarchar(max)");
            entity.Property("User").HasColumnName("user_").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("User").HasColumnType("int");
            entity.Property("DataSourceType").HasColumnName("data_source_type").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("DataSourceType").HasColumnType("smallint");
            entity.Property("LogErrors").HasColumnName("log_errors").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("LogErrors").HasColumnType("bit");
            entity.Property("LogfilePrefix").HasColumnName("logfile_prefix").IsRequired(false).HasMaxLength(80).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("LogfilePrefix").HasColumnType("nvarchar(80)");
            entity.Property("Logpath").HasColumnName("logpath").IsRequired(false).HasMaxLength(250).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Logpath").HasColumnType("nvarchar(250)");
            entity.Property("UseSql").HasColumnName("use_sql").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("UseSql").HasColumnType("bit");
            entity.Property("Flags").HasColumnName("flags").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Flags").HasColumnType("smallint");
            entity.Property("ReflistFull").HasColumnName("reflist_full").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ReflistFull").HasColumnType("bit");
            entity.Property("RemoveRefs").HasColumnName("remove_refs").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("RemoveRefs").HasColumnType("bit");
            entity.Property("IdColumns").HasColumnName("id_columns").IsRequired(false).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("IdColumns").HasColumnType("nvarchar(max)");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.ImportFolderSettgs>(entity =>
        {
            entity.ToTable("ImportFolderSettgs");
            foreach (var property in typeof(global::FlexiObject.DbProvider.ImportFolderSettgs).GetProperties())
                if (!new[] { "Id", "SettingId", "FieldId", "Parent", "ImportType", "UseCreationRule", "CacheAllObjects", "IncludeSubfolders", "PerformanceFlags", "BulkSize", "IgnoreBasefilter", "CompatibilityFlag", "IdFieldsNull" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("SettingId").HasColumnName("setting_id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("SettingId").HasColumnType("int");
            entity.Property("FieldId").HasColumnName("field").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldId").HasColumnType("int");
            entity.Property("Parent").HasColumnName("parent").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Parent").HasColumnType("int");
            entity.Property("ImportType").HasColumnName("import_type").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ImportType").HasColumnType("smallint");
            entity.Property("UseCreationRule").HasColumnName("use_creation_rule").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("UseCreationRule").HasColumnType("bit");
            entity.Property("CacheAllObjects").HasColumnName("cache_all_objects").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("CacheAllObjects").HasColumnType("bit");
            entity.Property("IncludeSubfolders").HasColumnName("include_subfolders").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("IncludeSubfolders").HasColumnType("bit");
            entity.Property("PerformanceFlags").HasColumnName("performance_flags").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("PerformanceFlags").HasColumnType("int");
            entity.Property("BulkSize").HasColumnName("bulk_size").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("BulkSize").HasColumnType("int");
            entity.Property("IgnoreBasefilter").HasColumnName("ignore_basefilter").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("IgnoreBasefilter").HasColumnType("bit");
            entity.Property("CompatibilityFlag").HasColumnName("compatibility_flag").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("CompatibilityFlag").HasColumnType("bit");
            entity.Property("IdFieldsNull").HasColumnName("id_fields_null").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("IdFieldsNull").HasColumnType("bit");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.ImportColMapping>(entity =>
        {
            entity.ToTable("ImportColMapping");
            foreach (var property in typeof(global::FlexiObject.DbProvider.ImportColMapping).GetProperties())
                if (!new[] { "Id", "SettingsId", "Source", "Dest", "Flags", "AttachmentOption" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("SettingsId").HasColumnName("settings_id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("SettingsId").HasColumnType("int");
            entity.Property("Source").HasColumnName("source").IsRequired(true).HasMaxLength(80).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Source").HasColumnType("nvarchar(80)");
            entity.Property("Dest").HasColumnName("dest").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Dest").HasColumnType("int");
            entity.Property("Flags").HasColumnName("flags").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Flags").HasColumnType("tinyint");
            entity.Property("AttachmentOption").HasColumnName("attachment_option").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("AttachmentOption").HasColumnType("tinyint");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.ScheduledTask>(entity =>
        {
            entity.ToTable("ScheduledTask");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.ScheduledTask).GetProperties())
                if (!new[] { "id", "name", "type", "result_handling", "file_format", "file_name", "msg_template_id", "task_id", "import_id", "target_folder", "script_id", "script_execution" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("id");
            entity.Property("id").HasColumnName("id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("id").HasColumnType("int");
            entity.Property("name").HasColumnName("name").IsRequired(true).HasMaxLength(80).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("name").HasColumnType("nvarchar(80)");
            entity.Property("type").HasColumnName("type").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("type").HasColumnType("tinyint");
            entity.Property("result_handling").HasColumnName("result_handling").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("result_handling").HasColumnType("tinyint");
            entity.Property("file_format").HasColumnName("file_format").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("file_format").HasColumnType("tinyint");
            entity.Property("file_name").HasColumnName("file_name").IsRequired(false).HasMaxLength(254).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("file_name").HasColumnType("nvarchar(254)");
            entity.Property("msg_template_id").HasColumnName("msg_template_id").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("msg_template_id").HasColumnType("int");
            entity.Property("task_id").HasColumnName("task_id").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("task_id").HasColumnType("int");
            entity.Property("import_id").HasColumnName("import_id").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("import_id").HasColumnType("int");
            entity.Property("target_folder").HasColumnName("target_folder").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("target_folder").HasColumnType("int");
            entity.Property("script_id").HasColumnName("script_id").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("script_id").HasColumnType("int");
            entity.Property("script_execution").HasColumnName("script_execution").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("script_execution").HasColumnType("tinyint");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.Schedule>(entity =>
        {
            entity.ToTable("Schedule");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.Schedule).GetProperties())
                if (!new[] { "id", "report", "ufd", "next_date", "start", "duration_num", "duration_units", "leadtime_num", "leadtime_units", "end_type", "num_occurrences", "end_date", "pattern_type", "subtype", "repeat_num", "weekdays", "day_num", "weekday_rep", "weekday_num", "month_num", "day_offset", "enabled", "type" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("id");
            entity.Property("id").HasColumnName("id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("id").HasColumnType("int");
            entity.Property("report").HasColumnName("report").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("report").HasColumnType("int");
            entity.Property("ufd").HasColumnName("ufd").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ufd").HasColumnType("int");
            entity.Property("next_date").HasColumnName("next_date").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("next_date").HasColumnType("datetime2");
            if (Database.IsNpgsql()) entity.Property("next_date").HasColumnType("timestamp without time zone");
            entity.Property("start").HasColumnName("start").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("start").HasColumnType("datetime2");
            if (Database.IsNpgsql()) entity.Property("start").HasColumnType("timestamp without time zone");
            entity.Property("duration_num").HasColumnName("duration_num").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("duration_num").HasColumnType("int");
            entity.Property("duration_units").HasColumnName("duration_units").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("duration_units").HasColumnType("tinyint");
            entity.Property("leadtime_num").HasColumnName("leadtime_num").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("leadtime_num").HasColumnType("int");
            entity.Property("leadtime_units").HasColumnName("leadtime_units").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("leadtime_units").HasColumnType("tinyint");
            entity.Property("end_type").HasColumnName("end_type").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("end_type").HasColumnType("tinyint");
            entity.Property("num_occurrences").HasColumnName("num_occurrences").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("num_occurrences").HasColumnType("int");
            entity.Property("end_date").HasColumnName("end_date").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("end_date").HasColumnType("datetime2");
            if (Database.IsNpgsql()) entity.Property("end_date").HasColumnType("timestamp without time zone");
            entity.Property("pattern_type").HasColumnName("pattern_type").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("pattern_type").HasColumnType("tinyint");
            entity.Property("subtype").HasColumnName("subtype").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("subtype").HasColumnType("tinyint");
            entity.Property("repeat_num").HasColumnName("repeat_num").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("repeat_num").HasColumnType("smallint");
            entity.Property("weekdays").HasColumnName("weekdays").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("weekdays").HasColumnType("tinyint");
            entity.Property("day_num").HasColumnName("day_num").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("day_num").HasColumnType("tinyint");
            entity.Property("weekday_rep").HasColumnName("weekday_rep").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("weekday_rep").HasColumnType("tinyint");
            entity.Property("weekday_num").HasColumnName("weekday_num").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("weekday_num").HasColumnType("tinyint");
            entity.Property("month_num").HasColumnName("month_num").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("month_num").HasColumnType("tinyint");
            entity.Property("day_offset").HasColumnName("day_offset").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("day_offset").HasColumnType("smallint");
            entity.Property("enabled").HasColumnName("enabled").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("enabled").HasColumnType("bit");
            entity.Property("type").HasColumnName("type").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("type").HasColumnType("tinyint");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.InfrastructureProperty>(entity =>
        {
            entity.ToTable("InfrastructureProperties");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.InfrastructureProperty).GetProperties())
                if (!new[] { "Id", "area", "type", "data" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("area").HasColumnName("area").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("area").HasColumnType("int");
            entity.Property("type").HasColumnName("type").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("type").HasColumnType("smallint");
            entity.Property("data").HasColumnName("data").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("data").HasColumnType("varbinary(max)");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.ModifyAction>(entity =>
        {
            entity.ToTable("Actions");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.ModifyAction).GetProperties())
                if (!new[] { "Id", "ActionType", "Type", "FolderId", "Condition", "Title", "Description", "Script", "ExecutionParams", "Position", "Folder" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("ActionType").HasColumnName("ActionType").IsRequired(true).HasConversion<byte>().ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ActionType").HasColumnType("tinyint");
            entity.Property("Type").HasColumnName("Type").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Type").HasColumnType("tinyint");
            entity.Property("FolderId").HasColumnName("Folder").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
            entity.Property("Condition").HasColumnName("Condition").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Condition").HasColumnType("int");
            entity.Property("Title").HasColumnName("Title").IsRequired(true).HasMaxLength(200).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Title").HasColumnType("nvarchar(200)");
            entity.Property("Description").HasColumnName("Description").IsRequired(false).HasMaxLength(1000).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Description").HasColumnType("nvarchar(1000)");
            entity.Property("Script").HasColumnName("Script").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Script").HasColumnType("int");
            entity.Property("ExecutionParams").HasColumnName("ExecutionParams").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ExecutionParams").HasColumnType("tinyint");
            entity.Property("Position").HasColumnName("Position").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Position").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.WindowLayout>(entity =>
        {
            entity.ToTable("WindowLayout");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.WindowLayout).GetProperties())
                if (!new[] { "Id", "UserId", "Width", "Height", "Left", "Top", "Maximized", "PanesStream" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("UserId").HasColumnName("user_").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("UserId").HasColumnType("int");
            entity.Property("Width").HasColumnName("width").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Width").HasColumnType("int");
            entity.Property("Height").HasColumnName("height").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Height").HasColumnType("int");
            entity.Property("Left").HasColumnName("left").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Left").HasColumnType("int");
            entity.Property("Top").HasColumnName("top").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Top").HasColumnType("int");
            entity.Property("Maximized").HasColumnName("maximized").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Maximized").HasColumnType("bit");
            entity.Property("PanesStream").HasColumnName("panes_stream").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("PanesStream").HasColumnType("varbinary(max)");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.ViewLayoutTmp>(entity =>
        {
            entity.ToTable("ViewLayoutTmp");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.ViewLayoutTmp).GetProperties())
                if (!new[] { "Id", "UserId", "FolderId", "Layout" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("UserId").HasColumnName("User_").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("UserId").HasColumnType("bigint");
            entity.Property("FolderId").HasColumnName("Folder").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
            entity.Property("Layout").HasColumnName("Layout").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Layout").HasColumnType("varbinary(max)");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.ObjectDef>(entity =>
        {
            entity.ToTable("ObjectReport");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.ObjectDef).GetProperties())
                if (!new[] { "Id", "FolderId", "UserDeletedById", "temporary", "Created", "Folder", "HistoryList" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("bigint");
            entity.Property("FolderId").HasColumnName("area").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
            entity.Property("UserDeletedById").HasColumnName("deleted_by_user").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("UserDeletedById").HasColumnType("int");
            entity.Property("temporary").HasColumnName("temporary").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("temporary").HasColumnType("bit");
            entity.Property("Created").HasColumnName("created").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Created").HasColumnType("smalldatetime");
            if (Database.IsNpgsql()) entity.Property("Created").HasColumnType("timestamp without time zone");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.Condition>(entity =>
        {
            entity.ToTable("Condition");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.Condition).GetProperties())
                if (!new[] { "Id", "Rule", "Operator", "ParentId", "Property", "KeyProperty", "Comparison", "ParamName", "AskUser", "MatchAll", "PropertyFlag", "ParamPos", "ParamSharedName" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("Rule").HasColumnName("Rule").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Rule").HasColumnType("int");
            entity.Property("Operator").HasColumnName("Operator").IsRequired(true).HasConversion<byte>().ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Operator").HasColumnType("tinyint");
            entity.Property("ParentId").HasColumnName("Parent").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ParentId").HasColumnType("int");
            entity.Property("Property").HasColumnName("Property").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Property").HasColumnType("tinyint");
            entity.Property("KeyProperty").HasColumnName("KeyProperty").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("KeyProperty").HasColumnType("int");
            entity.Property("Comparison").HasColumnName("Comparison").IsRequired(true).HasConversion<byte>().ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Comparison").HasColumnType("tinyint");
            entity.Property("ParamName").HasColumnName("ParamName").IsRequired(false).HasMaxLength(40).IsUnicode(true).IsFixedLength(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ParamName").HasColumnType("nchar(40)");
            entity.Property("AskUser").HasColumnName("AskUser").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("AskUser").HasColumnType("bit");
            entity.Property("MatchAll").HasColumnName("MatchAll").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("MatchAll").HasColumnType("bit");
            entity.Property("PropertyFlag").HasColumnName("PropertyFlag").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("PropertyFlag").HasColumnType("tinyint");
            entity.Property("ParamPos").HasColumnName("ParamPos").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ParamPos").HasColumnType("smallint");
            entity.Property("ParamSharedName").HasColumnName("ParamSharedName").IsRequired(false).HasMaxLength(40).IsUnicode(true).IsFixedLength(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ParamSharedName").HasColumnType("nchar(40)");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.Rule>(entity =>
        {
            entity.ToTable("Rule");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.Rule).GetProperties())
                if (!new[] { "Id", "RuleType", "RefId" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("RuleType").HasColumnName("RuleType").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("RuleType").HasColumnType("tinyint");
            entity.Property("RefId").HasColumnName("RefId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("RefId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.ConditionStps>(entity =>
        {
            entity.ToTable("ConditionStps");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.ConditionStps).GetProperties())
                if (!new[] { "Id", "ConditionId", "UserFieldId" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("ConditionId").HasColumnName("Condition").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ConditionId").HasColumnType("int");
            entity.Property("UserFieldId").HasColumnName("UserField").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("UserFieldId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.UserFieldProp>(entity =>
        {
            entity.ToTable("UserFieldProp");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.UserFieldProp).GetProperties())
                if (!new[] { "Id", "FieldId", "FolderId", "Flag", "Type", "UseScript", "Script" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("FieldId").HasColumnName("UsefFieldDef").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldId").HasColumnType("int");
            entity.Property("FolderId").HasColumnName("Folder").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
            entity.Property("Flag").HasColumnName("Flag").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Flag").HasColumnType("bit");
            entity.Property("Type").HasColumnName("Type").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Type").HasColumnType("tinyint");
            entity.Property("UseScript").HasColumnName("UseScript").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("UseScript").HasColumnType("bit");
            entity.Property("Script").HasColumnName("Script").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Script").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.ConditionParam>(entity =>
        {
            entity.ToTable("ConditionParams");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.ConditionParam).GetProperties())
                if (!new[] { "Id", "ObjectId", "ConditionId", "Value", "LongValue", "StrValue", "DoubleValue", "LongValueHigh", "ObjectType" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("ObjectId").HasColumnName("Object").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ObjectId").HasColumnType("int");
            entity.Property("ConditionId").HasColumnName("Condition").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ConditionId").HasColumnType("int");
            entity.Property("Value").HasColumnName("Value").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Value").HasColumnType("tinyint");
            entity.Property("LongValue").HasColumnName("LongValue").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("LongValue").HasColumnType("bigint");
            entity.Property("StrValue").HasColumnName("StrValue").IsRequired(false).HasMaxLength(120).IsUnicode(true).IsFixedLength(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("StrValue").HasColumnType("nchar(120)");
            entity.Property("DoubleValue").HasColumnName("DoubleValue").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("DoubleValue").HasColumnType("float");
            entity.Property("LongValueHigh").HasColumnName("LongValueHigh").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("LongValueHigh").HasColumnType("int");
            entity.Property("ObjectType").HasColumnName("ObjectType").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ObjectType").HasColumnType("tinyint");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SummaryResultFields>(entity =>
        {
            entity.ToTable("SummaryResultFields");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.SummaryResultFields).GetProperties())
                if (!new[] { "Id", "SummaryDefId", "FieldDefId", "SummaryDef" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("SummaryDefId").HasColumnName("SummaryDefId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("SummaryDefId").HasColumnType("int");
            entity.Property("FieldDefId").HasColumnName("UserFieldDef").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldDefId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SummaryAddFields>(entity =>
        {
            entity.ToTable("SummaryAddFields");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.SummaryAddFields).GetProperties())
                if (!new[] { "Id", "SummaryDefId", "FieldId", "SummaryDef", "SummaryAddFieldsStps" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("SummaryDefId").HasColumnName("SummaryDef").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("SummaryDefId").HasColumnType("int");
            entity.Property("FieldId").HasColumnName("UserFieldId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SummaryAddFieldsStps>(entity =>
        {
            entity.ToTable("SummaryAddFieldsStps");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.SummaryAddFieldsStps).GetProperties())
                if (!new[] { "Id", "AddFieldId", "FieldDefId", "AddField" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("AddFieldId").HasColumnName("AddFieldId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("AddFieldId").HasColumnType("int");
            entity.Property("FieldDefId").HasColumnName("UserFieldDef").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldDefId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SummaryDefinition>(entity =>
        {
            entity.ToTable("SummaryDefinition");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.SummaryDefinition).GetProperties())
                if (!new[] { "Id", "Name", "Type", "FolderId", "RefField", "ScriptId", "ModifObjFlags", "RecalcAfterRemove", "StoreZero", "SummaryResultFields", "SummaryAddFields", "Folder", "SummaryFieldSteps" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("Name").HasColumnName("Name").IsRequired(true).HasMaxLength(80).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Name").HasColumnType("nvarchar(80)");
            entity.Property("Type").HasColumnName("Type").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Type").HasColumnType("tinyint");
            entity.Property("FolderId").HasColumnName("Folder").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
            entity.Property("RefField").HasColumnName("RefField").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("RefField").HasColumnType("int");
            entity.Property("ScriptId").HasColumnName("ScriptId").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ScriptId").HasColumnType("int");
            entity.Property("ModifObjFlags").HasColumnName("ModifObjFlags").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ModifObjFlags").HasColumnType("int");
            entity.Property("RecalcAfterRemove").HasColumnName("RecalcAfterRemove").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("RecalcAfterRemove").HasColumnType("bit");
            entity.Property("StoreZero").HasColumnName("StoreZero").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("StoreZero").HasColumnType("bit");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SummaryFieldSteps>(entity =>
        {
            entity.ToTable("SummaryFieldSteps");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.SummaryFieldSteps).GetProperties())
                if (!new[] { "Id", "SummaryDefId", "FieldId", "SummaryDef" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("SummaryDefId").HasColumnName("SummaryDefId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("SummaryDefId").HasColumnType("int");
            entity.Property("FieldId").HasColumnName("UserFieldDef").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.Notifications>(entity =>
        {
            entity.ToTable("Notifications");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.Notifications).GetProperties())
                if (!new[] { "Id", "Created", "Sender_Id", "Reciver_Id", "IsReaded", "Readed_date", "Linked_object", "Text" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("Created").HasColumnName("Created").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Created").HasColumnType("smalldatetime");
            if (Database.IsNpgsql()) entity.Property("Created").HasColumnType("timestamp without time zone");
            entity.Property("Sender_Id").HasColumnName("Sender_Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Sender_Id").HasColumnType("bigint");
            entity.Property("Reciver_Id").HasColumnName("Reciver_Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Reciver_Id").HasColumnType("bigint");
            entity.Property("IsReaded").HasColumnName("IsReaded").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("IsReaded").HasColumnType("bit");
            entity.Property("Readed_date").HasColumnName("Readed_date").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Readed_date").HasColumnType("smalldatetime");
            if (Database.IsNpgsql()) entity.Property("Readed_date").HasColumnType("timestamp without time zone");
            entity.Property("Linked_object").HasColumnName("Linked_object").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Linked_object").HasColumnType("bigint");
            entity.Property("Text").HasColumnName("Text").IsRequired(false).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Text").HasColumnType("nvarchar(max)");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.Form>(entity =>
        {
            entity.ToTable("Form");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.Form).GetProperties())
                if (!new[] { "Id", "FolderId", "Name", "Type" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("FolderId").HasColumnName("Folder").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
            entity.Property("Name").HasColumnName("Name").IsRequired(true).HasMaxLength(255).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Name").HasColumnType("nvarchar(255)");
            entity.Property("Type").HasColumnName("Type").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Type").HasColumnType("tinyint");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.FormProperty>(entity =>
        {
            entity.ToTable("FormProperty");
            foreach (var property in typeof(global::FlexiObject.DbProvider.FormProperty).GetProperties())
                if (!new[] { "Id", "RefType", "Ref", "Name", "DataType", "Value" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("RefType").HasColumnName("RefType").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("RefType").HasColumnType("tinyint");
            entity.Property("Ref").HasColumnName("Ref").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Ref").HasColumnType("int");
            entity.Property("Name").HasColumnName("Name").IsRequired(true).HasMaxLength(60).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Name").HasColumnType("nvarchar(60)");
            entity.Property("DataType").HasColumnName("DataType").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("DataType").HasColumnType("int");
            entity.Property("Value").HasColumnName("Value").IsRequired(false).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Value").HasColumnType("nvarchar(max)");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SchemaHistory>(entity =>
        {
            entity.ToTable("SchemaHistory");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.SchemaHistory).GetProperties())
                if (!new[] { "Id", "Type", "Reference", "EventDate", "UserId", "FolderId", "FolderName", "OldName", "NewName", "Action", "DeletedReference", "DeletedArea", "Version", "IpAddress", "Username" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("Type").HasColumnName("Type").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Type").HasColumnType("int");
            entity.Property("Reference").HasColumnName("Reference").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Reference").HasColumnType("int");
            entity.Property("EventDate").HasColumnName("EventDate").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("EventDate").HasColumnType("smalldatetime");
            if (Database.IsNpgsql()) entity.Property("EventDate").HasColumnType("timestamp without time zone");
            entity.Property("UserId").HasColumnName("User_Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("UserId").HasColumnType("int");
            entity.Property("FolderId").HasColumnName("Folder_Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
            entity.Property("FolderName").HasColumnName("Folder_Name").IsRequired(false).HasMaxLength(200).IsUnicode(true).IsFixedLength(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderName").HasColumnType("nchar(200)");
            entity.Property("OldName").HasColumnName("Old_Name").IsRequired(false).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("OldName").HasColumnType("nvarchar(max)");
            entity.Property("NewName").HasColumnName("New_Name").IsRequired(false).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("NewName").HasColumnType("nvarchar(max)");
            entity.Property("Action").HasColumnName("Action").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Action").HasColumnType("tinyint");
            entity.Property("DeletedReference").HasColumnName("Deleted_Reference").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("DeletedReference").HasColumnType("int");
            entity.Property("DeletedArea").HasColumnName("Deleted_Area").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("DeletedArea").HasColumnType("int");
            entity.Property("Version").HasColumnName("Version").IsRequired(true).HasMaxLength(50).IsUnicode(true).IsFixedLength(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Version").HasColumnType("nchar(50)");
            entity.Property("IpAddress").HasColumnName("Ip_Address").IsRequired(false).HasMaxLength(50).IsUnicode(true).IsFixedLength(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("IpAddress").HasColumnType("nchar(50)");
            entity.Property("Username").HasColumnName("Username").IsRequired(false).HasMaxLength(128).IsUnicode(true).IsFixedLength(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Username").HasColumnType("nchar(128)");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.AppFolder>(entity =>
        {
            entity.ToTable("AppFolders");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.AppFolder).GetProperties())
                if (!new[] { "Id", "AppFolderId", "FolderId" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("AppFolderId").HasColumnName("AppFolder_Id").IsRequired(true).HasConversion<int>().ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("AppFolderId").HasColumnType("int");
            entity.Property("FolderId").HasColumnName("Folder_Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.AppFolderField>(entity =>
        {
            entity.ToTable("AppFolderFields");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.AppFolderField).GetProperties())
                if (!new[] { "Id", "AppFolderId", "AppField", "FolderFieldId" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("AppFolderId").HasColumnName("AppFolder").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("AppFolderId").HasColumnType("int");
            entity.Property("AppField").HasColumnName("AppField_id").IsRequired(true).HasConversion<int>().ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("AppField").HasColumnType("int");
            entity.Property("FolderFieldId").HasColumnName("UserField_Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderFieldId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.AppUsersUserGroups>(entity =>
        {
            entity.ToTable("AppUsers_UserGroups");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.AppUsersUserGroups).GetProperties())
                if (!new[] { "Id", "UserId", "UserGroupId" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("UserId").HasColumnName("User_Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("UserId").HasColumnType("int");
            entity.Property("UserGroupId").HasColumnName("User_Group").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("UserGroupId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.AppUser>(entity =>
        {
            entity.ToTable("AppUsers");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.AppUser).GetProperties())
                if (!new[] { "Id", "LoginName", "DisplayName", "FirstName", "LastName", "Department", "Phone", "IsAdministrator", "Password", "Email", "IsGroup", "GroupMail", "IsLocked", "IsActive", "Property", "LoginMode", "DomainName", "Calendar", "ObjectId", "Modified", "Pwd_enc_type" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("LoginName").HasColumnName("LoginName").IsRequired(false).HasMaxLength(254).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("LoginName").HasColumnType("nvarchar(254)");
            entity.Property("DisplayName").HasColumnName("DisplayName").IsRequired(true).HasMaxLength(254).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("DisplayName").HasColumnType("nvarchar(254)");
            entity.Property("FirstName").HasColumnName("FirstName").IsRequired(false).HasMaxLength(254).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FirstName").HasColumnType("nvarchar(254)");
            entity.Property("LastName").HasColumnName("LastName").IsRequired(false).HasMaxLength(254).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("LastName").HasColumnType("nvarchar(254)");
            entity.Property("Department").HasColumnName("Department").IsRequired(false).HasMaxLength(254).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Department").HasColumnType("nvarchar(254)");
            entity.Property("Phone").HasColumnName("Phone").IsRequired(false).HasMaxLength(254).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Phone").HasColumnType("nvarchar(254)");
            entity.Property("IsAdministrator").HasColumnName("Superuser").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("IsAdministrator").HasColumnType("bit");
            entity.Property("Password").HasColumnName("Password").IsRequired(false).HasMaxLength(254).IsUnicode(true).IsFixedLength(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Password").HasColumnType("nchar(254)");
            entity.Property("Email").HasColumnName("EmailAddress").IsRequired(false).HasMaxLength(254).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Email").HasColumnType("nvarchar(254)");
            entity.Property("IsGroup").HasColumnName("IsGroup").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("IsGroup").HasColumnType("bit");
            entity.Property("GroupMail").HasColumnName("GroupMail").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("GroupMail").HasColumnType("tinyint");
            entity.Property("IsLocked").HasColumnName("IsLocked").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("IsLocked").HasColumnType("bit");
            entity.Property("IsActive").HasColumnName("IsActive").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("IsActive").HasColumnType("bit");
            entity.Property("Property").HasColumnName("Property").IsRequired(false).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Property").HasColumnType("nvarchar(max)");
            entity.Property("LoginMode").HasColumnName("LoginMode").IsRequired(true).HasConversion<byte>().ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("LoginMode").HasColumnType("tinyint");
            entity.Property("DomainName").HasColumnName("DomainName").IsRequired(false).HasMaxLength(254).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("DomainName").HasColumnType("nvarchar(254)");
            entity.Property("Calendar").HasColumnName("Calendar").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Calendar").HasColumnType("int");
            entity.Property("ObjectId").HasColumnName("Object_Id").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ObjectId").HasColumnType("bigint");
            entity.Property("Modified").HasColumnName("Modified").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Modified").HasColumnType("datetime2");
            if (Database.IsNpgsql()) entity.Property("Modified").HasColumnType("timestamp without time zone");
            entity.Property("Pwd_enc_type").HasColumnName("Pwd_enc_type").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Pwd_enc_type").HasColumnType("tinyint");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Privilege>(entity =>
        {
            entity.ToTable("Privilege");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Privilege).GetProperties())
                if (!new[] { "Id", "AppUserId", "FolderId", "Level" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("AppUserId").HasColumnName("AppUser").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("AppUserId").HasColumnType("int");
            entity.Property("FolderId").HasColumnName("FolderId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("int");
            entity.Property("Level").HasColumnName("Level").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Level").HasColumnType("tinyint");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.History>(entity =>
        {
            entity.ToTable("History");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.History).GetProperties())
                if (!new[] { "Id", "ObjectId", "ChangeDate", "ModifiedById", "Attribute", "UserField", "OldValue", "NewValue", "State", "Format", "Object" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("ObjectId").HasColumnName("ObjectId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ObjectId").HasColumnType("bigint");
            entity.Property("ChangeDate").HasColumnName("ChangeDate").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ChangeDate").HasColumnType("smalldatetime");
            if (Database.IsNpgsql()) entity.Property("ChangeDate").HasColumnType("timestamp without time zone");
            entity.Property("ModifiedById").HasColumnName("ModifiedBy").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ModifiedById").HasColumnType("int");
            entity.Property("Attribute").HasColumnName("Attribute").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Attribute").HasColumnType("tinyint");
            entity.Property("UserField").HasColumnName("UserField").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("UserField").HasColumnType("int");
            entity.Property("OldValue").HasColumnName("OldValue").IsRequired(false).HasMaxLength(256).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("OldValue").HasColumnType("nvarchar(256)");
            entity.Property("NewValue").HasColumnName("NewValue").IsRequired(false).HasMaxLength(256).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("NewValue").HasColumnType("nvarchar(256)");
            entity.Property("State").HasColumnName("State").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("State").HasColumnType("int");
            entity.Property("Format").HasColumnName("Format").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Format").HasColumnType("tinyint");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.DeletionLog>(entity =>
        {
            entity.ToTable("DeletionLog");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.DeletionLog).GetProperties())
                if (!new[] { "Id", "ObjectId", "FolderId", "ObjectName", "DeletedTime", "DeletedBy" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("ObjectId").HasColumnName("ObjectId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ObjectId").HasColumnType("bigint");
            entity.Property("FolderId").HasColumnName("FolderId").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FolderId").HasColumnType("bigint");
            entity.Property("ObjectName").HasColumnName("ObjectName").IsRequired(true).HasMaxLength(255).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ObjectName").HasColumnType("nvarchar(255)");
            entity.Property("DeletedTime").HasColumnName("DeletedTime").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("DeletedTime").HasColumnType("smalldatetime");
            if (Database.IsNpgsql()) entity.Property("DeletedTime").HasColumnType("timestamp without time zone");
            entity.Property("DeletedBy").HasColumnName("DeletedBy").IsRequired(true).HasMaxLength(500).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("DeletedBy").HasColumnType("nvarchar(500)");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.ConditionValueFields>(entity =>
        {
            entity.ToTable("ConditionValueFlds");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.ConditionValueFields).GetProperties())
                if (!new[] { "Id", "CondParamsId", "FieldId" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedOnAdd();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("CondParamsId").HasColumnName("CondParams").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("CondParamsId").HasColumnType("int");
            entity.Property("FieldId").HasColumnName("Field").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.ImportCmSteps>(entity =>
        {
            entity.ToTable("ImportColMappStps");
            foreach (var property in typeof(global::FlexiObject.DbProvider.ImportCmSteps).GetProperties())
                if (!new[] { "Id", "ColMappingId", "FieldId" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("ColMappingId").HasColumnName("col_mapping_id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ColMappingId").HasColumnType("int");
            entity.Property("FieldId").HasColumnName("userfield").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FieldId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.ImportFldDestFld>(entity =>
        {
            entity.ToTable("ImportFldDestFld");
            foreach (var property in typeof(global::FlexiObject.DbProvider.ImportFldDestFld).GetProperties())
                if (!new[] { "Id", "FldSettingsId", "DestFolderId" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("FldSettingsId").HasColumnName("fld_settings_id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("FldSettingsId").HasColumnType("int");
            entity.Property("DestFolderId").HasColumnName("dest_folder").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("DestFolderId").HasColumnType("int");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.ScriptHistory>(entity =>
        {
            entity.ToTable("ScriptHistory");
            foreach (var property in typeof(global::FlexiObject.DbProvider.Entities.ScriptHistory).GetProperties())
                if (!new[] { "Id", "Script", "CreatedBy", "ModifiedBy", "PublishedBy", "Created", "Modified", "Published", "IsPublished" }.Contains(property.Name))
                    entity.Ignore(property.Name);
            entity.HasKey("Id");
            entity.Property("Id").HasColumnName("Id").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Id").HasColumnType("int");
            entity.Property("Script").HasColumnName("Script").IsRequired(false).IsUnicode(true).IsFixedLength(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Script").HasColumnType("nvarchar(max)");
            entity.Property("CreatedBy").HasColumnName("CreatedBy").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("CreatedBy").HasColumnType("int");
            entity.Property("ModifiedBy").HasColumnName("ModifiedBy").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("ModifiedBy").HasColumnType("int");
            entity.Property("PublishedBy").HasColumnName("PublishedBy").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("PublishedBy").HasColumnType("int");
            entity.Property("Created").HasColumnName("Created").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Created").HasColumnType("smalldatetime");
            if (Database.IsNpgsql()) entity.Property("Created").HasColumnType("timestamp without time zone");
            entity.Property("Modified").HasColumnName("Modified").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Modified").HasColumnType("smalldatetime");
            if (Database.IsNpgsql()) entity.Property("Modified").HasColumnType("timestamp without time zone");
            entity.Property("Published").HasColumnName("Published").IsRequired(false).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("Published").HasColumnType("smalldatetime");
            if (Database.IsNpgsql()) entity.Property("Published").HasColumnType("timestamp without time zone");
            entity.Property("IsPublished").HasColumnName("IsPublished").IsRequired(true).ValueGeneratedNever();
            if (Database.IsSqlServer()) entity.Property("IsPublished").HasColumnType("bit");
        });
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.DefaultValue>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.ObjectFolder), "Folder")
            .WithMany().HasForeignKey("FolderId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("ObjectType_DefaultValue");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.DefaultValue>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.FieldDefinition), "UserField")
            .WithMany().HasForeignKey("UserFieldId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FieldDefinition_DefaultValue");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.Numbering>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.ObjectFolder), "Folder")
            .WithMany().HasForeignKey("FolderId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("ObjectType_Numbering");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SchemaFieldDefinition>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.FieldDefinition), null)
            .WithMany().HasForeignKey("Id").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FieldDefinition_RunTimeFieldDef");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SchemeTableDefinition>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.ObjectFolder), null)
            .WithMany().HasForeignKey("Id").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("ObjectType_RunTimeTableDef");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.Script>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.ObjectFolder), "Folder")
            .WithMany().HasForeignKey("FolderId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("ObjectType_Script");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.FieldDefinition>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.ObjectFolder), "Folder")
            .WithMany("FieldDefinitions").HasForeignKey("FolderId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("ObjectType_FieldDefinition");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.WfStateTransition>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.FieldDefinition), "Field")
            .WithMany("StateTransitions").HasForeignKey("FieldId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FieldDefinition_StatusChange");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.WfState>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.FieldDefinition), "Field")
            .WithMany("Status").HasForeignKey("FieldId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FieldDefinition_Status");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SysParam>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.SysParamTable), null)
            .WithMany().HasForeignKey("TableId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("SysParamTable_SysParam");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.ListProperty>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.FieldDefinition), "Field")
            .WithMany("ListProperties").HasForeignKey("FieldId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FieldDefinition_ListProperty");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.ListProperty>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.ObjectFolder), "Folder")
            .WithMany("ListProperties").HasForeignKey("FolderId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("ObjectType_ListProperty");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.ModifyAction>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.ObjectFolder), "Folder")
            .WithMany("Actions").HasForeignKey("FolderId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("ObjectType_Actions");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.ObjectDef>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.ObjectFolder), "Folder")
            .WithMany("Objects").HasForeignKey("FolderId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("ObjectType_ObjectReport");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SummaryResultFields>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.SummaryDefinition), "SummaryDef")
            .WithMany("SummaryResultFields").HasForeignKey("SummaryDefId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("SummaryDefinition_SummaryResultFields");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SummaryAddFields>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.SummaryDefinition), "SummaryDef")
            .WithMany("SummaryAddFields").HasForeignKey("SummaryDefId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("SummaryDefinition_SummaryAddFields");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SummaryAddFieldsStps>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.SummaryAddFields), "AddField")
            .WithMany("SummaryAddFieldsStps").HasForeignKey("AddFieldId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("SummaryAddFields_SummaryAddFieldsStps");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SummaryDefinition>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.ObjectFolder), "Folder")
            .WithMany("SummaryDefinition").HasForeignKey("FolderId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("ObjectType_SummaryDefinition");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SummaryFieldSteps>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.SummaryDefinition), "SummaryDef")
            .WithMany("SummaryFieldSteps").HasForeignKey("SummaryDefId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("SummaryDefinition_SummaryFieldSteps");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.SchemaHistory>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.ObjectFolder), null)
            .WithMany("HistoriEntries").HasForeignKey("FolderId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("ObjectType_SchemaHistory");
        modelBuilder.Entity<global::FlexiObject.DbProvider.Entities.History>().HasOne(typeof(global::FlexiObject.DbProvider.Entities.ObjectDef), "Object")
            .WithMany("HistoryList").HasForeignKey("ObjectId").HasPrincipalKey("Id")
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("ObjectReport_History");
    }
}
