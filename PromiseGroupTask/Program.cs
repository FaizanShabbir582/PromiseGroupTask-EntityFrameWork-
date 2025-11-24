// See https://aka.ms/new-console-template for more information
using PromiseGroupTask;
using PromiseGroupTask.Database;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        "Server=localhost;Database=PromiseGroupTask;User Id=admin;Password=12345;Trusted_Connection=false;MultipleActiveResultSets=True;"
    );
});

var provider = services.BuildServiceProvider();
using var context = provider.GetRequiredService<AppDbContext>();
var sw = Stopwatch.StartNew();
var treeEF = CategoryTree.BuildTreeEF();
sw.Stop();

Console.WriteLine($"EF Build Time = {sw.ElapsedMilliseconds} ms");
CategoryTree.PrintTree(treeEF);
 