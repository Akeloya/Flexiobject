namespace FlexiObject.Core.Enumes
{
    public enum FlexiFieldTypes : byte
    {
        // Values are persisted in the legacy FieldDefinition and RunTimeFieldDef tables.
        Int = 0,
        ShortInt = 9,
        Bigint = 8,
        Decimal = 2,
        Boolean = 7,
        String = 1,
        Text = 13,
        Date = 3,
        Currency = 10,
        TextIdentifier = 11,
        DropDownList = 4,
        Object = 5,
        ObjectList = 12,
        Workflow = 6
    }
}
