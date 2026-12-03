namespace FlexiObject.DbProvider
{
    public interface IAppDbContextFactory
    {
        AppDbContext Create();
    }
}
