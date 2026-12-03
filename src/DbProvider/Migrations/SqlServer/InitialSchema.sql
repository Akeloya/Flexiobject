-- Frozen initial schema for the documented DataBaseModel.dbml baseline.
-- Extra tables, columns, indexes, triggers and import data are deliberately retained.
DECLARE @expected TABLE ([TableName] sysname, [ColumnName] sysname, [TypeName] sysname, [Length] int, [Precision] int, [Scale] int, [Nullable] bit, [Identity] bit);
INSERT INTO @expected VALUES
(N'AppearRule', N'Id', N'int', -2, -1, -1, 0, 0),
(N'AppearRule', N'ViewId', N'int', -2, -1, -1, 0, 0),
(N'AppearRule', N'always', N'bit', -2, -1, -1, 0, 0),
(N'AppearRule', N'Position', N'tinyint', -2, -1, -1, 0, 0),
(N'AppearRule', N'ForeColor', N'int', -2, -1, -1, 1, 0),
(N'AppearRule', N'BackColor', N'int', -2, -1, -1, 1, 0),
(N'AppearRule', N'Picture', N'int', -2, -1, -1, 1, 0),
(N'AppearRule', N'FontName', N'nvarchar', 508, -1, -1, 1, 0),
(N'AppearRule', N'FontWeight', N'tinyint', -2, -1, -1, 1, 0),
(N'AppearRule', N'Italic', N'tinyint', -2, -1, -1, 1, 0),
(N'AppearRule', N'TextDecoration', N'tinyint', -2, -1, -1, 1, 0),
(N'AppearView', N'Id', N'int', -2, -1, -1, 0, 1),
(N'AppearView', N'User', N'bigint', -2, -1, -1, 0, 0),
(N'AppearView', N'ObjectType', N'int', -2, -1, -1, 0, 0),
(N'AppFolderFields', N'Id', N'int', -2, -1, -1, 0, 1),
(N'AppFolderFields', N'UserField_Id', N'int', -2, -1, -1, 0, 0),
(N'AppFolderFields', N'AppField_id', N'int', -2, -1, -1, 0, 0),
(N'AppFolderFields', N'AppFolder', N'int', -2, -1, -1, 0, 0),
(N'AppFolders', N'Id', N'int', -2, -1, -1, 0, 1),
(N'AppFolders', N'Folder_Id', N'int', -2, -1, -1, 0, 0),
(N'AppFolders', N'AppFolder_Id', N'int', -2, -1, -1, 0, 0),
(N'AppUsers', N'Id', N'int', -2, -1, -1, 0, 0),
(N'AppUsers', N'LoginName', N'nvarchar', 508, -1, -1, 1, 0),
(N'AppUsers', N'DisplayName', N'nvarchar', 508, -1, -1, 0, 0),
(N'AppUsers', N'Department', N'nvarchar', 508, -1, -1, 1, 0),
(N'AppUsers', N'Phone', N'nvarchar', 508, -1, -1, 1, 0),
(N'AppUsers', N'Superuser', N'bit', -2, -1, -1, 0, 0),
(N'AppUsers', N'Password', N'nchar', 508, -1, -1, 1, 0),
(N'AppUsers', N'EmailAddress', N'nvarchar', 508, -1, -1, 1, 0),
(N'AppUsers', N'IsGroup', N'bit', -2, -1, -1, 0, 0),
(N'AppUsers', N'GroupMail', N'tinyint', -2, -1, -1, 0, 0),
(N'AppUsers', N'IsActive', N'bit', -2, -1, -1, 0, 0),
(N'AppUsers', N'LoginMode', N'tinyint', -2, -1, -1, 0, 0),
(N'AppUsers', N'DomainName', N'nvarchar', 508, -1, -1, 1, 0),
(N'AppUsers', N'Object_Id', N'bigint', -2, -1, -1, 1, 0),
(N'AppUsers', N'Modified', N'datetime2', -2, -1, 7, 1, 0),
(N'AppUsers', N'FirstName', N'nvarchar', 508, -1, -1, 1, 0),
(N'AppUsers', N'LastName', N'nvarchar', 508, -1, -1, 1, 0),
(N'AppUsers', N'IsLocked', N'bit', -2, -1, -1, 0, 0),
(N'AppUsers', N'Property', N'nvarchar', -1, -1, -1, 1, 0),
(N'AppUsers', N'Calendar', N'int', -2, -1, -1, 0, 0),
(N'AppUsers', N'Pwd_enc_type', N'tinyint', -2, -1, -1, 0, 0),
(N'AppUsers_UserGroups', N'Id', N'int', -2, -1, -1, 0, 1),
(N'AppUsers_UserGroups', N'User_Id', N'int', -2, -1, -1, 0, 0),
(N'AppUsers_UserGroups', N'User_Group', N'int', -2, -1, -1, 0, 0),
(N'Condition', N'Id', N'int', -2, -1, -1, 0, 0),
(N'Condition', N'Rule', N'int', -2, -1, -1, 0, 0),
(N'Condition', N'Operator', N'tinyint', -2, -1, -1, 0, 0),
(N'Condition', N'Property', N'tinyint', -2, -1, -1, 0, 0),
(N'Condition', N'KeyProperty', N'int', -2, -1, -1, 0, 0),
(N'Condition', N'Comparison', N'tinyint', -2, -1, -1, 0, 0),
(N'Condition', N'ParamName', N'nchar', 80, -1, -1, 1, 0),
(N'Condition', N'MatchAll', N'bit', -2, -1, -1, 1, 0),
(N'Condition', N'PropertyFlag', N'tinyint', -2, -1, -1, 1, 0),
(N'Condition', N'ParamPos', N'smallint', -2, -1, -1, 1, 0),
(N'Condition', N'Parent', N'int', -2, -1, -1, 0, 0),
(N'Condition', N'AskUser', N'bit', -2, -1, -1, 1, 0),
(N'Condition', N'ParamSharedName', N'nchar', 80, -1, -1, 1, 0),
(N'ConditionParams', N'Id', N'int', -2, -1, -1, 0, 1),
(N'ConditionParams', N'Value', N'tinyint', -2, -1, -1, 0, 0),
(N'ConditionParams', N'LongValue', N'bigint', -2, -1, -1, 0, 0),
(N'ConditionParams', N'StrValue', N'nchar', 240, -1, -1, 1, 0),
(N'ConditionParams', N'DoubleValue', N'float', -2, -1, -1, 0, 0),
(N'ConditionParams', N'LongValueHigh', N'int', -2, -1, -1, 0, 0),
(N'ConditionParams', N'ObjectType', N'tinyint', -2, -1, -1, 0, 0),
(N'ConditionParams', N'Object', N'int', -2, -1, -1, 0, 0),
(N'ConditionParams', N'Condition', N'int', -2, -1, -1, 0, 0),
(N'ConditionStps', N'Id', N'int', -2, -1, -1, 0, 1),
(N'ConditionStps', N'Condition', N'int', -2, -1, -1, 0, 0),
(N'ConditionStps', N'UserField', N'int', -2, -1, -1, 0, 0),
(N'ConditionValueFlds', N'Id', N'int', -2, -1, -1, 0, 1),
(N'ConditionValueFlds', N'CondParams', N'int', -2, -1, -1, 0, 0),
(N'ConditionValueFlds', N'Field', N'int', -2, -1, -1, 0, 0),
(N'DeletionLog', N'Id', N'int', -2, -1, -1, 0, 1),
(N'DeletionLog', N'ObjectId', N'bigint', -2, -1, -1, 0, 0),
(N'DeletionLog', N'FolderId', N'bigint', -2, -1, -1, 0, 0),
(N'DeletionLog', N'ObjectName', N'nvarchar', 510, -1, -1, 0, 0),
(N'DeletionLog', N'DeletedTime', N'smalldatetime', -2, -1, -1, 0, 0),
(N'DeletionLog', N'DeletedBy', N'nvarchar', 1000, -1, -1, 0, 0),
(N'Form', N'Id', N'int', -2, -1, -1, 0, 0),
(N'Form', N'Name', N'nvarchar', 510, -1, -1, 0, 0),
(N'Form', N'Type', N'tinyint', -2, -1, -1, 0, 0),
(N'Form', N'Folder', N'int', -2, -1, -1, 0, 0),
(N'FormCondition', N'Id', N'int', -2, -1, -1, 0, 0),
(N'FormCondition', N'Position', N'smallint', -2, -1, -1, 0, 0),
(N'FormCondition', N'Object', N'bit', -2, -1, -1, 0, 0),
(N'FormCondition', N'Name', N'nchar', 260, -1, -1, 0, 0),
(N'FormCondition', N'Folder', N'int', -2, -1, -1, 0, 0),
(N'FormCondition', N'Form', N'int', -2, -1, -1, 0, 0),
(N'FormProperty', N'Id', N'int', -2, -1, -1, 0, 0),
(N'FormProperty', N'RefType', N'tinyint', -2, -1, -1, 0, 0),
(N'FormProperty', N'Ref', N'int', -2, -1, -1, 0, 0),
(N'FormProperty', N'Name', N'nvarchar', 120, -1, -1, 0, 0),
(N'FormProperty', N'DataType', N'int', -2, -1, -1, 0, 0),
(N'FormProperty', N'Value', N'nvarchar', -1, -1, -1, 1, 0),
(N'ImportColMapping', N'id', N'int', -2, -1, -1, 0, 1),
(N'ImportColMapping', N'settings_id', N'int', -2, -1, -1, 0, 0),
(N'ImportColMapping', N'source', N'nvarchar', 160, -1, -1, 0, 0),
(N'ImportColMapping', N'dest', N'int', -2, -1, -1, 0, 0),
(N'ImportColMapping', N'flags', N'tinyint', -2, -1, -1, 0, 0),
(N'ImportColMapping', N'attachment_option', N'tinyint', -2, -1, -1, 0, 0),
(N'ImportColMappStps', N'id', N'int', -2, -1, -1, 0, 0),
(N'ImportColMappStps', N'col_mapping_id', N'int', -2, -1, -1, 0, 0),
(N'ImportColMappStps', N'userfield', N'int', -2, -1, -1, 0, 0),
(N'ImportFldDestFld', N'id', N'int', -2, -1, -1, 0, 0),
(N'ImportFldDestFld', N'fld_settings_id', N'int', -2, -1, -1, 0, 0),
(N'ImportFldDestFld', N'dest_folder', N'int', -2, -1, -1, 0, 0),
(N'ImportFldIdFields', N'id', N'int', -2, -1, -1, 0, 0),
(N'ImportFldIdFields', N'fld_settings_id', N'int', -2, -1, -1, 0, 0),
(N'ImportFldIdFields', N'ufd', N'int', -2, -1, -1, 0, 0),
(N'ImportFolderSettgs', N'id', N'int', -2, -1, -1, 0, 1),
(N'ImportFolderSettgs', N'parent', N'int', -2, -1, -1, 0, 0),
(N'ImportFolderSettgs', N'import_type', N'smallint', -2, -1, -1, 0, 0),
(N'ImportFolderSettgs', N'use_creation_rule', N'bit', -2, -1, -1, 0, 0),
(N'ImportFolderSettgs', N'cache_all_objects', N'bit', -2, -1, -1, 0, 0),
(N'ImportFolderSettgs', N'include_subfolders', N'bit', -2, -1, -1, 0, 0),
(N'ImportFolderSettgs', N'performance_flags', N'int', -2, -1, -1, 1, 0),
(N'ImportFolderSettgs', N'bulk_size', N'int', -2, -1, -1, 0, 0),
(N'ImportFolderSettgs', N'ignore_basefilter', N'bit', -2, -1, -1, 0, 0),
(N'ImportFolderSettgs', N'compatibility_flag', N'bit', -2, -1, -1, 0, 0),
(N'ImportFolderSettgs', N'id_fields_null', N'bit', -2, -1, -1, 0, 0),
(N'ImportFolderSettgs', N'field', N'int', -2, -1, -1, 0, 0),
(N'ImportFolderSettgs', N'setting_id', N'int', -2, -1, -1, 0, 0),
(N'ImportSettings', N'id', N'int', -2, -1, -1, 0, 1),
(N'ImportSettings', N'key', N'int', -2, -1, -1, 0, 0),
(N'ImportSettings', N'name', N'nvarchar', 160, -1, -1, 0, 0),
(N'ImportSettings', N'database_name', N'nvarchar', -1, -1, -1, 0, 0),
(N'ImportSettings', N'sql_statement', N'nvarchar', -1, -1, -1, 0, 0),
(N'ImportSettings', N'user_', N'int', -2, -1, -1, 0, 0),
(N'ImportSettings', N'data_source_type', N'smallint', -2, -1, -1, 0, 0),
(N'ImportSettings', N'log_errors', N'bit', -2, -1, -1, 0, 0),
(N'ImportSettings', N'logfile_prefix', N'nvarchar', 160, -1, -1, 1, 0),
(N'ImportSettings', N'logpath', N'nvarchar', 500, -1, -1, 1, 0),
(N'ImportSettings', N'use_sql', N'bit', -2, -1, -1, 0, 0),
(N'ImportSettings', N'flags', N'smallint', -2, -1, -1, 0, 0),
(N'ImportSettings', N'reflist_full', N'bit', -2, -1, -1, 0, 0),
(N'ImportSettings', N'remove_refs', N'bit', -2, -1, -1, 0, 0),
(N'ImportSettings', N'id_columns', N'nvarchar', -1, -1, -1, 1, 0),
(N'InfrastructureProperties', N'Id', N'int', -2, -1, -1, 0, 1),
(N'InfrastructureProperties', N'area', N'int', -2, -1, -1, 0, 0),
(N'InfrastructureProperties', N'type', N'smallint', -2, -1, -1, 0, 0),
(N'InfrastructureProperties', N'data', N'varbinary', -1, -1, -1, 0, 0),
(N'Notifications', N'Id', N'int', -2, -1, -1, 0, 1),
(N'Notifications', N'Created', N'smalldatetime', -2, -1, -1, 0, 0),
(N'Notifications', N'Sender_Id', N'bigint', -2, -1, -1, 0, 0),
(N'Notifications', N'Reciver_Id', N'bigint', -2, -1, -1, 0, 0),
(N'Notifications', N'IsReaded', N'bit', -2, -1, -1, 0, 0),
(N'Notifications', N'Readed_date', N'smalldatetime', -2, -1, -1, 1, 0),
(N'Notifications', N'Linked_object', N'bigint', -2, -1, -1, 1, 0),
(N'Notifications', N'Text', N'nvarchar', -1, -1, -1, 1, 0),
(N'ObjectTypes', N'Id', N'int', -2, -1, -1, 0, 0),
(N'ObjectTypes', N'Alias', N'nvarchar', 40, -1, -1, 1, 0),
(N'ObjectTypes', N'Name', N'nvarchar', 200, -1, -1, 0, 0),
(N'ObjectTypes', N'name_scheme', N'nvarchar', 200, -1, -1, 1, 0),
(N'ObjectTypes', N'inherit_ns', N'bit', -2, -1, -1, 1, 0),
(N'ObjectTypes', N'parent', N'int', -2, -1, -1, 1, 0),
(N'ObjectTypes', N'picture_open', N'int', -2, -1, -1, 1, 0),
(N'ObjectTypes', N'picture_close', N'int', -2, -1, -1, 1, 0),
(N'ObjectTypes', N'workflow_hist_fld', N'int', -2, -1, -1, 1, 0),
(N'Permissions', N'Id', N'int', -2, -1, -1, 0, 1),
(N'Permissions', N'ObjectId', N'int', -2, -1, -1, 0, 0),
(N'Permissions', N'RoleId', N'uniqueidentifier', -2, -1, -1, 0, 0),
(N'Permissions', N'Access', N'int', -2, -1, -1, 0, 0),
(N'Picture', N'id', N'int', -2, -1, -1, 0, 0),
(N'Picture', N'name', N'nvarchar', 80, -1, -1, 0, 0),
(N'Picture', N'data', N'varbinary', -1, -1, -1, 1, 0),
(N'Picture', N'is_icon', N'bit', -2, -1, -1, 0, 0),
(N'Privilege', N'Id', N'int', -2, -1, -1, 0, 0),
(N'Privilege', N'Level', N'tinyint', -2, -1, -1, 0, 0),
(N'Privilege', N'AppUser', N'int', -2, -1, -1, 0, 0),
(N'Privilege', N'FolderId', N'int', -2, -1, -1, 0, 0),
(N'Rule', N'Id', N'int', -2, -1, -1, 0, 1),
(N'Rule', N'RuleType', N'tinyint', -2, -1, -1, 0, 0),
(N'Rule', N'RefId', N'int', -2, -1, -1, 0, 0),
(N'Schedule', N'id', N'int', -2, -1, -1, 0, 0),
(N'Schedule', N'report', N'int', -2, -1, -1, 0, 0),
(N'Schedule', N'ufd', N'int', -2, -1, -1, 0, 0),
(N'Schedule', N'next_date', N'datetime2', -2, -1, 7, 1, 0),
(N'Schedule', N'start', N'datetime2', -2, -1, 7, 0, 0),
(N'Schedule', N'duration_num', N'int', -2, -1, -1, 1, 0),
(N'Schedule', N'duration_units', N'tinyint', -2, -1, -1, 1, 0),
(N'Schedule', N'leadtime_num', N'int', -2, -1, -1, 1, 0),
(N'Schedule', N'leadtime_units', N'tinyint', -2, -1, -1, 1, 0),
(N'Schedule', N'end_type', N'tinyint', -2, -1, -1, 0, 0),
(N'Schedule', N'num_occurrences', N'int', -2, -1, -1, 1, 0),
(N'Schedule', N'end_date', N'datetime2', -2, -1, 7, 1, 0),
(N'Schedule', N'pattern_type', N'tinyint', -2, -1, -1, 0, 0),
(N'Schedule', N'subtype', N'tinyint', -2, -1, -1, 1, 0),
(N'Schedule', N'repeat_num', N'smallint', -2, -1, -1, 1, 0),
(N'Schedule', N'weekdays', N'tinyint', -2, -1, -1, 1, 0),
(N'Schedule', N'day_num', N'tinyint', -2, -1, -1, 1, 0),
(N'Schedule', N'weekday_rep', N'tinyint', -2, -1, -1, 1, 0),
(N'Schedule', N'weekday_num', N'tinyint', -2, -1, -1, 1, 0),
(N'Schedule', N'month_num', N'tinyint', -2, -1, -1, 1, 0),
(N'Schedule', N'day_offset', N'smallint', -2, -1, -1, 1, 0),
(N'Schedule', N'enabled', N'bit', -2, -1, -1, 0, 0),
(N'Schedule', N'type', N'tinyint', -2, -1, -1, 0, 0),
(N'ScheduledTask', N'id', N'int', -2, -1, -1, 0, 1),
(N'ScheduledTask', N'name', N'nvarchar', 160, -1, -1, 0, 0),
(N'ScheduledTask', N'type', N'tinyint', -2, -1, -1, 0, 0),
(N'ScheduledTask', N'result_handling', N'tinyint', -2, -1, -1, 1, 0),
(N'ScheduledTask', N'file_format', N'tinyint', -2, -1, -1, 1, 0),
(N'ScheduledTask', N'file_name', N'nvarchar', 508, -1, -1, 1, 0),
(N'ScheduledTask', N'msg_template_id', N'int', -2, -1, -1, 1, 0),
(N'ScheduledTask', N'task_id', N'int', -2, -1, -1, 1, 0),
(N'ScheduledTask', N'import_id', N'int', -2, -1, -1, 1, 0),
(N'ScheduledTask', N'target_folder', N'int', -2, -1, -1, 1, 0),
(N'ScheduledTask', N'script_id', N'int', -2, -1, -1, 1, 0),
(N'ScheduledTask', N'script_execution', N'tinyint', -2, -1, -1, 1, 0),
(N'ScriptHistory', N'Id', N'int', -2, -1, -1, 0, 0),
(N'ScriptHistory', N'Script', N'nvarchar', -1, -1, -1, 1, 0),
(N'ScriptHistory', N'CreatedBy', N'int', -2, -1, -1, 0, 0),
(N'ScriptHistory', N'ModifiedBy', N'int', -2, -1, -1, 0, 0),
(N'ScriptHistory', N'PublishedBy', N'int', -2, -1, -1, 1, 0),
(N'ScriptHistory', N'Created', N'smalldatetime', -2, -1, -1, 0, 0),
(N'ScriptHistory', N'Modified', N'smalldatetime', -2, -1, -1, 0, 0),
(N'ScriptHistory', N'Published', N'smalldatetime', -2, -1, -1, 1, 0),
(N'ScriptHistory', N'IsPublished', N'bit', -2, -1, -1, 0, 0),
(N'StChUserFields', N'Id', N'int', -2, -1, -1, 0, 0),
(N'StChUserFields', N'Status_change', N'int', -2, -1, -1, 0, 0),
(N'StChUserFields', N'User_field', N'int', -2, -1, -1, 0, 0),
(N'SynchRefFields', N'id', N'int', -2, -1, -1, 0, 1),
(N'SynchRefFields', N'synch_option', N'tinyint', -2, -1, -1, 0, 0),
(N'SynchRefFields', N'field', N'int', -2, -1, -1, 0, 0),
(N'SynchRefFields', N'partner_field', N'int', -2, -1, -1, 0, 0),
(N'SysParamTable', N'Id', N'int', -2, -1, -1, 0, 0),
(N'SysParamTable', N'TableName', N'nvarchar', 200, -1, -1, 0, 0),
(N'SysParamTable', N'CachedInClient', N'bit', -2, -1, -1, 0, 0),
(N'UserFieldProp', N'Id', N'int', -2, -1, -1, 0, 1),
(N'UserFieldProp', N'UsefFieldDef', N'int', -2, -1, -1, 0, 0),
(N'UserFieldProp', N'Folder', N'int', -2, -1, -1, 0, 0),
(N'UserFieldProp', N'Flag', N'bit', -2, -1, -1, 0, 0),
(N'UserFieldProp', N'Type', N'tinyint', -2, -1, -1, 0, 0),
(N'UserFieldProp', N'UseScript', N'bit', -2, -1, -1, 0, 0),
(N'UserFieldProp', N'Script', N'int', -2, -1, -1, 0, 0),
(N'ViewLayoutTmp', N'Id', N'int', -2, -1, -1, 0, 1),
(N'ViewLayoutTmp', N'Layout', N'varbinary', -1, -1, -1, 0, 0),
(N'ViewLayoutTmp', N'User_', N'bigint', -2, -1, -1, 0, 0),
(N'ViewLayoutTmp', N'Folder', N'int', -2, -1, -1, 0, 0),
(N'WindowLayout', N'id', N'int', -2, -1, -1, 0, 1),
(N'WindowLayout', N'width', N'int', -2, -1, -1, 1, 0),
(N'WindowLayout', N'height', N'int', -2, -1, -1, 1, 0),
(N'WindowLayout', N'left', N'int', -2, -1, -1, 1, 0),
(N'WindowLayout', N'top', N'int', -2, -1, -1, 1, 0),
(N'WindowLayout', N'maximized', N'bit', -2, -1, -1, 1, 0),
(N'WindowLayout', N'panes_stream', N'varbinary', -1, -1, -1, 1, 0),
(N'WindowLayout', N'user_', N'int', -2, -1, -1, 0, 0),
(N'Actions', N'Id', N'int', -2, -1, -1, 0, 1),
(N'Actions', N'ActionType', N'tinyint', -2, -1, -1, 0, 0),
(N'Actions', N'Title', N'nvarchar', 400, -1, -1, 0, 0),
(N'Actions', N'Description', N'nvarchar', 2000, -1, -1, 1, 0),
(N'Actions', N'Script', N'int', -2, -1, -1, 1, 0),
(N'Actions', N'Folder', N'int', -2, -1, -1, 0, 0),
(N'Actions', N'Type', N'tinyint', -2, -1, -1, 0, 0),
(N'Actions', N'Condition', N'int', -2, -1, -1, 1, 0),
(N'Actions', N'ExecutionParams', N'tinyint', -2, -1, -1, 0, 0),
(N'Actions', N'Position', N'int', -2, -1, -1, 1, 0),
(N'FieldDefinition', N'Id', N'int', -2, -1, -1, 0, 1),
(N'FieldDefinition', N'Name', N'nvarchar', 100, -1, -1, 0, 0),
(N'FieldDefinition', N'Alias', N'nvarchar', 100, -1, -1, 0, 0),
(N'FieldDefinition', N'Type', N'int', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'WriteHistory', N'bit', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'Date_prop', N'int', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'quicksearch_field', N'int', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'min_size', N'int', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'max_size', N'int', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'indexDb', N'bit', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'restriction', N'bit', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'restrictionScript', N'bit', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'restrictionScriptId', N'int', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'restrictionErrMsg', N'nvarchar', 512, -1, -1, 1, 0),
(N'FieldDefinition', N'must_match', N'nvarchar', 200, -1, -1, 1, 0),
(N'FieldDefinition', N'syncronize_field', N'bit', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'ObjectType', N'int', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'ObjectTypeReference', N'int', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'allow_deletion', N'bit', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'cascade_delete_ops', N'bit', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'cascade_copy_ops', N'bit', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'modFlagRemove', N'smallint', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'modFlagRestore', N'smallint', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'modFlagSync', N'smallint', -2, -1, -1, 0, 0),
(N'FieldDefinition', N'allow_mod', N'bit', -2, -1, -1, 0, 0),
(N'Numbering', N'id', N'int', -2, -1, -1, 0, 1),
(N'Numbering', N'prefix', N'nvarchar', 40, -1, -1, 1, 0),
(N'Numbering', N'suffix', N'nvarchar', 40, -1, -1, 1, 0),
(N'Numbering', N'leading_zeroes', N'bit', -2, -1, -1, 0, 0),
(N'Numbering', N'field_width', N'int', -2, -1, -1, 1, 0),
(N'Numbering', N'minimum_value', N'nchar', 32, -1, -1, 0, 0),
(N'Numbering', N'share_numbers', N'bit', -2, -1, -1, 0, 0),
(N'Numbering', N'area', N'int', -2, -1, -1, 0, 0),
(N'Numbering', N'ufd', N'int', -2, -1, -1, 0, 0),
(N'ObjectReport', N'id', N'bigint', -2, -1, -1, 0, 0),
(N'ObjectReport', N'temporary', N'bit', -2, -1, -1, 0, 0),
(N'ObjectReport', N'created', N'smalldatetime', -2, -1, -1, 1, 0),
(N'ObjectReport', N'area', N'int', -2, -1, -1, 0, 0),
(N'ObjectReport', N'deleted_by_user', N'int', -2, -1, -1, 0, 0),
(N'RunTimeTableDef', N'id', N'int', -2, -1, -1, 0, 0),
(N'RunTimeTableDef', N'tabname', N'nvarchar', 34, -1, -1, 0, 0),
(N'RunTimeTableDef', N'deleted', N'tinyint', -2, -1, -1, 1, 0),
(N'SchemaHistory', N'Id', N'int', -2, -1, -1, 0, 1),
(N'SchemaHistory', N'Type', N'int', -2, -1, -1, 0, 0),
(N'SchemaHistory', N'Reference', N'int', -2, -1, -1, 0, 0),
(N'SchemaHistory', N'EventDate', N'smalldatetime', -2, -1, -1, 0, 0),
(N'SchemaHistory', N'User_Id', N'int', -2, -1, -1, 0, 0),
(N'SchemaHistory', N'Folder_Id', N'int', -2, -1, -1, 0, 0),
(N'SchemaHistory', N'Folder_Name', N'nchar', 400, -1, -1, 1, 0),
(N'SchemaHistory', N'Old_Name', N'nvarchar', -1, -1, -1, 1, 0),
(N'SchemaHistory', N'New_Name', N'nvarchar', -1, -1, -1, 1, 0),
(N'SchemaHistory', N'Action', N'tinyint', -2, -1, -1, 0, 0),
(N'SchemaHistory', N'Deleted_Reference', N'int', -2, -1, -1, 0, 0),
(N'SchemaHistory', N'Deleted_Area', N'int', -2, -1, -1, 0, 0),
(N'SchemaHistory', N'Version', N'nchar', 100, -1, -1, 0, 0),
(N'SchemaHistory', N'Ip_Address', N'nchar', 100, -1, -1, 1, 0),
(N'SchemaHistory', N'Username', N'nchar', 256, -1, -1, 1, 0),
(N'Scripts', N'Id', N'int', -2, -1, -1, 0, 1),
(N'Scripts', N'Folder', N'int', -2, -1, -1, 0, 0),
(N'Scripts', N'Type', N'tinyint', -2, -1, -1, 0, 0),
(N'Scripts', N'Name', N'nvarchar', 508, -1, -1, 1, 0),
(N'Scripts', N'Script', N'nvarchar', -1, -1, -1, 1, 0),
(N'Scripts', N'Ref', N'int', -2, -1, -1, 1, 0),
(N'Scripts', N'Num_params', N'tinyint', -2, -1, -1, 1, 0),
(N'Scripts', N'DetermFldsValid', N'bit', -2, -1, -1, 0, 0),
(N'SummaryDefinition', N'Id', N'int', -2, -1, -1, 0, 1),
(N'SummaryDefinition', N'Name', N'nvarchar', 160, -1, -1, 0, 0),
(N'SummaryDefinition', N'Type', N'tinyint', -2, -1, -1, 0, 0),
(N'SummaryDefinition', N'RefField', N'int', -2, -1, -1, 1, 0),
(N'SummaryDefinition', N'ScriptId', N'int', -2, -1, -1, 1, 0),
(N'SummaryDefinition', N'ModifObjFlags', N'int', -2, -1, -1, 1, 0),
(N'SummaryDefinition', N'RecalcAfterRemove', N'bit', -2, -1, -1, 1, 0),
(N'SummaryDefinition', N'StoreZero', N'bit', -2, -1, -1, 1, 0),
(N'SummaryDefinition', N'Folder', N'int', -2, -1, -1, 1, 0),
(N'SysParam', N'Id', N'int', -2, -1, -1, 0, 0),
(N'SysParam', N'ParamName', N'nvarchar', 200, -1, -1, 0, 0),
(N'SysParam', N'TableId', N'int', -2, -1, -1, 0, 0),
(N'SysParam', N'ValStr', N'nvarchar', 1000, -1, -1, 1, 0),
(N'DefaultValues', N'id', N'int', -2, -1, -1, 0, 1),
(N'DefaultValues', N'type', N'tinyint', -2, -1, -1, 0, 0),
(N'DefaultValues', N'val_bigint', N'bigint', -2, -1, -1, 1, 0),
(N'DefaultValues', N'val_str', N'nvarchar', -1, -1, -1, 1, 0),
(N'DefaultValues', N'ufd', N'int', -2, -1, -1, 0, 0),
(N'DefaultValues', N'folder', N'int', -2, -1, -1, 0, 0),
(N'ListProperties', N'Id', N'int', -2, -1, -1, 0, 1),
(N'ListProperties', N'Code', N'nvarchar', 100, -1, -1, 0, 0),
(N'ListProperties', N'Title', N'nvarchar', 512, -1, -1, 0, 0),
(N'ListProperties', N'Description', N'nvarchar', 512, -1, -1, 1, 0),
(N'ListProperties', N'Position', N'int', -2, -1, -1, 1, 0),
(N'ListProperties', N'ObjectType', N'int', -2, -1, -1, 0, 0),
(N'ListProperties', N'FieldId', N'int', -2, -1, -1, 0, 0),
(N'RunTimeFieldDef', N'id', N'int', -2, -1, -1, 0, 0),
(N'RunTimeFieldDef', N'part_of_unique_idx', N'bit', -2, -1, -1, 0, 0),
(N'RunTimeFieldDef', N'field_pos', N'smallint', -2, -1, -1, 0, 0),
(N'RunTimeFieldDef', N'field_size', N'smallint', -2, -1, -1, 0, 0),
(N'RunTimeFieldDef', N'fieldname', N'nvarchar', 40, -1, -1, 0, 0),
(N'RunTimeFieldDef', N'data_type', N'int', -2, -1, -1, 0, 0),
(N'RunTimeFieldDef', N'has_index', N'bit', -2, -1, -1, 0, 0),
(N'RunTimeFieldDef', N'tab_id', N'int', -2, -1, -1, 0, 0),
(N'Status', N'Id', N'int', -2, -1, -1, 0, 1),
(N'Status', N'Title', N'nvarchar', 100, -1, -1, 0, 0),
(N'Status', N'Initial', N'bit', -2, -1, -1, 0, 0),
(N'Status', N'Alias', N'nvarchar', 100, -1, -1, 0, 0),
(N'Status', N'ObjectType', N'int', -2, -1, -1, 1, 0),
(N'Status', N'FieldId', N'int', -2, -1, -1, 0, 0),
(N'StatusChange', N'Id', N'int', -2, -1, -1, 0, 1),
(N'StatusChange', N'Old', N'int', -2, -1, -1, 0, 0),
(N'StatusChange', N'New', N'int', -2, -1, -1, 0, 0),
(N'StatusChange', N'ObjectType', N'int', -2, -1, -1, 1, 0),
(N'StatusChange', N'FieldId', N'int', -2, -1, -1, 0, 0),
(N'History', N'Id', N'int', -2, -1, -1, 0, 1),
(N'History', N'ChangeDate', N'smalldatetime', -2, -1, -1, 0, 0),
(N'History', N'Attribute', N'tinyint', -2, -1, -1, 0, 0),
(N'History', N'UserField', N'int', -2, -1, -1, 1, 0),
(N'History', N'OldValue', N'nvarchar', 512, -1, -1, 1, 0),
(N'History', N'NewValue', N'nvarchar', 512, -1, -1, 1, 0),
(N'History', N'State', N'int', -2, -1, -1, 0, 0),
(N'History', N'Format', N'tinyint', -2, -1, -1, 0, 0),
(N'History', N'ObjectId', N'bigint', -2, -1, -1, 0, 0),
(N'History', N'ModifiedBy', N'int', -2, -1, -1, 0, 0),
(N'SummaryAddFields', N'Id', N'int', -2, -1, -1, 0, 1),
(N'SummaryAddFields', N'SummaryDef', N'int', -2, -1, -1, 0, 0),
(N'SummaryAddFields', N'UserFieldId', N'int', -2, -1, -1, 0, 0),
(N'SummaryFieldSteps', N'Id', N'int', -2, -1, -1, 0, 1),
(N'SummaryFieldSteps', N'SummaryDefId', N'int', -2, -1, -1, 0, 0),
(N'SummaryFieldSteps', N'UserFieldDef', N'int', -2, -1, -1, 0, 0),
(N'SummaryResultFields', N'Id', N'int', -2, -1, -1, 0, 1),
(N'SummaryResultFields', N'SummaryDefId', N'int', -2, -1, -1, 0, 0),
(N'SummaryResultFields', N'UserFieldDef', N'int', -2, -1, -1, 0, 0),
(N'SummaryAddFieldsStps', N'Id', N'int', -2, -1, -1, 0, 1),
(N'SummaryAddFieldsStps', N'UserFieldDef', N'int', -2, -1, -1, 0, 0),
(N'SummaryAddFieldsStps', N'AddFieldId', N'int', -2, -1, -1, 0, 0);
DECLARE @problem nvarchar(2048);
SELECT TOP (1) @problem = N'Legacy schema mismatch: dbo.' + e.TableName + N'.' + e.ColumnName + N'. Expected the documented DBML schema; no application tables have been changed.'
FROM @expected e
JOIN sys.tables t ON t.name = e.TableName AND t.schema_id = SCHEMA_ID(N'dbo')
LEFT JOIN sys.columns c ON c.object_id = t.object_id AND c.name = e.ColumnName
WHERE c.column_id IS NULL OR TYPE_NAME(c.system_type_id) <> e.TypeName
   OR (e.Length <> -2 AND c.max_length <> e.Length)
   OR (e.Precision <> -1 AND c.precision <> e.Precision)
   OR (e.Scale <> -1 AND c.scale <> e.Scale)
   OR c.is_nullable <> e.Nullable OR c.is_identity <> e.[Identity];
