namespace FlexiObject.Core.Enumes
{
    /// <summary>
    /// Application folder properties
    /// </summary>
    public enum FlexiApplicationFoldersProperties : int
    {
        #region User Accounts
        UserLoginName = 1,
        UserDisplayName = 2,
        UserIsAdministrator = 7,
        UserPassword = 8,
        UserEmailAddress = 9,
        UserLocked = 10,
        UserActive = 11,
        UserAuthentication = 13,
        UserWindowsDomainName = 14,
        UserCalendar = 15,
        UserDescription = 16,
        UserLastLogin = 17,
        UserPhone = 6,
        UserDepartment = 5,
        #endregion

        #region User Groups
        GroupName = 100,
        GroupEmailBehavior = 101,
        GroupEmailAddress = 102,
        GroupContainedUsers = 103,
        GroupContainedGroups = 104
        #endregion
    }
}
