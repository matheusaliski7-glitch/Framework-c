using System;
using System.Linq;

class Program
{
    static void Main()
    {
        using var db = new BloggingContext();

        db.Database.EnsureCreated();

        Console.WriteLine("Banco criado!");

        var blog = new Blog
        {
            Url = "https://meublog.com"
        };

        db.Blogs.Add(blog);

        db.SaveChanges();

        Console.WriteLine("Blog salvo!");

        var blogs = db.Blogs.ToList();

        Console.WriteLine("\nLista de blogs:");

        foreach (var b in blogs)
        {
            Console.WriteLine($"ID: {b.BlogId} | URL: {b.Url}");
        }

        var primeiroBlog = db.Blogs.First();

        primeiroBlog.Url = "https://blogalterado.com";

        db.SaveChanges();

        Console.WriteLine("\nBlog atualizado!");

        db.Blogs.Remove(primeiroBlog);

        db.SaveChanges();

        Console.WriteLine("Blog removido!");
    }
}