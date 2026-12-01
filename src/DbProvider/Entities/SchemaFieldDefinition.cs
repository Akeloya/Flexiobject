using System.ComponentModel.DataAnnotations.Schema;

namespace FlexiObject.DbProvider.Entities
{
    [Table("SchemeFieldsDef")]
    public partial class SchemaFieldDefinition
    {
        public int Id { get; set; }
        public short FieldPosition { get; set; }
        public short FieldSize { get; set; }
        public string FieldName { get; set; }
        public int DataType { get; set; }
        public bool HasIndex { get; set; }
        public int SchemaDefId { get; set; }
        public virtual SchemeTableDefinition SchemeDef { get; set; }
    }
}
