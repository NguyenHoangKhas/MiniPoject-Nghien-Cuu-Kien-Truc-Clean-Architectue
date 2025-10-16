using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using MyProject.Application.Common.Models;
using MyProject.Application.DodoMenus.Commands.CreateMenu;
using MyProject.Application.DodoMenus.Queries.GetMenusWithPagination;
using MyProject.Application.DodoMenus.Commands.DeleteMenu;
using MyProject.Application.TodoMenus.Commands.UpdateMenu;


namespace MyProject.Web.Endpoints;

public class MenuEndpoint : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        
        groupBuilder.MapPost("/api/menus/create", CreateMenu).AllowAnonymous();
        groupBuilder.MapGet("/api/menus/getmenus", GetMenus).AllowAnonymous();
        groupBuilder.MapDelete("/api/menus/{id:guid}", DeleteMenu).AllowAnonymous();
        groupBuilder.MapPut("/api/menus/{id:guid}", UpdateMenu).AllowAnonymous();
    }

    public async Task<Created<Guid>> CreateMenu(ISender sender, CreateMenuCommand command)
    {
        var id = await sender.Send(command);
        return TypedResults.Created($"/api/menus/{id}", id);
    }

    public async Task<Ok<PaginatedList<MenuBriefDto>>> GetMenus(ISender sender, [AsParameters] GetMenusWithPaginationQuery query)
    {
        var result = await sender.Send(query);
        return TypedResults.Ok(result);
    }

    public async Task<NoContent> DeleteMenu(ISender sender, Guid id)
    {
        await sender.Send(new DeleteMenuCommand(id));
        return TypedResults.NoContent();
    }

    // 🆕 Update menu
    public async Task<NoContent> UpdateMenu(ISender sender, Guid id, UpdateMenuRequest body)
    {
        var command = new UpdateMenuCommand(id, body.Title, body.Description);
        await sender.Send(command);
        return TypedResults.NoContent();
    }
    public record UpdateMenuRequest(string Title, string Description);
}
