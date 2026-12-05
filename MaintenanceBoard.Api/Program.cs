using MaintenanceBoard.Api.Contracts;
using MaintenanceBoard.Api.Hubs;
using MaintenanceBoard.Api.Services;
using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<RepairStore>();
builder.Services.AddSignalR();

var app = builder.Build();

app.MapGet("/api/repairs", (RepairStore store) =>
    Results.Ok(store.GetAll()));

app.MapGet("/api/repairs/{id:int}", (int id, RepairStore store) =>
{
    var item = store.GetById(id);
    return item is null ? Results.NotFound() : Results.Ok(item);
});

app.MapPost("/api/repairs", async (
    CreateRepairRequest? request,
    RepairStore store,
    IHubContext<RepairHub> hubContext) =>
{
    if (string.IsNullOrWhiteSpace(request?.Title))
    {
        return Results.BadRequest(new
        {
            message = "Title không được để trống hoặc chỉ chứa khoảng trắng."
        });
    }

    var item = store.Add(request.Title.Trim());

    await hubContext.Clients.All.SendAsync("RepairCreated", item);

    return Results.Created($"/api/repairs/{item.Id}", item);
});

app.MapDelete("/api/repairs/{id:int}", async (
    int id,
    RepairStore store,
    IHubContext<RepairHub> hubContext) =>
{
    var deletedItem = store.Remove(id);
    if (deletedItem is null)
    {
        return Results.NotFound();
    }

    await hubContext.Clients.All.SendAsync("RepairDeleted", new { id = deletedItem.Id });

    return Results.NoContent();
});

app.MapHub<RepairHub>("/hubs/repairs");

app.Run();
