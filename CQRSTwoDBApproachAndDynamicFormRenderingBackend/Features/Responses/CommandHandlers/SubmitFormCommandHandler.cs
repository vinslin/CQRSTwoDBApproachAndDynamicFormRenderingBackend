using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Data;
using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Data.Entities;
using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Forms.Commands;
using MediatR;

namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Responses.CommandHandlers
{
    public class SubmitFormCommandHandler : IRequestHandler<SubmitFormCommand, bool>
    {
        private readonly DynamicFormsDbContext _context;

        public SubmitFormCommandHandler(
            DynamicFormsDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(SubmitFormCommand request,CancellationToken cancellationToken)
        {
            var submissions =
                request.Answers.Select(x =>
                    new FormFieldSubmission
                    {
                        FormGuid = request.FormGuid,
                        FormField = x.FieldId,
                        UserAns = x.Answer
                    });

            await _context.FormFieldSubmissions
                .AddRangeAsync(submissions);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
