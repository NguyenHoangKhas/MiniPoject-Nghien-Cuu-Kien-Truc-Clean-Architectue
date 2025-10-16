using Microsoft.AspNetCore.Http.HttpResults;
using MyProject.Application.TodoNews.Commands.CreateNews;

namespace MyProject.Web.Endpoints;

public class NewsEndpoint : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        // Route trực tiếp
        groupBuilder.MapPost("/api/news/create", CreateNews).AllowAnonymous();
    }

    public async Task<Created<Guid>> CreateNews(ISender sender, CreateNewsCommand command)
    {
        var id = await sender.Send(command);
        return TypedResults.Created($"/api/news/{id}", id);
    }
}
