using Microsoft.EntityFrameworkCore;
using PromiseGroupTask.Category;
using PromiseGroupTask.Database;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromiseGroupTask
{
    public class CategoryTree
    {
        public static List<(int Id, string Name, int? ParentId, int Level)> BuildTreeEF()
        { 
                var result = new List<(int, string, int?, int)>();

                using var con = new SqlConnection("Server=localhost;Database=PromiseGroupTask;User Id=admin;Password=12345;Trusted_Connection=false;MultipleActiveResultSets=True;");
                con.Open();

                using var cmd = new SqlCommand("GetCategoryTree", con);
                cmd.CommandType = CommandType.StoredProcedure;

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    result.Add((
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.IsDBNull(2) ? null : reader.GetInt32(2),
                        reader.GetInt32(3)
                    ));
                }

                return result;
            }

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
