using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Dto;
using MediatR;

namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Forms.Commands
{
    public record SubmitFormCommand(Guid FormGuid,List<FormAnswerDto> Answers) : IRequest<bool>;
}
