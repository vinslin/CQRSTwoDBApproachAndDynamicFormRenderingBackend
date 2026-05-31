using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Data.Entities;

public partial class FormFieldSubmission
{
    [Key]
    public long SubmissionId { get; set; }

    public Guid FormGuid { get; set; }

    [StringLength(200)]
    public string FormField { get; set; } = null!;

    public string? UserAns { get; set; }

    public DateTime CreatedAt { get; set; }

    [ForeignKey("FormGuid")]
    [InverseProperty("FormFieldSubmissions")]
    public virtual FormInstance Form { get; set; } = null!;
}
