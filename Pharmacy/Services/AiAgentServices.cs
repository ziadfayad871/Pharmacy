using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Pharmacy.Data;
using Pharmacy.Models;
using Microsoft.Extensions.Configuration;
using Google.GenAI;

namespace Pharmacy.Services
{
    public class AiAgentServices
    {
        private readonly PharmacyDbContext _db;
        private readonly IConfiguration _configuration;

        public AiAgentServices(
            PharmacyDbContext db,
            IConfiguration configuration)
        {
            _db = db;
            _configuration = configuration;
        }
        // resive a prompt and return a response from the AI agent

        public async Task<string> GetResponseFromAiAgent(string prompt)
        {
            var medicines = _db.Medicines
                .Include(x => x.Category)
                .Include(x => x.Manufacturer)
                .Where(x =>
                    x.Name.Contains(prompt) ||
                    x.scientificName.Contains(prompt))
                .ToList();

            string medicineInfo = "";

            if (medicines.Any())
            {
                medicineInfo = string.Join("\n", medicines.Select(m => $@"

Medicine Name: {m.Name}

Scientific Name: {m.scientificName}

Description: {m.Description}

Price: {m.Price}

Stock: {m.StockQuantity}

Expiry Date: {m.ExpiryDate:yyyy-MM-dd}

Category: {m.Category.Name}

Manufacturer: {m.Manufacturer.Name}

"));
            }

            string finalPrompt = $"""

You are a professional pharmacy assistant.

Use ONLY the following database information if available.

{medicineInfo}

Customer Question:

{prompt}

Answer professionally.

""";

            return await AskGemini(finalPrompt);
        }


       
private async Task<string> AskGemini(string prompt)
    {
        var key = _configuration["Gemini:ApiKey"];

            /*
             Since you're using Google.GenAI 1.12.0, the problem is that the SDK API has changed. There is no GoogleGenAIClient class in this version. Instead, you should use the Client class.

             */
            var ai = new Client(apiKey: key);

        var response = await ai.Models.GenerateContentAsync(

            model: "gemini-2.5-flash",

            contents: prompt

        );

        return response.Text;
    }

}
}
