using Grpc.Core;
using servicerpc;

namespace server.service;

public class MemberSrv:Member.MemberBase
{
    public override async Task<GetUserInfoResponse> GetUserInfo(GetUserInfoRequest request, ServerCallContext context)
    {
        return await Task.Run(() => new GetUserInfoResponse()
        {
            Message =  "Hello " + request.Name
        });
    }
}