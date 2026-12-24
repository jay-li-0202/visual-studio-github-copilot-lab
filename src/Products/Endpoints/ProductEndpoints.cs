using DataEntities;
using Microsoft.EntityFrameworkCore;
using Products.Data;

namespace Products.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Product");

        group.MapGet("", async (ProductDataContext db) =>
            await db.Product.AsNoTracking().ToListAsync())
            .WithName("GetAllProducts")
            .Produces<List<Product>>(StatusCodes.Status200OK);

        group.MapGet("/{id:int}", async (int id, ProductDataContext db) =>
        {
            var product = await db.Product.FindAsync(id);
            return product is null
                ? Results.NotFound()
                : Results.Ok(product);
        })
        .WithName("GetProduct")
        .Produces<Product>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPost("", async (Product product, ProductDataContext db) =>
        {
            db.Product.Add(product);
            await db.SaveChangesAsync();
            return Results.Created($"/api/Product/{product.Id}", product);
        })
        .WithName("CreateProduct")
        .Produces<Product>(StatusCodes.Status201Created);

        group.MapPut("/{id:int}", async (int id, Product product, ProductDataContext db) =>
        {
            var existingProduct = await db.Product.FindAsync(id);
            if (existingProduct is null)
            {
                return Results.NotFound();
            }

            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.ImageUrl = product.ImageUrl;
            await db.SaveChangesAsync();

            return Results.Ok(existingProduct);
        })
        .WithName("UpdateProduct")
        .Produces<Product>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:int}", async (int id, ProductDataContext db) =>
        {
            var product = await db.Product.FindAsync(id);
            if (product is null)
            {
                return Results.NotFound();
            }

            db.Product.Remove(product);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithName("DeleteProduct")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);
    }
}
