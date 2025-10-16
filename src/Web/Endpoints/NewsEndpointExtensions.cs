using MyProject.Web.Endpoints;

public static class NewsEndpointExtensions
{
    public static void MapNewsEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("");
        new NewsEndpoint().Map(group);
    }
}
