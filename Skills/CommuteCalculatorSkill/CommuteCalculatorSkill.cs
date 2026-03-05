using HyderabadHouseAgent.Models;
using System.Text.RegularExpressions;

namespace HyderabadHouseAgent.Skills.CommuteCalculatorSkill;

/// <summary>
/// Skill to find properties based on commute time to workplaces
/// </summary>
public class CommuteCalculatorSkill : ISkill
{
    public string Name => "Commute Calculator";
    public string Description => "Find properties based on commute time to IT parks and offices";

    // Commute-related keywords for detection
    private static readonly string[] CommuteKeywords = 
    {
        "commute", "travel", "office", "work", "workplace",
        "mindspace", "dlf", "raheja", "cyber tower", "sez",
        "microsoft", "google", "amazon", "wipro", "tcs", "infosys", "cognizant",
        "accenture", "deloitte", "capgemini", "oracle", "facebook", "meta",
        "metro", "minutes from", "close to office", "near office",
        "it park", "tech park", "campus"
    };

    /// <summary>
    /// Check if the query is related to commute/workplace
    /// </summary>
    public bool CanHandle(string query)
    {
        var lowerQuery = query.ToLower();
        return CommuteKeywords.Any(keyword => lowerQuery.Contains(keyword));
    }

    /// <summary>
    /// Process commute-related query and return filtered results
    /// </summary>
    public SkillResult Execute(string query, List<House> houses)
    {
        var lowerQuery = query.ToLower();
        
        // Identify target workplace/IT park
        var workplace = IdentifyWorkplace(lowerQuery);
        
        // Check for commute time constraint
        var maxMinutes = ExtractTimeConstraint(lowerQuery);

        // Filter houses based on IT park proximity
        var filteredHouses = houses
            .Where(h => h.NearbyITParks.Any() || h.CommuteTimeMinutes.Any())
            .ToList();

        // If specific workplace mentioned, filter and sort by commute time
        if (workplace != null)
        {
            filteredHouses = filteredHouses
                .Where(h => h.CommuteTimeMinutes.ContainsKey(workplace) || 
                           h.NearbyITParks.Any(p => p.ToLower().Contains(workplace.ToLower())))
                .OrderBy(h => h.CommuteTimeMinutes.GetValueOrDefault(workplace, 999))
                .ToList();
        }

        // Apply time constraint if specified
        if (maxMinutes > 0 && workplace != null)
        {
            filteredHouses = filteredHouses
                .Where(h => h.CommuteTimeMinutes.GetValueOrDefault(workplace, 999) <= maxMinutes)
                .ToList();
        }

        // Check if looking for specific bedrooms
        var bedroomMatch = Regex.Match(lowerQuery, @"(\d+)\s*(?:bhk|bedroom|bed)");
        if (bedroomMatch.Success)
        {
            var bedrooms = int.Parse(bedroomMatch.Groups[1].Value);
            filteredHouses = filteredHouses.Where(h => h.Bedrooms == bedrooms).ToList();
        }

        return new SkillResult
        {
            Success = true,
            Houses = filteredHouses,
            Message = FormatResponse(filteredHouses, workplace, maxMinutes),
            SkillUsed = Name,
            AdditionalData = new Dictionary<string, object>
            {
                ["Workplace"] = workplace ?? "Any IT Park",
                ["MaxCommute"] = maxMinutes
            }
        };
    }

    private string? IdentifyWorkplace(string query)
    {
        // Map company names to IT park locations
        var companyToLocation = new Dictionary<string, string>
        {
            ["microsoft"] = "Raheja IT Park",
            ["google"] = "DLF Cyber City",
            ["amazon"] = "Financial District",
            ["wipro"] = "Wipro Campus",
            ["tcs"] = "Cyber Towers",
            ["infosys"] = "Infosys Campus",
            ["cognizant"] = "Mindspace",
            ["accenture"] = "DLF Cyber City",
            ["deloitte"] = "Mindspace",
            ["capgemini"] = "Mindspace",
            ["oracle"] = "Financial District",
            ["facebook"] = "DLF Cyber City",
            ["meta"] = "DLF Cyber City"
        };

        foreach (var pair in companyToLocation)
        {
            if (query.Contains(pair.Key))
                return pair.Value;
        }

        // Direct IT park mentions
        if (query.Contains("mindspace")) return "Mindspace";
        if (query.Contains("dlf")) return "DLF Cyber City";
        if (query.Contains("cyber tower")) return "Cyber Towers";
        if (query.Contains("financial district") || query.Contains("nanakramguda")) return "Financial District";
        if (query.Contains("raheja")) return "Raheja IT Park";
        if (query.Contains("sez")) return "DLF SEZ";

        return null;
    }

