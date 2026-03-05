using HyderabadHouseAgent.Models;
using System.Text.RegularExpressions;

namespace HyderabadHouseAgent.Skills.PetFriendlySkill;

/// <summary>
/// Skill to find pet-friendly properties in Hyderabad
/// </summary>
public class PetFriendlySkill : ISkill
{
    public string Name => "Pet Friendly Finder";
    public string Description => "Find properties that allow pets";

    // Pet-related keywords for detection
    private static readonly string[] PetKeywords = 
    {
        "pet", "pets", "dog", "dogs", "puppy", "puppies",
        "cat", "cats", "kitten", "kittens", "animal", "animals",
        "pet friendly", "pet-friendly", "allow pet", "allows pet"
    };

    /// <summary>
    /// Check if the query is related to pets
    /// </summary>
    public bool CanHandle(string query)
    {
        var lowerQuery = query.ToLower();
        return PetKeywords.Any(keyword => lowerQuery.Contains(keyword));
    }

    /// <summary>
    /// Process pet-related query and return filtered results
    /// </summary>
    public SkillResult Execute(string query, List<House> houses)
    {
        var lowerQuery = query.ToLower();
        var petFriendlyHouses = houses.Where(h => h.IsPetFriendly).ToList();

        // Check if looking for specific bedrooms
        var bedroomMatch = Regex.Match(lowerQuery, @"(\d+)\s*(?:bhk|bedroom|bed)");
        if (bedroomMatch.Success)
        {
            var bedrooms = int.Parse(bedroomMatch.Groups[1].Value);
            petFriendlyHouses = petFriendlyHouses.Where(h => h.Bedrooms == bedrooms).ToList();
        }

        // Check if looking for specific area
        var areaKeywords = new[] { "gachibowli", "hitech city", "kondapur", "banjara hills", 
            "jubilee hills", "madhapur", "kukatpally", "miyapur", "financial district", 
            "begumpet", "manikonda", "secunderabad", "uppal" };
        
        foreach (var area in areaKeywords)
        {
            if (lowerQuery.Contains(area))
            {
                petFriendlyHouses = petFriendlyHouses
                    .Where(h => h.Area.ToLower().Contains(area))
                    .ToList();
                break;
            }
        }

        return new SkillResult
        {
            Success = true,
            Houses = petFriendlyHouses,
            Message = FormatResponse(petFriendlyHouses),
            SkillUsed = Name
        };
    }

    private string FormatResponse(List<House> houses)
    {
        if (!houses.Any())
        {
            return """
            
            🐕 Pet Friendly Properties
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            
            Sorry, no pet-friendly properties match your criteria.
            
            💡 Tips for pet owners in Hyderabad:
               • Gated communities are usually more pet-friendly
               • Villas and independent houses have fewer restrictions
               • Try searching in Jubilee Hills or Kondapur
            
            """;
        }

        var response = $"""
        
        🐕 Pet Friendly Properties in Hyderabad
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        Found {houses.Count} pet-friendly properties:
        
        """;

        foreach (var house in houses.OrderBy(h => h.MonthlyRent))
        {
            var petAmenities = house.Amenities
                .Where(a => a.ToLower().Contains("pet") || 
                           a.ToLower().Contains("garden") || 
                           a.ToLower().Contains("park"))
                .ToList();
            
            var amenityNote = petAmenities.Any() 
                ? $" | 🌳 {string.Join(", ", petAmenities)}" 
                : "";

            response += $"  #{house.Id}. {house.Name} - {house.Area}\n";
            response += $"      🛏️ {house.Bedrooms}BHK | 💰 ₹{house.MonthlyRent:N0}/month | 📐 {house.SquareFeet:N0} sq.ft{amenityNote}\n\n";
        }

        response += """
        
        🐾 Pet Owner Tips:
           • Always confirm pet deposit amount with landlord
           • Check for nearby veterinary clinics
           • Verify if there are breed/size restrictions
        
        💡 Say 'show house #X' for full property details!
        
        """;

        return response;
    }
}

/// <summary>
/// Pet-friendly data for Hyderabad areas
/// </summary>
public static class PetFriendlyData
{
    /// <summary>
    /// Areas ranked by pet-friendliness
    /// </summary>
    public static Dictionary<string, PetAreaInfo> AreaPetInfo = new()
    {
        ["Jubilee Hills"] = new PetAreaInfo 
        { 
            Rating = 5, 
            Description = "Excellent for pets - many villas with yards",
            NearbyVets = new[] { "Apollo Pet Hospital - Road No. 36", "Care Vets - Road No. 10" }
        },
        ["Banjara Hills"] = new PetAreaInfo 
        { 
            Rating = 5, 
            Description = "Premium area with spacious independent houses",
            NearbyVets = new[] { "Cessna Pet Clinic - Road No. 12", "Pet Care Clinic - Road No. 3" }
        },
        ["Gachibowli"] = new PetAreaInfo 
        { 
            Rating = 4, 
            Description = "Many gated communities allow pets",
            NearbyVets = new[] { "VetCare Gachibowli", "Happy Paws - Nanakramguda" }
        },
        ["Kondapur"] = new PetAreaInfo 
        { 
            Rating = 4, 
            Description = "Family-friendly societies, generally pet-accepting",
            NearbyVets = new[] { "Kondapur Pet Clinic", "Dr. Pets - Kothaguda" }
        },
        ["Financial District"] = new PetAreaInfo 
        { 
            Rating = 3, 
            Description = "Modern apartments, policies vary by society",
            NearbyVets = new[] { "Nanakramguda Pet Hospital" }
        },
        ["Hitech City"] = new PetAreaInfo 
        { 
            Rating = 3, 
            Description = "Mixed policies, check individual societies",
            NearbyVets = new[] { "Madhapur Vet Clinic", "Hitech Pet Care" }
        },
        ["Kukatpally"] = new PetAreaInfo 
        { 
            Rating = 2, 
            Description = "Densely populated, fewer pet-friendly options",
            NearbyVets = new[] { "KPHB Vet Clinic", "Pet Planet - Kukatpally" }
        }
    };
}

public class PetAreaInfo
{
    public int Rating { get; set; } // 1-5 stars
    public string Description { get; set; } = string.Empty;
    public string[] NearbyVets { get; set; } = Array.Empty<string>();
}
