namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Dto
{
    public class OpenFormResponseDto
    {
        public Guid UserGuid { get; set; }

        public Guid FormGuid { get; set; }

        public string FormSchema { get; set; }
    }
}
