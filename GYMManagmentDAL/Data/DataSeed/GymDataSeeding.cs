using GYMManagmentDAL.Data.contexts;
using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.DataSeed
{
    public static class GymDataSeeding
    {

        public static bool SeedData(GymDbContext context)
        {
            try
            {
                if (context.Categories == null)
                {
                    var categoriesData = LoadDataFromJsonFile<Category>("categories.json");
                    context.Categories.AddRange(categoriesData);


                }
                if (context.Plans == null)
                {
                    var planData = LoadDataFromJsonFile<Plan>("plans.json");
                    context.Plans.AddRange(planData);


                }
                context.SaveChanges();
                return context.SaveChanges() > 0;
            }
            catch (Exception ex)

            {
                return false;
            }
        }
            static List<T> LoadDataFromJsonFile<T>(string fileName)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file {fileName} was not found in the path {filePath}");
            }
            var jsonData = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<List<T>>(jsonData, options);
        }
    } 
    }