IF @problem IS NOT NULL THROW 51000, @problem, 1;
DECLARE @keys TABLE ([TableName] sysname, [ColumnName] sysname, [Ordinal] int);
INSERT INTO @keys VALUES
(N'AppearRule', N'Id', 1),
(N'AppearView', N'Id', 1),
(N'AppFolderFields', N'Id', 1),
(N'AppFolders', N'Id', 1),
(N'AppUsers', N'Id', 1),
(N'AppUsers_UserGroups', N'Id', 1),
(N'Condition', N'Id', 1),
(N'ConditionParams', N'Id', 1),
(N'ConditionStps', N'Id', 1),
(N'ConditionValueFlds', N'Id', 1),
(N'DeletionLog', N'Id', 1),
(N'Form', N'Id', 1),
(N'FormCondition', N'Id', 1),
(N'FormProperty', N'Id', 1),
(N'ImportColMapping', N'id', 1),
(N'ImportColMappStps', N'id', 1),
(N'ImportFldDestFld', N'id', 1),
(N'ImportFldIdFields', N'id', 1),
(N'ImportFolderSettgs', N'id', 1),
(N'ImportSettings', N'id', 1),
(N'InfrastructureProperties', N'Id', 1),
(N'Notifications', N'Id', 1),
(N'ObjectTypes', N'Id', 1),
(N'Permissions', N'Id', 1),
(N'Picture', N'id', 1),
(N'Privilege', N'Id', 1),
(N'Rule', N'Id', 1),
(N'Schedule', N'id', 1),
(N'ScheduledTask', N'id', 1),
(N'ScriptHistory', N'Id', 1),
(N'StChUserFields', N'Id', 1),
(N'SynchRefFields', N'id', 1),
(N'SysParamTable', N'Id', 1),
(N'UserFieldProp', N'Id', 1),
(N'ViewLayoutTmp', N'Id', 1),
(N'WindowLayout', N'id', 1),
(N'Actions', N'Id', 1),
(N'FieldDefinition', N'Id', 1),
(N'Numbering', N'id', 1),
(N'ObjectReport', N'id', 1),
(N'RunTimeTableDef', N'id', 1),
(N'SchemaHistory', N'Id', 1),
(N'Scripts', N'Id', 1),
(N'SummaryDefinition', N'Id', 1),
(N'SysParam', N'Id', 1),
(N'DefaultValues', N'id', 1),
(N'ListProperties', N'Id', 1),
(N'RunTimeFieldDef', N'id', 1),
(N'Status', N'Id', 1),
(N'StatusChange', N'Id', 1),
(N'History', N'Id', 1),
(N'SummaryAddFields', N'Id', 1),
(N'SummaryFieldSteps', N'Id', 1),
(N'SummaryResultFields', N'Id', 1),
(N'SummaryAddFieldsStps', N'Id', 1);
SELECT TOP (1) @problem = N'Legacy primary key mismatch: dbo.' + e.TableName + N'. No application tables have been changed.'
FROM @keys e
JOIN sys.tables t ON t.name = e.TableName AND t.schema_id = SCHEMA_ID(N'dbo')
WHERE NOT EXISTS (
    SELECT 1 FROM sys.indexes i
    JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
    JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
    WHERE i.object_id = t.object_id AND i.is_primary_key = 1 AND c.name = e.ColumnName AND ic.key_ordinal = e.Ordinal)
