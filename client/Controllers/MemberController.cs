using Microsoft.AspNetCore.Mvc;
using servicerpc; // proto 產生的 namespace
namespace client.Controllers;

[ApiController]
[Route("[controller]")]
public class MemberController : ControllerBase
{

    private readonly Member.MemberClient _memberClient;

    public MemberController(Member.MemberClient memberClient)
    {
        _memberClient = memberClient;
    }

    [HttpGet("user-info")] 
    public async Task<IActionResult> GetUserInfo([FromQuery] string name, CancellationToken ct)
    {
        var reply = await _memberClient.GetUserInfoAsync(new GetUserInfoRequest { Name = name }, cancellationToken: ct);
        return Ok(new { reply.Message });
    }
}