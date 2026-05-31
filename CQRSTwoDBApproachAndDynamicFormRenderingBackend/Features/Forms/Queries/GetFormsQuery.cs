using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Dto;
using MediatR;
using System.Collections.Generic;

namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Forms.Queries
{
    // Ensure this class implements IRequest<List<FormDto>>
    public class GetFormsQuery : IRequest<List<FormDto>>
    {
    }
}
