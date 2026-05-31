using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Dto;
using MediatR;
using Microsoft.SqlServer.Server;

namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Forms.Commands
{
    public class OpenFormCommand : IRequest<OpenFormResponseDto>
    {
        public int FormId { get; }

        public OpenFormCommand(int formId)
        {
            FormId = formId;
        }
    }
}
