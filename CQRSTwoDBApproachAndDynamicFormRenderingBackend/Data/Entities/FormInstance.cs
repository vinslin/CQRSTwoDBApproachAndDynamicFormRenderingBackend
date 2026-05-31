using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Data.Entities;

[Index("FormGuid", Name = "UQ_FormInstances_FormGuid", IsUnique = true)]
public partial class FormInstance
{
    [Key]
    public long FormNo { get; set; }

    public Guid UserGuid { get; set; }

    public Guid FormGuid { get; set; }

    public int FormId { get; set; }

    public DateTime CreatedAt { get; set; }

    [ForeignKey("FormId")]
    [InverseProperty("FormInstances")]
    public virtual FormsTable Form { get; set; } = null!;

    [InverseProperty("Form")]
    public virtual ICollection<FormFieldSubmission> FormFieldSubmissions { get; set; } = new List<FormFieldSubmission>();
}
