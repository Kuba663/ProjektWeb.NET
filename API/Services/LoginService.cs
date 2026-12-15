using API.DB;
using Grpc.Core;

namespace API.Services.Login
{
    public class LoginService : UserID.UserIDBase
    {
        public override Task<LogInResponse> LogIn(LogInRequest request, ServerCallContext context)
        {
            return ValueTask.FromResult(new LogInResponse { Code = LogInResponseCode.LoginFailureWrongCredentials, Jwt = null }).AsTask();
        }

        public override Task<RegistrationResponse> Register(RegistrationRequest request, ServerCallContext context)
        {
            return base.Register(request, context);
        }

        public override Task<VerifyEmailResponse> VerifyEMail(VerifyEMailRequest request, ServerCallContext context)
        {
            return base.VerifyEMail(request, context);
        }
    }
}