    private int ExtractTimeConstraint(string query)
    {
        // Pattern: "30 minutes", "within 20 min", "less than 45 minutes"
        var match = Regex.Match(query, @"(\d+)\s*(?:min|minute)");
        if (match.Success)
        {
            return int.Parse(match.Groups[1].Value);
        }
        return 0; // No constraint
    }

    private string FormatResponse(List<House> houses, string? workplace, int maxMinutes)
    {
        if (!houses.Any())
        {
            var constraint = maxMinutes > 0 ? $" within {maxMinutes} minutes" : "";
            var location = workplace ?? "IT parks";
            
            return $"""
            
            🚗 Commute-Friendly Properties
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            
            No properties found near {location}{constraint}.
            
            💡 Best areas for IT professionals:
               • Madhapur/Hitech City - Closest to most IT parks
               • Gachibowli - Near Wipro, DLF
               • Kondapur - Good metro connectivity
               • Financial District - Near Amazon, Oracle
            
            Try adjusting your commute time or search other areas!
            
            """;
        }

        var header = workplace != null 
            ? $"Properties Near {workplace}"
            : "Properties with Easy IT Park Access";

        var timeNote = maxMinutes > 0 ? $" (within {maxMinutes} min)" : "";

        var response = $"""
        
        🚗 {header}{timeNote}
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        Found {houses.Count} properties:
        
        """;

        foreach (var house in houses.OrderBy(h => h.CommuteTimeMinutes.GetValueOrDefault(workplace ?? "", 999)))
        {
            var commuteTime = workplace != null && house.CommuteTimeMinutes.ContainsKey(workplace)
                ? $"🕐 {house.CommuteTimeMinutes[workplace]} min"
                : "🕐 ~15-30 min";
            
            var itParks = house.NearbyITParks.Any() 
                ? $"\n      🏢 Nearby: {string.Join(", ", house.NearbyITParks.Take(3))}"
                : "";

            response += $"  #{house.Id}. {house.Name} - {house.Area}\n";
            response += $"      🛏️ {house.Bedrooms}BHK | 💰 ₹{house.MonthlyRent:N0}/month | {commuteTime}{itParks}\n\n";
        }

        // Add commute tips
        response += """
        
        🚇 Commute Tips:
           • Hitech City Metro - Best for Mindspace/Cyber Towers
           • Raidurg Metro - Close to DLF, Financial District
           • Peak hours: 8-10 AM, 6-8 PM (add 15-20 min)
        
        💡 Say 'show house #X' for full property details!
        
        """;

        return response;
    }
}

/// <summary>
/// IT Park and commute data for Hyderabad
/// </summary>
public static class CommuteData
{
    /// <summary>
    /// Major IT parks with company listings
    /// </summary>
    public static Dictionary<string, ITPartInfo> ITParks = new()
    {
        ["Mindspace"] = new ITPartInfo
        {
            Name = "Raheja Mindspace",
            Area = "Hitech City",
            Companies = new[] { "Wipro", "Cognizant", "Cap Gemini", "Deloitte", "Tech Mahindra" },
            NearestMetro = "Hitech City Metro - 1 km"
        },
        ["DLF Cyber City"] = new ITPartInfo
        {
            Name = "DLF Cyber City",
            Area = "Gachibowli",
            Companies = new[] { "Google", "Amazon", "Accenture", "Facebook/Meta" },
            NearestMetro = "Raidurg Metro - 2 km"
        },
        ["Cyber Towers"] = new ITPartInfo
        {
            Name = "Cyber Towers",
            Area = "Hitech City",
            Companies = new[] { "TCS", "Infosys", "HCL" },
            NearestMetro = "Cyber Towers Metro - 500m"
        },
        ["Financial District"] = new ITPartInfo
        {
            Name = "Financial District (Nanakramguda)",
            Area = "Gachibowli",
            Companies = new[] { "Amazon", "Oracle", "Wells Fargo", "Bank of America" },
            NearestMetro = "Raidurg Metro - 3 km"
        },
        ["Raheja IT Park"] = new ITPartInfo
        {
            Name = "Raheja IT Park",
            Area = "Hitech City",
            Companies = new[] { "Microsoft", "Apple", "Qualcomm" },
            NearestMetro = "Hitech City Metro - 1.5 km"
        },
        ["Wipro Campus"] = new ITPartInfo
        {
            Name = "Wipro Campus",
            Area = "Gachibowli",
            Companies = new[] { "Wipro" },
            NearestMetro = "Raidurg Metro - 5 km"
        }
    };

