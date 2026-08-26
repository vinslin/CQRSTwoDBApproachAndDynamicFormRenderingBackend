namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Dto
{
    public class SubmittedFormDetailDto
    {
        public Guid FormGuid { get; set; }

        public string FormSchema { get; set; }

        public List<FormAnswerDto> Answers { get; set; }
    }
}
