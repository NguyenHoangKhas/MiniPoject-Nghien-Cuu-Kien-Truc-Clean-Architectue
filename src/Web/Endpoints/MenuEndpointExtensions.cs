using MyProject.Web.Endpoints;

public static class MenuEndpointExtensions
{
    public static void MapMenuEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("");
        new MenuEndpoint().Map(group);
    }
}
