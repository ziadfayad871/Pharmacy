using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Pharmacy.Infrastructure.Data;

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
                return "يرجى كتابة سؤالك حتى أتمكن من مساعدتك.";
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
                : "لم يتم العثور على دواء مطابق في قاعدة بيانات الصيدلية.";

            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, """
                    أنت مساعد الذكاء الاصطناعي لخدمة عملاء صيدلية الوليد.
                    أجب العملاء بوضوح واحترافية.
                    استخدم فقط سياق قاعدة بيانات الصيدلية عند مناقشة توفر الأدوية والمخزون والأسعار وتواريخ انتهاء الصلاحية والتصنيفات والمصنعين.
                    إذا طلب العميل تشخيصاً طبياً أو قرارات وصفات طبية أو تغيير جرعات أو نصائح طارئة، أخبره باستشارة طبيب أو صيدلي مرخص.
                    حافظ على الإجابات موجزة وعملية.
                    """),
                new(ChatRole.User, $"""
                    سياق قاعدة بيانات الصيدلية:
                    {medicineInfo}

                    سؤال العميل:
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
            catch
            {
                return "عذراً، خدمة المساعد الذكي غير متاحة حالياً. حاول مرة أخرى بعد قليل.";
            }
        }
    }
}
