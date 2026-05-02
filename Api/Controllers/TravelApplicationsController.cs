using Application.Dtos;
using Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/travel-applications")]
    [ApiController]
    public class TravelApplicationsController : ControllerBase
    {
        private readonly TravelApplicationService travelApplicationService;
        private readonly ApprovalService approvalService;
        public TravelApplicationsController(TravelApplicationService travelApplicationService, ApprovalService approvalService)
        {
            this.travelApplicationService = travelApplicationService;
            this.approvalService = approvalService;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateTravelApplicationRequest request)
        {
            try
            {
                var id = await travelApplicationService.CreateAsync(request);
                return CreatedAtAction(nameof(Create), new { id }, new { id });
            } catch (Exception ex) {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("{id:guid}/submit-for-approval")]
        public async Task<IActionResult> SubmitForApproval(Guid id)
        {
            try
            {
                var supervisorId = Guid.Parse("11111111-1111-1111-1111-111111111111");
                var hodId = Guid.Parse("22222222-2222-2222-2222-222222222222");
                var hrId = Guid.Parse("33333333-3333-3333-3333-333333333333");
                var financeId = Guid.Parse("44444444-4444-4444-4444-444444444444");

                await approvalService.StartTravelApproval(id, supervisorId, hodId, hrId, financeId);
                return Ok("Travel application submitted for approval.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("{id:guid}/approve")]
        public async Task<IActionResult> Approve(Guid id, ApprovalDecisionRequest request)
        {
            try
            {
                await approvalService.ApproveTravelAsync(id, request.ApproverId, request.Remarks);
                return Ok("Travel application stage approved.");
            }
            catch (Exception ex) {
                return BadRequest(ex.Message);
            }
            
        }
        [HttpPost("{id:guid}/reject")]
        public async Task<IActionResult> Reject(Guid id, ApprovalDecisionRequest request)
        {
            try
            {
                await approvalService.RejectTravelAsync(id, request.ApproverId, request.Remarks);
                return Ok("Travel application rejected.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("{id:guid}/cancel")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            try
            {
                await approvalService.CancelTravelAsync(id);
                return Ok("Travel application canceled.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
