using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Owin;
using Microsoft.AspNet.Identity;
using System.Security.Claims;
using System.Web;

namespace WebSite.Helpers
{
    public class ClaimHelper
    {
        public void ShowClaims(IOwinContext context)
        {
            try
            {
                var identity = context.Authentication.User.Identity as ClaimsIdentity;
                if (identity != null)
                {
                    var claims = identity.Claims;
                    foreach (var claim in claims)
                    {
                        Console.WriteLine($"Claim Type: {claim.Type}, Claim Value: {claim.Value}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message );
            }
        }
    }
}