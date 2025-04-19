using Microsoft.AspNetCore.Routing;

namespace AlphaV2.Constraints
{
    public class AuthRouteConstraint : IRouteConstraint
    {
        public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
        {
            if (values.TryGetValue(routeKey, out var value) && value is string stringValue)
            {
                return stringValue.StartsWith("auth", StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }
    }
} 