using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Data;
using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Dto;
using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Forms.Queries;
using Dapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Submissions.QueryHandlers
{
    public class GetFormsQueryHandler : IRequestHandler<GetFormsQuery, List<FormDto>>
    {
        private readonly DynamicFormsReadDapperContext _context;

        public GetFormsQueryHandler(DynamicFormsReadDapperContext context)
        {
            _context = context;
        }

        public async Task<List<FormDto>> Handle( GetFormsQuery request, CancellationToken cancellationToken)
        {

            using var connection = _context.CreateReadConnection();

            var sql = @"
            SELECT
                FormId,
                FormName,
                FormType
            FROM FormsTable
            WHERE IsDeleted = 0";

            var result = await connection.QueryAsync<FormDto>(sql);

            return result.ToList();
       }
    }
}
