using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Forms.Commands;
using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Features.Forms.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FormsController : ControllerBase
    {

        private readonly IMediator _mediator;
        public FormsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetForms()
        {
            var result = await _mediator.Send(
                new GetFormsQuery());

            return Ok(result);
        }

        [HttpGet("getsubmitted")]
        public async Task<IActionResult> GetSubmittedForms()
        {
            var result = await _mediator.Send(new SubmittedFormsQuery());

            return Ok(result);
        }

        [HttpGet("submitted")]
        public async Task<IActionResult> SubmittedForms(Guid formGuid)
        {
            var result = await _mediator.Send(new GetSubmittedFormQuery(formGuid));

            return Ok(result);
        }

        [HttpGet("{formId}")]
        public async Task<IActionResult> OpenForm( int formId)
        {
            var result = await _mediator.Send(
                new OpenFormCommand(formId));

            return Ok(result);
        }

        [HttpPost("submit")]
        public async Task<IActionResult> Submit(SubmitFormCommand command)
        {
            await _mediator.Send(command);

            return Ok();
        }


    }
}
