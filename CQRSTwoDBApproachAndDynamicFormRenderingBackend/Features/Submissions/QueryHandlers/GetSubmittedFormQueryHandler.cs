using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Data;
using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Dto;
using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Forms.Queries;
using Dapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Submissions.QueryHandlers
{
    public class GetSubmittedFormQueryHandler : IRequestHandler<GetSubmittedFormQuery, SubmittedFormDetailDto>
    {
        private readonly DynamicFormsReadDapperContext _dbContext;

        public GetSubmittedFormQueryHandler(DynamicFormsReadDapperContext context)
        {
            _dbContext = context;
        }

        public async Task<SubmittedFormDetailDto> Handle(GetSubmittedFormQuery request, CancellationToken cancellationToken)
        {
            using var connection =
                _dbContext.CreateReadConnection();

            var schemaSql = @"
        SELECT
            ft.FormSchema,
            fi.FormGuid
        FROM FormInstances fi
        INNER JOIN FormsTable ft
            ON fi.FormId = ft.FormId
        WHERE fi.FormGuid = @FormGuid";

            var schemaResult =
                await connection.QueryFirstOrDefaultAsync<
                    SubmittedFormDetailDto>(
                    schemaSql,
                    new
                    {
                        request.FormGuid
                    });

            if (schemaResult == null)
                return null;

            var answerSql = @"
        SELECT
            FormField AS FieldId,
            UserAns AS Answer
        FROM FormFieldSubmissions
        WHERE FormGuid = @FormGuid";

            var answers =
                (await connection.QueryAsync<FormAnswerDto>(
                    answerSql,
                    new
                    {
                        request.FormGuid
                    }))
                .ToList();

            schemaResult.Answers = answers;

            return schemaResult;
        }
    }
}
