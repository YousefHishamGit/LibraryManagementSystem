using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace LibraryManagementSystem.MyAppDbContext
{
    internal static class MyContextSeed
    {

        public static List<T> DeserializeJason<T>(string fileName)
        {
            
            if (!File.Exists(fileName)) throw new FileNotFoundException();
            string json = File.ReadAllText(fileName);
            if (string.IsNullOrWhiteSpace(json)) throw new Exception("File is empty");
            var options = new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }


            };
            var data= JsonSerializer.Deserialize<List<T>>(json, options);
            if (data == null || data.Count == 0) throw new Exception("File is empty");
            return data;

        }
        public static bool SeedData(MyContext context)
        {
            bool authorFlag = context.Authors.Any();
            bool bookFlag=context.Books.Any();
            bool categoryFlag = context.Categories.Any();
            bool memberFlag = context.Members.Any();
            if (authorFlag && bookFlag && categoryFlag && memberFlag) return false;
            if(!authorFlag)
            {
                var authors = DeserializeJason<Models.Author>("DataFile\\Authors.json");
                context.Authors.AddRange(authors);

            }
            if (!categoryFlag)
            {
                var categories = DeserializeJason<Models.Category>("DataFile\\Categories.json");
                context.Categories.AddRange(categories);
            }
            if (!bookFlag)
            {
                var books = DeserializeJason<Models.Book>("DataFile\\Books.json");
                context.Books.AddRange(books);
            }
            if (!memberFlag)
            {
                var members = DeserializeJason<Models.Member>("DataFile\\Members.json");
                context.Members.AddRange(members);
            }
            context.SaveChanges();
            return true;


        }

    }
}
