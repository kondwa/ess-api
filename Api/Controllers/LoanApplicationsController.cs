using Application.Dtos;
using Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/loan-applications")]
    [ApiController]
    public class LoanApplicationsController : ControllerBase
    {
        private readonly LoanApplicationService loanApplicationService;
        private readonly ApprovalService approvalService;
        public LoanApplicationsController(LoanApplicationService loanApplicationService, ApprovalService approvalService)
        {
            this.loanApplicationService = loanApplicationService;
            this.approvalService = approvalService;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateLoanApplicationRequest request)
        {
            try
            {
                Guid id = await loanApplicationService.CreateAsync(request);
                return CreatedAtAction(nameof(Create), new { id }, new { id });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("{id:guid}/submit-for-approval")]
        public async Task<IActionResult> SubmitForApproval(Guid id)
        {
            try
            {
                var supervisorId = Guid.Parse("11111111-1111-1111-1111-111111111111");
                var hrId = Guid.Parse("33333333-3333-3333-3333-333333333333");
                var financeId = Guid.Parse("44444444-4444-4444-4444-444444444444");
                var directorId = Guid.Parse("55555555-5555-5555-5555-555555555555");
                
                await approvalService.StartLoanApproval(id, supervisorId, hrId, financeId, directorId);
                
                return Ok("Loan application submitted for approval.");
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
                await approvalService.ApproveLoanAsync(id, request.ApproverId, request.Remarks);
                return Ok("Loan application stage approved.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("{id:guid}/reject")]
        public async Task<IActionResult> Reject(Guid id, ApprovalDecisionRequest request)
        {
            try
            {
                await approvalService.RejectLoanAsync(id, request.ApproverId, request.Remarks);
                return Ok("Loan application rejected.");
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
                await approvalService.CancelLoanAsync(id);
                return Ok("Loan application canceled.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }   
        }
    }
}
