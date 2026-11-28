using KooliProjekt.Application.Infrastructure;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Security.Claims;

namespace KooliProjekt.WebAPI
{
    public class WebUserProvider : IUserProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public WebUserProvider(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? GetUserId()
        {
            var claim = _httpContextAccessor.HttpContext?.User.Claims
                .FirstOrDefault(claim => claim.Type == ClaimTypes.NameIdentifier);

            if (claim == null)
            {
                return null;
            }

            return int.Parse(claim.Value);
        }
    }
}