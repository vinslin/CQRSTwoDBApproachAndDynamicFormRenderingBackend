using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Dto;
using MediatR;

namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Forms.Queries
{
    public class GetSubmittedFormQuery(Guid FormGuid) : IRequest<SubmittedFormDetailDto>
    {
        public object FormGuid { get; internal set; }
    }
}
