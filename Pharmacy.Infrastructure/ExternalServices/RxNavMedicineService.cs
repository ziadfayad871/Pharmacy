using System.Text.Json;
using Pharmacy.Application.DTOs;

namespace Pharmacy.Infrastructure.ExternalServices
{
    public class RxNavMedicineService
    {
        private readonly HttpClient _httpClient;

        public RxNavMedicineService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IReadOnlyList<RxNavDrugOption>> SearchAsync(string name, CancellationToken cancellationToken = default)
        {
            var query = name?.Trim();

            if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
                return Array.Empty<RxNavDrugOption>();

            var directResults = await SearchDrugsAsync(query, cancellationToken);

            if (directResults.Count > 0)
                return directResults;

            foreach (var suggestion in await GetSpellingSuggestionsAsync(query, cancellationToken))
            {
                var suggestionResults = await SearchDrugsAsync(suggestion, cancellationToken);

                if (suggestionResults.Count > 0)
                    return suggestionResults;
            }

            return await SearchApproximateTermsAsync(query, cancellationToken);
        }

        private async Task<IReadOnlyList<RxNavDrugOption>> SearchDrugsAsync(string name, CancellationToken cancellationToken)
        {
            var url = $"REST/drugs.json?name={Uri.EscapeDataString(name)}";
            using var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            if (!document.RootElement.TryGetProperty("drugGroup", out var drugGroup) ||
                !drugGroup.TryGetProperty("conceptGroup", out var conceptGroups))
            {
                return Array.Empty<RxNavDrugOption>();
            }

            var results = new List<RxNavDrugOption>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var preferredTermTypes = new[] { "SCD", "SBD", "IN", "MIN", "BN", "GPCK", "BPCK" };

            foreach (var preferredTermType in preferredTermTypes)
            {
                foreach (var group in conceptGroups.EnumerateArray())
                {
                    var termType = group.TryGetProperty("tty", out var ttyElement)
                        ? ttyElement.GetString() ?? string.Empty
                        : string.Empty;

                    if (!string.Equals(termType, preferredTermType, StringComparison.OrdinalIgnoreCase) ||
                        !group.TryGetProperty("conceptProperties", out var properties))
                    {
                        continue;
                    }

                    foreach (var property in properties.EnumerateArray())
                    {
                        var rxCui = property.TryGetProperty("rxcui", out var rxCuiElement)
                            ? rxCuiElement.GetString() ?? string.Empty
                            : string.Empty;

                        var optionName = property.TryGetProperty("name", out var nameElement)
                            ? nameElement.GetString() ?? string.Empty
                            : string.Empty;

                        if (string.IsNullOrWhiteSpace(rxCui) ||
                            string.IsNullOrWhiteSpace(optionName) ||
                            !seen.Add(rxCui))
                        {
                            continue;
                        }

                        results.Add(new RxNavDrugOption
                        {
                            RxCui = rxCui,
                            Name = optionName,
                            Synonym = property.TryGetProperty("synonym", out var synonymElement)
                                ? synonymElement.GetString() ?? string.Empty
                                : string.Empty,
                            TermType = termType
                        });

                        if (results.Count == 25)
                            return results;
                    }
                }
            }

            return results;
        }

        private async Task<IReadOnlyList<string>> GetSpellingSuggestionsAsync(string name, CancellationToken cancellationToken)
        {
            var url = $"REST/spellingsuggestions.json?name={Uri.EscapeDataString(name)}";
            using var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            if (!document.RootElement.TryGetProperty("suggestionGroup", out var suggestionGroup) ||
                !suggestionGroup.TryGetProperty("suggestionList", out var suggestionList) ||
                !suggestionList.TryGetProperty("suggestion", out var suggestions))
            {
                return Array.Empty<string>();
            }

            return suggestions
                .EnumerateArray()
                .Select(suggestion => suggestion.GetString())
                .Where(suggestion => !string.IsNullOrWhiteSpace(suggestion))
                .Select(suggestion => suggestion!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(5)
                .ToList();
        }

        private async Task<IReadOnlyList<RxNavDrugOption>> SearchApproximateTermsAsync(string term, CancellationToken cancellationToken)
        {
            var url = $"REST/approximateTerm.json?term={Uri.EscapeDataString(term)}&maxEntries=25";
            using var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            if (!document.RootElement.TryGetProperty("approximateGroup", out var approximateGroup) ||
                !approximateGroup.TryGetProperty("candidate", out var candidates))
            {
                return Array.Empty<RxNavDrugOption>();
            }

            var results = new List<RxNavDrugOption>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var candidate in candidates.EnumerateArray())
            {
                var rxCui = candidate.TryGetProperty("rxcui", out var rxCuiElement)
                    ? rxCuiElement.GetString() ?? string.Empty
                    : string.Empty;

                if (string.IsNullOrWhiteSpace(rxCui) || !seen.Add(rxCui))
                    continue;

                var optionName = candidate.TryGetProperty("name", out var nameElement)
                    ? nameElement.GetString() ?? string.Empty
                    : string.Empty;

                var option = string.IsNullOrWhiteSpace(optionName)
                    ? await GetRxCuiPropertiesAsync(rxCui, cancellationToken)
                    : new RxNavDrugOption
                    {
                        RxCui = rxCui,
                        Name = optionName,
                        TermType = "Approximate"
                    };

                if (option != null)
                    results.Add(option);

                if (results.Count == 25)
                    break;
            }

            return results;
        }

        private async Task<RxNavDrugOption?> GetRxCuiPropertiesAsync(string rxCui, CancellationToken cancellationToken)
        {
            var url = $"REST/rxcui/{Uri.EscapeDataString(rxCui)}/properties.json";
            using var response = await _httpClient.GetAsync(url, cancellationToken);

            if (!response.IsSuccessStatusCode)
                return null;

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            if (!document.RootElement.TryGetProperty("properties", out var properties))
                return null;

            var name = properties.TryGetProperty("name", out var nameElement)
                ? nameElement.GetString() ?? string.Empty
                : string.Empty;

            if (string.IsNullOrWhiteSpace(name))
                return null;

            return new RxNavDrugOption
            {
                RxCui = rxCui,
                Name = name,
                Synonym = properties.TryGetProperty("synonym", out var synonymElement)
                    ? synonymElement.GetString() ?? string.Empty
                    : string.Empty,
                TermType = properties.TryGetProperty("tty", out var ttyElement)
                    ? ttyElement.GetString() ?? "RxNav"
                    : "RxNav"
            };
        }
    }
}
