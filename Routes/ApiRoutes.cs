using MinhaApi.ApiModels;
using MinhaApi.Data;
using Microsoft.EntityFrameworkCore;

namespace MinhaApi.Routes;

public static class ApiRoutes
{
    public static void MapApiRoutes (this WebApplication app)
    {
        var route = app.MapGroup("Carros");

        route.MapPost("", 
            async (CarrosRequest req, PersonContext context) =>
        {
            var person = new CarroModels(req.km , req.ano, req.anoFabricaçao, req.modelo, req.versao);
            await context.AddAsync(person);
            await context.SaveChangesAsync();
        });
        route.MapGet("",    
            async (PersonContext context) =>
        {
            var people = await context.People.ToListAsync();
            return Results.Ok(people);
        });
        route.MapPut("{id:guid}", 
            async (string id, CarrosRequest req, PersonContext context) =>
        {
                var person =
                    await context.People.FirstOrDefaultAsync(x => x.id == id);
                
            if (person == null)
                return Results.NotFound();

            person.ChangeName(req.modelo, req.versao, req.km);
            await context.SaveChangesAsync();
            return Results.Ok(person);
            
        });
        route.MapDelete("{id:guid}", 
            async (string id, PersonContext context) =>
        {
            var person = 
                await context.People.FirstOrDefaultAsync(x => x.id == id);
            if (person == null)
                
                return Results.NotFound();
            
            person.SetInactive();
            await context.SaveChangesAsync();
            return Results.Ok(person);
            
            
            
        });
        app.MapGet("",
            async (PersonContext context, int pageNumber = 1, int pageSize = 5) =>
            {
                var totalItems = await context.People.CountAsync();

                var items = await context.People
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
                var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

                var paginatedList = new PaginatedList<CarroModels>(items, pageNumber, totalPages);

                return Results.Ok(paginatedList);
            });

    }
}
