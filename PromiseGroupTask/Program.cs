using PromiseGroupTask;
using System.Diagnostics;

var sw2 = Stopwatch.StartNew();
var treeSP = CategoryTree.BuildTreeEF();
sw2.Stop();

Console.WriteLine($"SP Build Time = {sw2.ElapsedMilliseconds} ms");

foreach (var row in treeSP)
{
    Console.WriteLine($"{new string('-', row.Level * 2)} {row.Name}");
}