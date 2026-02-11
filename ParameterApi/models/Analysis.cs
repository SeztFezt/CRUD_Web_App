using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("m_ca_analyses")]
public class Analysis
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("code")]
    public string Code { get; set; }

    [Column("description")]
    public string Description { get; set; }

    [Column("parameter_id")]
    public long? ParameterId { get; set; }

    [Column("method_id")]
    public long? MethodId { get; set; }

    [Column("sample_type_id")]
    public long? SampleTypeId { get; set; }

    [Column("lead_time")]
    public int? LeadTime { get; set; }
}
