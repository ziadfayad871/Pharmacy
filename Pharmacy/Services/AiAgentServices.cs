using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Pharmacy.Data;

namespace Pharmacy.Services
{
    public class AiAgentServices
    {
        private readonly PharmacyDbContext _db;
        private readonly IChatClient _chatClient;

        public AiAgentServices(PharmacyDbContext db, IChatClient chatClient)
        {
            _db = db;
            _chatClient = chatClient;
        }

        public async Task<string> GetResponseFromAiAgent(
            string prompt,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                return "Please write your question so I can help you.";
            }

            prompt = prompt.Trim();

            var medicines = await _db.Medicines
                .Include(x => x.Category)
                .Include(x => x.Manufacturer)
                .Where(x =>
                    x.Name.Contains(prompt) ||
                    x.scientificName.Contains(prompt))
                .Take(8)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            if (!medicines.Any())
            {
                var promptWords = prompt
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Where(word => word.Length > 2)
                    .Take(5)
                    .ToList();

                if (promptWords.Any())
                {
                    medicines = await _db.Medicines
                        .Include(x => x.Category)
                        .Include(x => x.Manufacturer)
                        .Where(m => promptWords.Any(word =>
                            m.Name.Contains(word) ||
                            m.scientificName.Contains(word) ||
                            m.Description.Contains(word) ||
                            m.Category.Name.Contains(word)))
                        .Take(8)
                        .AsNoTracking()
                        .ToListAsync(cancellationToken);
                }
            }

            var medicineInfo = medicines.Any()
                ? string.Join("\n", medicines.Select(m => $"""
                  Medicine Name: {m.Name}
                  Scientific Name: {m.scientificName}
                  Description: {m.Description}
                  Price: {m.Price}
                  Stock: {m.StockQuantity}
                  Expiry Date: {m.ExpiryDate:yyyy-MM-dd}
                  Category: {m.Category.Name}
                  Manufacturer: {m.Manufacturer.Name}
                  """))
                : "No matching medicine was found in the pharmacy database.";

            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, """
                    You are Monester Pharmacy's customer support AI assistant.
                    Answer customers clearly and professionally.
                    Use only the pharmacy database context when discussing medicine availability, stock, prices, expiry dates, categories, or manufacturers.
                    If the customer asks for medical diagnosis, prescription decisions, dosage changes, or emergency advice, tell them to consult a licensed doctor or pharmacist.
                    Keep answers concise and practical.
                    """),
                new(ChatRole.User, $"""
                    Pharmacy database context:
                    {medicineInfo}

                    Customer question:
                    {prompt}
                    """)
            };

            try
            {
                var response = await _chatClient.GetResponseAsync(
                    messages,
                    new ChatOptions
                    {
                        Temperature = 0.3f
                    },
                    cancellationToken);

                return response.Text;
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
    }
}