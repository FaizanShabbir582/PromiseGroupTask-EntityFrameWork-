using Microsoft.EntityFrameworkCore;
using PromiseGroupTask.Category;
using PromiseGroupTask.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromiseGroupTask
{
    public class CategoryTree
    {
        public static List<MyCategory> BuildTreeEF()
        {
            using var db = new AppDbContext();

            var all = db.Categories.AsNoTracking().ToList();

            List<MyCategory> roots = new();

            foreach (var cat in all)
            {
                if (cat.ParentId is null)
                    roots.Add(cat);
                else
                    cat.ChildrenCategotory.Add(cat);
            }

            return roots;
        }
        public static void PrintTree(List<MyCategory> nodes, int level = 0)
        {
            foreach (var n in nodes)
            {
                Console.WriteLine($"{new string('-', level * 2)} {n.CategotoryName}");
                PrintTree(n.ChildrenCategotory, level + 1);
            }
        }
    }
}
