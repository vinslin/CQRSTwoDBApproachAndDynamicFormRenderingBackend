using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Data.Entities;

[Table("FormsTable")]
public partial class FormsTable
{
    [Key]
    public int FormId { get; set; }

    [StringLength(200)]
    public string FormName { get; set; } = null!;

    public string FormSchema { get; set; } = null!;

    [StringLength(50)]
    public string? FormType { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }

    [InverseProperty("Form")]
    public virtual ICollection<FormInstance> FormInstances { get; set; } = new List<FormInstance>();
}
