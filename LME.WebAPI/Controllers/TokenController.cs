using IdentityModel;
using LME.Business.Services;
using LME.Core.DataTransferObjects;
using LME.Core.Entities;
using LME.WebAPI.Infrastructure.Services;
using LME.WebAPI.Utils;
using LME.WebAPI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading.Tasks;

namespace LME.WebAPI.Controllers
{
    public class TokenController : BaseController
    {
        private readonly IUserService _userSvc;
        private readonly IRoleService _roleSvc;
        private readonly IEmployeeService _employeeService;
        private readonly ITokenService _tokenSvc;
        private readonly IDriverService _driverService;

        public TokenController(IUserService usersvc,
            ITokenService tokenSvc, IRoleService rolesvc, IEmployeeService employeeService, IDriverService driverService)
        {
            _userSvc = usersvc;
            _tokenSvc = tokenSvc;
            _roleSvc = rolesvc;
            _employeeService = employeeService;
            _driverService = driverService;
        }

        [HttpPost]
        public async Task<IServiceResponse<TokenDTO>> Index([FromBody] LoginModel model)
        {
            return await HandleApiOperationAsync(async () => {

                var response = new ServiceResponse<TokenDTO>();

                var username = model.Username;

                if (!model.Username.Contains('@'))
                {
                    var getEmail = _employeeService.GetNumbers(username);
                    model.Username = getEmail;
                    if (getEmail == null)
                    {
                        var getId = _driverService.GetUserId(username);
                        var getUser = await _userSvc.FindByIdAsync(getId);
                        var userEmail = getUser.Email;
                        model.Username = userEmail;
                    }
                }
                

                var user = await _userSvc.FindByNameAsync(model.Username)
                        ?? await _userSvc.FindByEmailAsync(model.Username);

                //if(user.UserType == Core.Entities.Enums.UserType.Agent)
                //{
                //    response.Code = HttpStatusCode.BadRequest.GetStatusCodeValue();
                //    response.ShortDescription = "Invalid Credentials.";
                //    return response;
                //}


                if (!user.IsNull() && await _userSvc.CheckPasswordAsync(user, model.Password)) {

                    if (!user.IsDefaultAccount()) {

                        if (!user.IsConfirmed()) {

                            response.Code = HttpStatusCode.BadRequest.GetStatusCodeValue();
                            response.ShortDescription = "Account not active. Please activate your acccount to continue.";
                            return response;
                        }

                        if (user.AccountLocked()) {
                            response.Code = HttpStatusCode.BadRequest.GetStatusCodeValue();
                            response.ShortDescription = "Account locked. Please contact the system administrator.";
                            return response;
                        }
                        
                    }

                    var userClaims = user.UserToClaims();
                    //userClaims.AddRange(await RoleClaims(user));

                    var token = _tokenSvc.GenerateAccessTokenFromClaims(userClaims.ToArray());
                    
                    user.RefreshToken = token.RefreshToken;
                    token.User = model.Username;
                    await _userSvc.UpdateAsync(user);

                    response.Object = token;
                }

                else {
                    response.Code = HttpStatusCode.BadRequest.GetStatusCodeValue();
                    response.ShortDescription = "Invalid credentials supplied.";
                }

                return response;
            });
        }

        //private async Task<IEnumerable<Claim>> RoleClaims(User user)
        //{
        //    var userRoleClaims = new List<Claim>();
        //    var roles = await _userSvc.GetUserRoles(user);

        //    foreach (var item in roles) {

        //        userRoleClaims.Add(new Claim(JwtClaimTypes.Role, item));

        //        var roleClaims = await _roleSvc.GetRoleClaimsAsync(item);
        //        userRoleClaims.AddRange(roleClaims);
        //    }

        //    return userRoleClaims;
        //}

        [HttpPost]
        [Route("RefreshToken")]
        public async Task<IServiceResponse<TokenDTO>> Refresh(RefreshTokenModel model)
        {
            return await HandleApiOperationAsync(async () => {

                var response = new ServiceResponse<TokenDTO>();

                var principal = _tokenSvc.GetPrincipalFromExpiredToken(model.AccessToken);
                if (principal != null) {
                    var username = principal.FindFirst(JwtClaimTypes.Name).Value;

                    var user = await _userSvc.FindByNameAsync(username);

                    if (user is null || user.RefreshToken != model.RefreshToken) {
                        response.Code = HttpStatusCode.BadRequest.GetStatusCodeValue();
                        response.ShortDescription = "Invalid token supplied.";
                        return response;
                    }

                    var userClaims = user.UserToClaims();
                    //userClaims.AddRange(await RoleClaims(user));

                    var token = _tokenSvc.GenerateAccessTokenFromClaims(userClaims.ToArray());

                    user.RefreshToken = token.RefreshToken;
                    await _userSvc.UpdateAsync(user);

                    response.Object = token;

                    return response;
                }

                response.Code = HttpStatusCode.BadRequest.GetStatusCodeValue();
                response.ShortDescription = "User is invalid.";
                return response;
            });
        }
    }
}