    /// <summary>
    /// Commute times from areas to IT parks (in minutes, peak hours)
    /// </summary>
    public static Dictionary<string, Dictionary<string, int>> AreaCommuteMatrix = new()
    {
        ["Gachibowli"] = new Dictionary<string, int>
        {
            ["Mindspace"] = 15, ["DLF Cyber City"] = 10, ["Cyber Towers"] = 15,
            ["Financial District"] = 15, ["Raheja IT Park"] = 15, ["Wipro Campus"] = 5
        },
        ["Kondapur"] = new Dictionary<string, int>
        {
            ["Mindspace"] = 10, ["DLF Cyber City"] = 15, ["Cyber Towers"] = 10,
            ["Financial District"] = 20, ["Raheja IT Park"] = 10, ["Wipro Campus"] = 15
        },
        ["Madhapur"] = new Dictionary<string, int>
        {
            ["Mindspace"] = 5, ["DLF Cyber City"] = 10, ["Cyber Towers"] = 5,
            ["Financial District"] = 20, ["Raheja IT Park"] = 5, ["Wipro Campus"] = 15
        },
        ["Hitech City"] = new Dictionary<string, int>
        {
            ["Mindspace"] = 5, ["DLF Cyber City"] = 10, ["Cyber Towers"] = 5,
            ["Financial District"] = 25, ["Raheja IT Park"] = 5, ["Wipro Campus"] = 15
        },
        ["Kukatpally"] = new Dictionary<string, int>
        {
            ["Mindspace"] = 25, ["DLF Cyber City"] = 30, ["Cyber Towers"] = 25,
            ["Financial District"] = 40, ["Raheja IT Park"] = 25, ["Wipro Campus"] = 30
        },
        ["Miyapur"] = new Dictionary<string, int>
        {
            ["Mindspace"] = 35, ["DLF Cyber City"] = 40, ["Cyber Towers"] = 35,
            ["Financial District"] = 50, ["Raheja IT Park"] = 35, ["Wipro Campus"] = 40
        },
        ["Banjara Hills"] = new Dictionary<string, int>
        {
            ["Mindspace"] = 20, ["DLF Cyber City"] = 25, ["Cyber Towers"] = 20,
            ["Financial District"] = 30, ["Raheja IT Park"] = 20, ["Wipro Campus"] = 25
        },
        ["Jubilee Hills"] = new Dictionary<string, int>
        {
            ["Mindspace"] = 15, ["DLF Cyber City"] = 20, ["Cyber Towers"] = 15,
            ["Financial District"] = 25, ["Raheja IT Park"] = 15, ["Wipro Campus"] = 20
        },
        ["Financial District"] = new Dictionary<string, int>
        {
            ["Mindspace"] = 25, ["DLF Cyber City"] = 15, ["Cyber Towers"] = 25,
            ["Financial District"] = 5, ["Raheja IT Park"] = 20, ["Wipro Campus"] = 10
        },
        ["Manikonda"] = new Dictionary<string, int>
        {
            ["Mindspace"] = 20, ["DLF Cyber City"] = 15, ["Cyber Towers"] = 20,
            ["Financial District"] = 15, ["Raheja IT Park"] = 20, ["Wipro Campus"] = 10
        }
    };
}

public class ITPartInfo
{
    public string Name { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string[] Companies { get; set; } = Array.Empty<string>();
    public string NearestMetro { get; set; } = string.Empty;
}
