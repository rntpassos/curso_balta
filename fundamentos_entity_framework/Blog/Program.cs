// See https://aka.ms/new-console-template for more information
using Blog.Data;
using Blog.Models;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("Hello, World!");

using (var context = new BlogDataContext())
{
    // var tag = new Tag { Name = ".NET", Slug = "dotnet" };
    // context.Tags.Add(tag);
    // tag = new Tag { Name = "AspNet", Slug = "aspnet" };
    // context.Tags.Add(tag);
    // context.SaveChanges();

    // var tag = context.Tags.FirstOrDefault(x => x.Id == 1);
    // Console.WriteLine(tag.Name);
    // tag.Name = ".NET 7";
    // tag.Slug = "dotnet7";
    // context.Tags.Update(tag);
    // context.SaveChanges();

    // var tag = context.Tags.FirstOrDefault(x => x.Id == 1);
    // context.Tags.Remove(tag);
    // context.SaveChanges();

    var tags = context
        .Tags
        .AsNoTracking()
        .FirstOrDefault(x => x.Id == 1);

    Console.WriteLine("Name: " + tags?.Name);
}