OR (SELECT COUNT(*) FROM sys.indexes i JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
    WHERE i.object_id = t.object_id AND i.is_primary_key = 1 AND ic.key_ordinal > 0)
   <> (SELECT COUNT(*) FROM @keys k WHERE k.TableName = e.TableName);
IF @problem IS NOT NULL THROW 51000, @problem, 1;
GO
IF OBJECT_ID(N'dbo.AppearRule', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[AppearRule] (
    [Id] int NOT NULL,
    [ViewId] int NOT NULL,
    [always] bit NOT NULL,
    [Position] tinyint NOT NULL,
    [ForeColor] int NULL,
    [BackColor] int NULL,
    [Picture] int NULL,
    [FontName] nvarchar(254) NULL,
    [FontWeight] tinyint NULL,
    [Italic] tinyint NULL,
    [TextDecoration] tinyint NULL,
    CONSTRAINT [PK_AppearRule] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.AppearView', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[AppearView] (
    [Id] int NOT NULL IDENTITY,
    [User] bigint NOT NULL,
    [ObjectType] int NOT NULL,
    CONSTRAINT [PK_AppearView] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.AppFolderFields', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[AppFolderFields] (
    [Id] int NOT NULL IDENTITY,
    [UserField_Id] int NOT NULL,
    [AppField_id] int NOT NULL,
    [AppFolder] int NOT NULL,
    CONSTRAINT [PK_AppFolderFields] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.AppFolders', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[AppFolders] (
    [Id] int NOT NULL IDENTITY,
    [Folder_Id] int NOT NULL,
    [AppFolder_Id] int NOT NULL,
    CONSTRAINT [PK_AppFolders] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.AppUsers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[AppUsers] (
    [Id] int NOT NULL,
    [LoginName] nvarchar(254) NULL,
    [DisplayName] nvarchar(254) NOT NULL,
    [Department] nvarchar(254) NULL,
    [Phone] nvarchar(254) NULL,
    [Superuser] bit NOT NULL,
    [Password] nchar(254) NULL,
    [EmailAddress] nvarchar(254) NULL,
    [IsGroup] bit NOT NULL,
    [GroupMail] tinyint NOT NULL,
    [IsActive] bit NOT NULL,
    [LoginMode] tinyint NOT NULL,
    [DomainName] nvarchar(254) NULL,
    [Object_Id] bigint NULL,
    [Modified] datetime2 NULL,
    [FirstName] nvarchar(254) NULL,
    [LastName] nvarchar(254) NULL,
    [IsLocked] bit NOT NULL,
    [Property] nvarchar(max) NULL,
    [Calendar] int NOT NULL,
    [Pwd_enc_type] tinyint NOT NULL,
    CONSTRAINT [PK_AppUsers] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.AppUsers_UserGroups', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[AppUsers_UserGroups] (
    [Id] int NOT NULL IDENTITY,
    [User_Id] int NOT NULL,
    [User_Group] int NOT NULL,
    CONSTRAINT [PK_AppUsers_UserGroups] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.Condition', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Condition] (
    [Id] int NOT NULL,
    [Rule] int NOT NULL,
    [Operator] tinyint NOT NULL,
    [Property] tinyint NOT NULL,
    [KeyProperty] int NOT NULL,
    [Comparison] tinyint NOT NULL,
    [ParamName] nchar(40) NULL,
    [MatchAll] bit NULL,
    [PropertyFlag] tinyint NULL,
    [ParamPos] smallint NULL,
    [Parent] int NOT NULL,
    [AskUser] bit NULL,
    [ParamSharedName] nchar(40) NULL,
    CONSTRAINT [PK_Condition] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.ConditionParams', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[ConditionParams] (
    [Id] int NOT NULL IDENTITY,
    [Value] tinyint NOT NULL,
    [LongValue] bigint NOT NULL,
    [StrValue] nchar(120) NULL,
    [DoubleValue] float NOT NULL,
    [LongValueHigh] int NOT NULL,
    [ObjectType] tinyint NOT NULL,
    [Object] int NOT NULL,
    [Condition] int NOT NULL,
    CONSTRAINT [PK_ConditionParams] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.ConditionStps', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[ConditionStps] (
    [Id] int NOT NULL IDENTITY,
    [Condition] int NOT NULL,
    [UserField] int NOT NULL,
    CONSTRAINT [PK_ConditionStps] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.ConditionValueFlds', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[ConditionValueFlds] (
    [Id] int NOT NULL IDENTITY,
    [CondParams] int NOT NULL,
    [Field] int NOT NULL,
    CONSTRAINT [PK_ConditionValueFlds] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.DeletionLog', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[DeletionLog] (
    [Id] int NOT NULL IDENTITY,
    [ObjectId] bigint NOT NULL,
    [FolderId] bigint NOT NULL,
    [ObjectName] nvarchar(255) NOT NULL,
    [DeletedTime] smalldatetime NOT NULL,
    [DeletedBy] nvarchar(500) NOT NULL,
    CONSTRAINT [PK_DeletionLog] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.Form', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Form] (
    [Id] int NOT NULL,
    [Name] nvarchar(255) NOT NULL,
    [Type] tinyint NOT NULL,
    [Folder] int NOT NULL,
    CONSTRAINT [PK_Form] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.FormCondition', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[FormCondition] (
    [Id] int NOT NULL,
    [Position] smallint NOT NULL,
    [Object] bit NOT NULL,
    [Name] nchar(130) NOT NULL,
    [Folder] int NOT NULL,
    [Form] int NOT NULL,
    CONSTRAINT [PK_FormCondition] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.FormProperty', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[FormProperty] (
    [Id] int NOT NULL,
    [RefType] tinyint NOT NULL,
    [Ref] int NOT NULL,
    [Name] nvarchar(60) NOT NULL,
    [DataType] int NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_FormProperty] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.ImportColMapping', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[ImportColMapping] (
    [id] int NOT NULL IDENTITY,
    [settings_id] int NOT NULL,
    [source] nvarchar(80) NOT NULL,
    [dest] int NOT NULL,
    [flags] tinyint NOT NULL,
    [attachment_option] tinyint NOT NULL,
    CONSTRAINT [PK_ImportColMapping] PRIMARY KEY ([id])
);

END;
GO
IF OBJECT_ID(N'dbo.ImportColMappStps', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[ImportColMappStps] (
    [id] int NOT NULL,
    [col_mapping_id] int NOT NULL,
    [userfield] int NOT NULL,
    CONSTRAINT [PK_ImportColMappStps] PRIMARY KEY ([id])
);

END;
GO
IF OBJECT_ID(N'dbo.ImportFldDestFld', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[ImportFldDestFld] (
    [id] int NOT NULL,
    [fld_settings_id] int NOT NULL,
    [dest_folder] int NOT NULL,
    CONSTRAINT [PK_ImportFldDestFld] PRIMARY KEY ([id])
);

END;
GO
IF OBJECT_ID(N'dbo.ImportFldIdFields', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[ImportFldIdFields] (
    [id] int NOT NULL,
    [fld_settings_id] int NOT NULL,
    [ufd] int NOT NULL,
    CONSTRAINT [PK_ImportFldIdFields] PRIMARY KEY ([id])
);

END;
GO
IF OBJECT_ID(N'dbo.ImportFolderSettgs', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[ImportFolderSettgs] (
    [id] int NOT NULL IDENTITY,
    [parent] int NOT NULL,
    [import_type] smallint NOT NULL,
    [use_creation_rule] bit NOT NULL,
    [cache_all_objects] bit NOT NULL,
    [include_subfolders] bit NOT NULL,
    [performance_flags] int NULL,
    [bulk_size] int NOT NULL,
    [ignore_basefilter] bit NOT NULL,
    [compatibility_flag] bit NOT NULL,
    [id_fields_null] bit NOT NULL,
    [field] int NOT NULL,
    [setting_id] int NOT NULL,
    CONSTRAINT [PK_ImportFolderSettgs] PRIMARY KEY ([id])
);

END;
GO
IF OBJECT_ID(N'dbo.ImportSettings', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[ImportSettings] (
    [id] int NOT NULL IDENTITY,
    [key] int NOT NULL,
    [name] nvarchar(80) NOT NULL,
    [database_name] nvarchar(max) NOT NULL,
    [sql_statement] nvarchar(max) NOT NULL,
    [user_] int NOT NULL,
    [data_source_type] smallint NOT NULL,
    [log_errors] bit NOT NULL,
    [logfile_prefix] nvarchar(80) NULL,
    [logpath] nvarchar(250) NULL,
    [use_sql] bit NOT NULL,
    [flags] smallint NOT NULL,
    [reflist_full] bit NOT NULL,
    [remove_refs] bit NOT NULL,
    [id_columns] nvarchar(max) NULL,
    CONSTRAINT [PK_ImportSettings] PRIMARY KEY ([id])
);

END;
GO
IF OBJECT_ID(N'dbo.InfrastructureProperties', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[InfrastructureProperties] (
    [Id] int NOT NULL IDENTITY,
    [area] int NOT NULL,
    [type] smallint NOT NULL,
    [data] varbinary(max) NOT NULL,
    CONSTRAINT [PK_InfrastructureProperties] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.Notifications', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Notifications] (
    [Id] int NOT NULL IDENTITY,
    [Created] smalldatetime NOT NULL,
    [Sender_Id] bigint NOT NULL,
    [Reciver_Id] bigint NOT NULL,
    [IsReaded] bit NOT NULL,
    [Readed_date] smalldatetime NULL,
    [Linked_object] bigint NULL,
    [Text] nvarchar(max) NULL,
    CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.ObjectTypes', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[ObjectTypes] (
    [Id] int NOT NULL,
    [Alias] nvarchar(20) NULL,
    [Name] nvarchar(100) NOT NULL,
    [name_scheme] nvarchar(100) NULL,
    [inherit_ns] bit NULL,
    [parent] int NULL,
    [picture_open] int NULL,
    [picture_close] int NULL,
    [workflow_hist_fld] int NULL,
    CONSTRAINT [PK_ObjectTypes] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.Permissions', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Permissions] (
    [Id] int NOT NULL IDENTITY,
    [ObjectId] int NOT NULL,
    [RoleId] uniqueidentifier NOT NULL,
    [Access] int NOT NULL,
    CONSTRAINT [PK_Permissions] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.Picture', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Picture] (
    [id] int NOT NULL,
    [name] nvarchar(40) NOT NULL,
    [data] varbinary(max) NULL,
    [is_icon] bit NOT NULL,
    CONSTRAINT [PK_Picture] PRIMARY KEY ([id])
);

END;
GO
IF OBJECT_ID(N'dbo.Privilege', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Privilege] (
    [Id] int NOT NULL,
    [Level] tinyint NOT NULL,
    [AppUser] int NOT NULL,
    [FolderId] int NOT NULL,
    CONSTRAINT [PK_Privilege] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.Rule', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Rule] (
    [Id] int NOT NULL IDENTITY,
    [RuleType] tinyint NOT NULL,
    [RefId] int NOT NULL,
    CONSTRAINT [PK_Rule] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.Schedule', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Schedule] (
    [id] int NOT NULL,
    [report] int NOT NULL,
    [ufd] int NOT NULL,
    [next_date] datetime2 NULL,
    [start] datetime2 NOT NULL,
    [duration_num] int NULL,
    [duration_units] tinyint NULL,
    [leadtime_num] int NULL,
    [leadtime_units] tinyint NULL,
    [end_type] tinyint NOT NULL,
    [num_occurrences] int NULL,
    [end_date] datetime2 NULL,
    [pattern_type] tinyint NOT NULL,
    [subtype] tinyint NULL,
    [repeat_num] smallint NULL,
    [weekdays] tinyint NULL,
    [day_num] tinyint NULL,
    [weekday_rep] tinyint NULL,
    [weekday_num] tinyint NULL,
    [month_num] tinyint NULL,
    [day_offset] smallint NULL,
    [enabled] bit NOT NULL,
    [type] tinyint NOT NULL,
    CONSTRAINT [PK_Schedule] PRIMARY KEY ([id])
);

END;
GO
IF OBJECT_ID(N'dbo.ScheduledTask', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[ScheduledTask] (
    [id] int NOT NULL IDENTITY,
    [name] nvarchar(80) NOT NULL,
    [type] tinyint NOT NULL,
    [result_handling] tinyint NULL,
    [file_format] tinyint NULL,
    [file_name] nvarchar(254) NULL,
    [msg_template_id] int NULL,
    [task_id] int NULL,
    [import_id] int NULL,
    [target_folder] int NULL,
    [script_id] int NULL,
    [script_execution] tinyint NULL,
    CONSTRAINT [PK_ScheduledTask] PRIMARY KEY ([id])
);

END;
GO
IF OBJECT_ID(N'dbo.ScriptHistory', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[ScriptHistory] (
    [Id] int NOT NULL,
    [Script] nvarchar(max) NULL,
    [CreatedBy] int NOT NULL,
    [ModifiedBy] int NOT NULL,
    [PublishedBy] int NULL,
    [Created] smalldatetime NOT NULL,
    [Modified] smalldatetime NOT NULL,
    [Published] smalldatetime NULL,
    [IsPublished] bit NOT NULL,
    CONSTRAINT [PK_ScriptHistory] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.StChUserFields', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[StChUserFields] (
    [Id] int NOT NULL,
    [Status_change] int NOT NULL,
    [User_field] int NOT NULL,
    CONSTRAINT [PK_StChUserFields] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.SynchRefFields', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[SynchRefFields] (
    [id] int NOT NULL IDENTITY,
    [synch_option] tinyint NOT NULL,
    [field] int NOT NULL,
    [partner_field] int NOT NULL,
    CONSTRAINT [PK_SynchRefFields] PRIMARY KEY ([id])
);

END;
GO
IF OBJECT_ID(N'dbo.SysParamTable', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[SysParamTable] (
    [Id] int NOT NULL,
    [TableName] nvarchar(100) NOT NULL,
    [CachedInClient] bit NOT NULL,
    CONSTRAINT [PK_SysParamTable] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.UserFieldProp', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[UserFieldProp] (
    [Id] int NOT NULL IDENTITY,
    [UsefFieldDef] int NOT NULL,
    [Folder] int NOT NULL,
    [Flag] bit NOT NULL,
    [Type] tinyint NOT NULL,
    [UseScript] bit NOT NULL,
    [Script] int NOT NULL,
    CONSTRAINT [PK_UserFieldProp] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.ViewLayoutTmp', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[ViewLayoutTmp] (
    [Id] int NOT NULL IDENTITY,
    [Layout] varbinary(max) NOT NULL,
    [User_] bigint NOT NULL,
    [Folder] int NOT NULL,
    CONSTRAINT [PK_ViewLayoutTmp] PRIMARY KEY ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.WindowLayout', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[WindowLayout] (
    [id] int NOT NULL IDENTITY,
    [width] int NULL,
    [height] int NULL,
    [left] int NULL,
    [top] int NULL,
    [maximized] bit NULL,
    [panes_stream] varbinary(max) NULL,
    [user_] int NOT NULL,
    CONSTRAINT [PK_WindowLayout] PRIMARY KEY ([id])
);

END;
GO
IF OBJECT_ID(N'dbo.Actions', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Actions] (
    [Id] int NOT NULL IDENTITY,
    [ActionType] tinyint NOT NULL,
    [Title] nvarchar(200) NOT NULL,
    [Description] nvarchar(1000) NULL,
    [Script] int NULL,
    [Folder] int NOT NULL,
    [Type] tinyint NOT NULL,
    [Condition] int NULL,
    [ExecutionParams] tinyint NOT NULL,
    [Position] int NULL,
    CONSTRAINT [PK_Actions] PRIMARY KEY ([Id]),
    CONSTRAINT [ObjectType_Actions] FOREIGN KEY ([Folder]) REFERENCES [dbo].[ObjectTypes] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.FieldDefinition', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[FieldDefinition] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(50) NOT NULL,
    [Alias] nvarchar(50) NOT NULL,
    [Type] int NOT NULL,
    [WriteHistory] bit NOT NULL,
    [Date_prop] int NOT NULL,
    [quicksearch_field] int NOT NULL,
    [min_size] int NOT NULL,
    [max_size] int NOT NULL,
    [indexDb] bit NOT NULL,
    [restriction] bit NOT NULL,
    [restrictionScript] bit NOT NULL,
    [restrictionScriptId] int NOT NULL,
    [restrictionErrMsg] nvarchar(256) NULL,
    [must_match] nvarchar(100) NULL,
    [syncronize_field] bit NOT NULL,
    [ObjectType] int NOT NULL,
    [ObjectTypeReference] int NOT NULL,
    [allow_deletion] bit NOT NULL,
    [cascade_delete_ops] bit NOT NULL,
    [cascade_copy_ops] bit NOT NULL,
    [modFlagRemove] smallint NOT NULL,
    [modFlagRestore] smallint NOT NULL,
    [modFlagSync] smallint NOT NULL,
    [allow_mod] bit NOT NULL,
    CONSTRAINT [PK_FieldDefinition] PRIMARY KEY ([Id]),
    CONSTRAINT [ObjectType_FieldDefinition] FOREIGN KEY ([ObjectType]) REFERENCES [dbo].[ObjectTypes] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.Numbering', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Numbering] (
    [id] int NOT NULL IDENTITY,
    [prefix] nvarchar(20) NULL,
    [suffix] nvarchar(20) NULL,
    [leading_zeroes] bit NOT NULL,
    [field_width] int NULL,
    [minimum_value] nchar(16) NOT NULL,
    [share_numbers] bit NOT NULL,
    [area] int NOT NULL,
    [ufd] int NOT NULL,
    CONSTRAINT [PK_Numbering] PRIMARY KEY ([id]),
    CONSTRAINT [ObjectType_Numbering] FOREIGN KEY ([area]) REFERENCES [dbo].[ObjectTypes] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.ObjectReport', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[ObjectReport] (
    [id] bigint NOT NULL,
    [temporary] bit NOT NULL,
    [created] smalldatetime NULL,
    [area] int NOT NULL,
    [deleted_by_user] int NOT NULL,
    CONSTRAINT [PK_ObjectReport] PRIMARY KEY ([id]),
    CONSTRAINT [ObjectType_ObjectReport] FOREIGN KEY ([area]) REFERENCES [dbo].[ObjectTypes] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.RunTimeTableDef', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[RunTimeTableDef] (
    [id] int NOT NULL,
    [tabname] nvarchar(17) NOT NULL,
    [deleted] tinyint NULL,
    CONSTRAINT [PK_RunTimeTableDef] PRIMARY KEY ([id]),
    CONSTRAINT [ObjectType_RunTimeTableDef] FOREIGN KEY ([id]) REFERENCES [dbo].[ObjectTypes] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.SchemaHistory', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[SchemaHistory] (
    [Id] int NOT NULL IDENTITY,
    [Type] int NOT NULL,
    [Reference] int NOT NULL,
    [EventDate] smalldatetime NOT NULL,
    [User_Id] int NOT NULL,
    [Folder_Id] int NOT NULL,
    [Folder_Name] nchar(200) NULL,
    [Old_Name] nvarchar(max) NULL,
    [New_Name] nvarchar(max) NULL,
    [Action] tinyint NOT NULL,
    [Deleted_Reference] int NOT NULL,
    [Deleted_Area] int NOT NULL,
    [Version] nchar(50) NOT NULL,
    [Ip_Address] nchar(50) NULL,
    [Username] nchar(128) NULL,
    CONSTRAINT [PK_SchemaHistory] PRIMARY KEY ([Id]),
    CONSTRAINT [ObjectType_SchemaHistory] FOREIGN KEY ([Folder_Id]) REFERENCES [dbo].[ObjectTypes] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.Scripts', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Scripts] (
    [Id] int NOT NULL IDENTITY,
    [Folder] int NOT NULL,
    [Type] tinyint NOT NULL,
    [Name] nvarchar(254) NULL,
    [Script] nvarchar(max) NULL,
    [Ref] int NULL,
    [Num_params] tinyint NULL,
    [DetermFldsValid] bit NOT NULL,
    CONSTRAINT [PK_Scripts] PRIMARY KEY ([Id]),
    CONSTRAINT [ObjectType_Script] FOREIGN KEY ([Folder]) REFERENCES [dbo].[ObjectTypes] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.SummaryDefinition', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[SummaryDefinition] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(80) NOT NULL,
    [Type] tinyint NOT NULL,
    [RefField] int NULL,
    [ScriptId] int NULL,
    [ModifObjFlags] int NULL,
    [RecalcAfterRemove] bit NULL,
    [StoreZero] bit NULL,
    [Folder] int NULL,
    CONSTRAINT [PK_SummaryDefinition] PRIMARY KEY ([Id]),
    CONSTRAINT [ObjectType_SummaryDefinition] FOREIGN KEY ([Folder]) REFERENCES [dbo].[ObjectTypes] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.SysParam', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[SysParam] (
    [Id] int NOT NULL,
    [ParamName] nvarchar(100) NOT NULL,
    [TableId] int NOT NULL,
    [ValStr] nvarchar(500) NULL,
    CONSTRAINT [PK_SysParam] PRIMARY KEY ([Id]),
    CONSTRAINT [SysParamTable_SysParam] FOREIGN KEY ([TableId]) REFERENCES [dbo].[SysParamTable] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.DefaultValues', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[DefaultValues] (
    [id] int NOT NULL IDENTITY,
    [type] tinyint NOT NULL,
    [val_bigint] bigint NULL,
    [val_str] nvarchar(max) NULL,
    [ufd] int NOT NULL,
    [folder] int NOT NULL,
    CONSTRAINT [PK_DefaultValues] PRIMARY KEY ([id]),
    CONSTRAINT [FieldDefinition_DefaultValue] FOREIGN KEY ([ufd]) REFERENCES [dbo].[FieldDefinition] ([Id]),
    CONSTRAINT [ObjectType_DefaultValue] FOREIGN KEY ([folder]) REFERENCES [dbo].[ObjectTypes] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.ListProperties', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[ListProperties] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(50) NOT NULL,
    [Title] nvarchar(256) NOT NULL,
    [Description] nvarchar(256) NULL,
    [Position] int NULL,
    [ObjectType] int NOT NULL,
    [FieldId] int NOT NULL,
    CONSTRAINT [PK_ListProperties] PRIMARY KEY ([Id]),
    CONSTRAINT [FieldDefinition_ListProperty] FOREIGN KEY ([FieldId]) REFERENCES [dbo].[FieldDefinition] ([Id]),
    CONSTRAINT [ObjectType_ListProperty] FOREIGN KEY ([ObjectType]) REFERENCES [dbo].[ObjectTypes] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.RunTimeFieldDef', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[RunTimeFieldDef] (
    [id] int NOT NULL,
    [part_of_unique_idx] bit NOT NULL,
    [field_pos] smallint NOT NULL,
    [field_size] smallint NOT NULL,
    [fieldname] nvarchar(20) NOT NULL,
    [data_type] int NOT NULL,
    [has_index] bit NOT NULL,
    [tab_id] int NOT NULL,
    CONSTRAINT [PK_RunTimeFieldDef] PRIMARY KEY ([id]),
    CONSTRAINT [FieldDefinition_RunTimeFieldDef] FOREIGN KEY ([id]) REFERENCES [dbo].[FieldDefinition] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.Status', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Status] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(50) NOT NULL,
    [Initial] bit NOT NULL,
    [Alias] nvarchar(50) NOT NULL,
    [ObjectType] int NULL,
    [FieldId] int NOT NULL,
    CONSTRAINT [PK_Status] PRIMARY KEY ([Id]),
    CONSTRAINT [FieldDefinition_Status] FOREIGN KEY ([FieldId]) REFERENCES [dbo].[FieldDefinition] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.StatusChange', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[StatusChange] (
    [Id] int NOT NULL IDENTITY,
    [Old] int NOT NULL,
    [New] int NOT NULL,
    [ObjectType] int NULL,
    [FieldId] int NOT NULL,
    CONSTRAINT [PK_StatusChange] PRIMARY KEY ([Id]),
    CONSTRAINT [FieldDefinition_StatusChange] FOREIGN KEY ([FieldId]) REFERENCES [dbo].[FieldDefinition] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.History', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[History] (
    [Id] int NOT NULL IDENTITY,
    [ChangeDate] smalldatetime NOT NULL,
    [Attribute] tinyint NOT NULL,
    [UserField] int NULL,
    [OldValue] nvarchar(256) NULL,
    [NewValue] nvarchar(256) NULL,
    [State] int NOT NULL,
    [Format] tinyint NOT NULL,
    [ObjectId] bigint NOT NULL,
    [ModifiedBy] int NOT NULL,
    CONSTRAINT [PK_History] PRIMARY KEY ([Id]),
    CONSTRAINT [ObjectReport_History] FOREIGN KEY ([ObjectId]) REFERENCES [dbo].[ObjectReport] ([id])
);

END;
GO
IF OBJECT_ID(N'dbo.SummaryAddFields', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[SummaryAddFields] (
    [Id] int NOT NULL IDENTITY,
    [SummaryDef] int NOT NULL,
    [UserFieldId] int NOT NULL,
    CONSTRAINT [PK_SummaryAddFields] PRIMARY KEY ([Id]),
    CONSTRAINT [SummaryDefinition_SummaryAddFields] FOREIGN KEY ([SummaryDef]) REFERENCES [dbo].[SummaryDefinition] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.SummaryFieldSteps', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[SummaryFieldSteps] (
    [Id] int NOT NULL IDENTITY,
    [SummaryDefId] int NOT NULL,
    [UserFieldDef] int NOT NULL,
    CONSTRAINT [PK_SummaryFieldSteps] PRIMARY KEY ([Id]),
    CONSTRAINT [SummaryDefinition_SummaryFieldSteps] FOREIGN KEY ([SummaryDefId]) REFERENCES [dbo].[SummaryDefinition] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.SummaryResultFields', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[SummaryResultFields] (
    [Id] int NOT NULL IDENTITY,
    [SummaryDefId] int NOT NULL,
    [UserFieldDef] int NOT NULL,
    CONSTRAINT [PK_SummaryResultFields] PRIMARY KEY ([Id]),
    CONSTRAINT [SummaryDefinition_SummaryResultFields] FOREIGN KEY ([SummaryDefId]) REFERENCES [dbo].[SummaryDefinition] ([Id])
);

END;
GO
IF OBJECT_ID(N'dbo.SummaryAddFieldsStps', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[SummaryAddFieldsStps] (
    [Id] int NOT NULL IDENTITY,
    [UserFieldDef] int NOT NULL,
    [AddFieldId] int NOT NULL,
    CONSTRAINT [PK_SummaryAddFieldsStps] PRIMARY KEY ([Id]),
    CONSTRAINT [SummaryAddFields_SummaryAddFieldsStps] FOREIGN KEY ([AddFieldId]) REFERENCES [dbo].[SummaryAddFields] ([Id])
);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Actions') AND name = N'IX_Actions_Folder')
BEGIN
CREATE INDEX [IX_Actions_Folder] ON [dbo].[Actions] ([Folder]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.DefaultValues') AND name = N'IX_DefaultValues_folder')
BEGIN
CREATE INDEX [IX_DefaultValues_folder] ON [dbo].[DefaultValues] ([folder]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.DefaultValues') AND name = N'IX_DefaultValues_ufd')
BEGIN
CREATE INDEX [IX_DefaultValues_ufd] ON [dbo].[DefaultValues] ([ufd]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.FieldDefinition') AND name = N'IX_FieldDefinition_ObjectType')
BEGIN
CREATE INDEX [IX_FieldDefinition_ObjectType] ON [dbo].[FieldDefinition] ([ObjectType]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.History') AND name = N'IX_History_ObjectId')
BEGIN
CREATE INDEX [IX_History_ObjectId] ON [dbo].[History] ([ObjectId]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.ListProperties') AND name = N'IX_ListProperties_FieldId')
BEGIN
CREATE INDEX [IX_ListProperties_FieldId] ON [dbo].[ListProperties] ([FieldId]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.ListProperties') AND name = N'IX_ListProperties_ObjectType')
BEGIN
CREATE INDEX [IX_ListProperties_ObjectType] ON [dbo].[ListProperties] ([ObjectType]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Numbering') AND name = N'IX_Numbering_area')
BEGIN
CREATE INDEX [IX_Numbering_area] ON [dbo].[Numbering] ([area]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.ObjectReport') AND name = N'IX_ObjectReport_area')
BEGIN
CREATE INDEX [IX_ObjectReport_area] ON [dbo].[ObjectReport] ([area]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.SchemaHistory') AND name = N'IX_SchemaHistory_Folder_Id')
BEGIN
CREATE INDEX [IX_SchemaHistory_Folder_Id] ON [dbo].[SchemaHistory] ([Folder_Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Scripts') AND name = N'IX_Scripts_Folder')
BEGIN
CREATE INDEX [IX_Scripts_Folder] ON [dbo].[Scripts] ([Folder]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Status') AND name = N'IX_Status_FieldId')
BEGIN
CREATE INDEX [IX_Status_FieldId] ON [dbo].[Status] ([FieldId]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.StatusChange') AND name = N'IX_StatusChange_FieldId')
BEGIN
CREATE INDEX [IX_StatusChange_FieldId] ON [dbo].[StatusChange] ([FieldId]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.SummaryAddFields') AND name = N'IX_SummaryAddFields_SummaryDef')
BEGIN
CREATE INDEX [IX_SummaryAddFields_SummaryDef] ON [dbo].[SummaryAddFields] ([SummaryDef]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.SummaryAddFieldsStps') AND name = N'IX_SummaryAddFieldsStps_AddFieldId')
BEGIN
CREATE INDEX [IX_SummaryAddFieldsStps_AddFieldId] ON [dbo].[SummaryAddFieldsStps] ([AddFieldId]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.SummaryDefinition') AND name = N'IX_SummaryDefinition_Folder')
BEGIN
CREATE INDEX [IX_SummaryDefinition_Folder] ON [dbo].[SummaryDefinition] ([Folder]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.SummaryFieldSteps') AND name = N'IX_SummaryFieldSteps_SummaryDefId')
BEGIN
CREATE INDEX [IX_SummaryFieldSteps_SummaryDefId] ON [dbo].[SummaryFieldSteps] ([SummaryDefId]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.SummaryResultFields') AND name = N'IX_SummaryResultFields_SummaryDefId')
BEGIN
CREATE INDEX [IX_SummaryResultFields_SummaryDefId] ON [dbo].[SummaryResultFields] ([SummaryDefId]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.SysParam') AND name = N'IX_SysParam_TableId')
BEGIN
CREATE INDEX [IX_SysParam_TableId] ON [dbo].[SysParam] ([TableId]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.Actions') AND name = N'ObjectType_Actions')
BEGIN
ALTER TABLE [dbo].[Actions] ADD CONSTRAINT [ObjectType_Actions] FOREIGN KEY ([Folder]) REFERENCES [dbo].[ObjectTypes] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.FieldDefinition') AND name = N'ObjectType_FieldDefinition')
BEGIN
ALTER TABLE [dbo].[FieldDefinition] ADD CONSTRAINT [ObjectType_FieldDefinition] FOREIGN KEY ([ObjectType]) REFERENCES [dbo].[ObjectTypes] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.Numbering') AND name = N'ObjectType_Numbering')
BEGIN
ALTER TABLE [dbo].[Numbering] ADD CONSTRAINT [ObjectType_Numbering] FOREIGN KEY ([area]) REFERENCES [dbo].[ObjectTypes] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.ObjectReport') AND name = N'ObjectType_ObjectReport')
BEGIN
ALTER TABLE [dbo].[ObjectReport] ADD CONSTRAINT [ObjectType_ObjectReport] FOREIGN KEY ([area]) REFERENCES [dbo].[ObjectTypes] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.RunTimeTableDef') AND name = N'ObjectType_RunTimeTableDef')
BEGIN
ALTER TABLE [dbo].[RunTimeTableDef] ADD CONSTRAINT [ObjectType_RunTimeTableDef] FOREIGN KEY ([id]) REFERENCES [dbo].[ObjectTypes] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.SchemaHistory') AND name = N'ObjectType_SchemaHistory')
BEGIN
ALTER TABLE [dbo].[SchemaHistory] ADD CONSTRAINT [ObjectType_SchemaHistory] FOREIGN KEY ([Folder_Id]) REFERENCES [dbo].[ObjectTypes] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.Scripts') AND name = N'ObjectType_Script')
BEGIN
ALTER TABLE [dbo].[Scripts] ADD CONSTRAINT [ObjectType_Script] FOREIGN KEY ([Folder]) REFERENCES [dbo].[ObjectTypes] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.SummaryDefinition') AND name = N'ObjectType_SummaryDefinition')
BEGIN
ALTER TABLE [dbo].[SummaryDefinition] ADD CONSTRAINT [ObjectType_SummaryDefinition] FOREIGN KEY ([Folder]) REFERENCES [dbo].[ObjectTypes] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.SysParam') AND name = N'SysParamTable_SysParam')
BEGIN
ALTER TABLE [dbo].[SysParam] ADD CONSTRAINT [SysParamTable_SysParam] FOREIGN KEY ([TableId]) REFERENCES [dbo].[SysParamTable] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.DefaultValues') AND name = N'FieldDefinition_DefaultValue')
BEGIN
ALTER TABLE [dbo].[DefaultValues] ADD CONSTRAINT [FieldDefinition_DefaultValue] FOREIGN KEY ([ufd]) REFERENCES [dbo].[FieldDefinition] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.DefaultValues') AND name = N'ObjectType_DefaultValue')
BEGIN
ALTER TABLE [dbo].[DefaultValues] ADD CONSTRAINT [ObjectType_DefaultValue] FOREIGN KEY ([folder]) REFERENCES [dbo].[ObjectTypes] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.ListProperties') AND name = N'FieldDefinition_ListProperty')
BEGIN
ALTER TABLE [dbo].[ListProperties] ADD CONSTRAINT [FieldDefinition_ListProperty] FOREIGN KEY ([FieldId]) REFERENCES [dbo].[FieldDefinition] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.ListProperties') AND name = N'ObjectType_ListProperty')
BEGIN
ALTER TABLE [dbo].[ListProperties] ADD CONSTRAINT [ObjectType_ListProperty] FOREIGN KEY ([ObjectType]) REFERENCES [dbo].[ObjectTypes] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.RunTimeFieldDef') AND name = N'FieldDefinition_RunTimeFieldDef')
BEGIN
ALTER TABLE [dbo].[RunTimeFieldDef] ADD CONSTRAINT [FieldDefinition_RunTimeFieldDef] FOREIGN KEY ([id]) REFERENCES [dbo].[FieldDefinition] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.Status') AND name = N'FieldDefinition_Status')
BEGIN
ALTER TABLE [dbo].[Status] ADD CONSTRAINT [FieldDefinition_Status] FOREIGN KEY ([FieldId]) REFERENCES [dbo].[FieldDefinition] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.StatusChange') AND name = N'FieldDefinition_StatusChange')
BEGIN
ALTER TABLE [dbo].[StatusChange] ADD CONSTRAINT [FieldDefinition_StatusChange] FOREIGN KEY ([FieldId]) REFERENCES [dbo].[FieldDefinition] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.History') AND name = N'ObjectReport_History')
BEGIN
ALTER TABLE [dbo].[History] ADD CONSTRAINT [ObjectReport_History] FOREIGN KEY ([ObjectId]) REFERENCES [dbo].[ObjectReport] ([id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.SummaryAddFields') AND name = N'SummaryDefinition_SummaryAddFields')
BEGIN
ALTER TABLE [dbo].[SummaryAddFields] ADD CONSTRAINT [SummaryDefinition_SummaryAddFields] FOREIGN KEY ([SummaryDef]) REFERENCES [dbo].[SummaryDefinition] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.SummaryFieldSteps') AND name = N'SummaryDefinition_SummaryFieldSteps')
BEGIN
ALTER TABLE [dbo].[SummaryFieldSteps] ADD CONSTRAINT [SummaryDefinition_SummaryFieldSteps] FOREIGN KEY ([SummaryDefId]) REFERENCES [dbo].[SummaryDefinition] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.SummaryResultFields') AND name = N'SummaryDefinition_SummaryResultFields')
BEGIN
ALTER TABLE [dbo].[SummaryResultFields] ADD CONSTRAINT [SummaryDefinition_SummaryResultFields] FOREIGN KEY ([SummaryDefId]) REFERENCES [dbo].[SummaryDefinition] ([Id]);

END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.SummaryAddFieldsStps') AND name = N'SummaryAddFields_SummaryAddFieldsStps')
BEGIN
ALTER TABLE [dbo].[SummaryAddFieldsStps] ADD CONSTRAINT [SummaryAddFields_SummaryAddFieldsStps] FOREIGN KEY ([AddFieldId]) REFERENCES [dbo].[SummaryAddFields] ([Id]);

END;
GO
