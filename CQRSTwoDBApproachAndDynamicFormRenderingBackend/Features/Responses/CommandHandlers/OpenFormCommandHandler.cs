using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Data;
using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Data.Entities;
using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Dto;
using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Forms.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Responses.CommandHandlers
{
    public class OpenFormCommandHandler: IRequestHandler<OpenFormCommand, OpenFormResponseDto>
    {
        private readonly DynamicFormsDbContext _context;

        public OpenFormCommandHandler(
            DynamicFormsDbContext context)
        {
            _context = context;
        }

        public async Task<OpenFormResponseDto> Handle(
            OpenFormCommand request,
            CancellationToken cancellationToken)
        {
            var form = await _context.FormsTables
                .FirstOrDefaultAsync(x =>
                    x.FormId == request.FormId);

            if (form == null)
                throw new Exception("Form not found");

            var userGuid = Guid.NewGuid();
            var formGuid = Guid.NewGuid();

            var instance = new FormInstance
            {
                UserGuid = userGuid,
                FormGuid = formGuid,
                FormId = form.FormId
            };

            _context.FormInstances.Add(instance);

            await _context.SaveChangesAsync();

            return new OpenFormResponseDto
            {
                UserGuid = userGuid,
                FormGuid = formGuid,
                FormSchema = form.FormSchema
            };
        }
    }
}
