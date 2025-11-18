using ClassDemo.Enums;
using ClassDemo.Extensions;
using Microsoft.AspNetCore.Authorization;

namespace ClassDemo.Attributes;

public class MyAuthorizeAttribute : AuthorizeAttribute
{
    public MyAuthorizeAttribute(params Role[] roles)
    {
        Roles = string.Join(',', roles.Select(r => r.ToString()));
    }

    public MyAuthorizeAttribute(Policy policy)
    {
        //Policy = policy.ToString();
        Policy = policy.GetDescription();
    }
}
