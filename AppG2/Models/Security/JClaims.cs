using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Web;

namespace AppG2
{
    public static class JClaims
    {
        public static string GetClaim(this IIdentity identity, string claimType)
        {
            var claimsIdentity = identity as ClaimsIdentity;

            if(claimsIdentity != null)
            {
                var claim = claimsIdentity.FindFirst(claimType);
                return claim != null ? claim.Value : string.Empty;
            }

            return string.Empty;
        }
    }
}