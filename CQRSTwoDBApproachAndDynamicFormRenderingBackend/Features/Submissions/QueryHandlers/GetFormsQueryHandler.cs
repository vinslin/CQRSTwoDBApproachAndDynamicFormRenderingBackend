using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Data;
using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Dto;
using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Forms.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Submissions.QueryHandlers
{
    public class GetFormsQueryHandler : IRequestHandler<GetFormsQuery, List<FormDto>>
    {
        private readonly DynamicFormsDbContext _context;

        public GetFormsQueryHandler(DynamicFormsDbContext context)
        {
            _context = context;
        }

        public async Task<List<FormDto>> Handle( GetFormsQuery request, CancellationToken cancellationToken)
        {
            return await _context.FormsTables
                .Where(x => !x.IsDeleted)
                .Select(x => new FormDto
                {
                    FormId = x.FormId,
                    FormName = x.FormName,
                    FormType = x.FormType
                })
                .ToListAsync();
        }
    }
}
