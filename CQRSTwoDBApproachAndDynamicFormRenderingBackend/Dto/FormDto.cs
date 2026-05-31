using Microsoft.Identity.Client;
using System.Runtime.Serialization.Formatters;

namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Dto
{
    public class FormDto
    {
        public int FormId { get; set; }
        public string FormName { get; set; }
        public string? FormType { get; set; }
    }
}
