using Microsoft.AspNetCore.Mvc;
using TrainingPlan.Services;
namespace TrainingPlan.Controllers
{
    [ApiController]
    [Route("api/membership-renewal")]
    public class MembershipRenewalController : ControllerBase
    {
        private readonly MembershipLookupService _membershipLookupService;

        public MembershipRenewalController(MembershipLookupService membershipLookupService)
        {
            _membershipLookupService = membershipLookupService;
        }

        [HttpGet("{memberId:int}")]
        public async Task<IActionResult> GetRenewalStatus(int memberId)
        {
            if (memberId <= 0)
            {
                ModelState.AddModelError(nameof(memberId), "Member ID must be greater than zero.");

                return ValidationProblem(ModelState);
            }
            var status = await _membershipLookupService.GetRenewalStatusAsync(memberId);

            return Ok(new { MemberId = memberId, Status = status });
        }
    }
}
