using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Data;
using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Dto;
using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Forms.Queries;
using Dapper;
using MediatR;

namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Submissions.QueryHandlers
{
    public class SubmittedFormsQueryHandler : IRequestHandler<SubmittedFormsQuery, List<SubmittedForms>>
    {
        private readonly DynamicFormsReadDapperContext _dbContext;

        public SubmittedFormsQueryHandler(DynamicFormsReadDapperContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<SubmittedForms>> Handle(SubmittedFormsQuery request, CancellationToken cancellationToken)
        {
            using var connection = _dbContext.CreateReadConnection();

            var sql = @"SELECT FormGuid,
                            MAX(CreatedAt) AS CreatedAt
                            FROM FormFieldSubmissions
                            GROUP BY FormGuid;";

            var result = await connection.QueryAsync<SubmittedForms>(sql);

            return result.ToList();
        }
    }
}

