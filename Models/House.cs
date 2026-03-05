namespace HyderabadHouseAgent.Models;

/// <summary>
/// Represents a house/property listing in Hyderabad
/// </summary>
public class House
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string Builder { get; set; } = string.Empty;
    public bool IsFamousBuilder { get; set; }
    public int Bedrooms { get; set; }
    public int SquareFeet { get; set; }
    public decimal MonthlyRent { get; set; }
    public decimal PricePerSqFt { get; set; }
    public List<string> NearbyPlaces { get; set; } = new();
    public string PropertyType { get; set; } = string.Empty; // Apartment, Villa, Independent House
    public List<string> Amenities { get; set; } = new();
    public string Description { get; set; } = string.Empty;
    
    // New properties for skills
    public bool IsPetFriendly { get; set; }
    public List<string> NearbySchools { get; set; } = new();
    public List<string> NearbyITParks { get; set; } = new();
    public Dictionary<string, int> CommuteTimeMinutes { get; set; } = new(); // IT Park -> Minutes

    public override string ToString()
    {
        var petStatus = IsPetFriendly ? "🐕 Pet Friendly: Yes" : "🚫 Pet Friendly: No";
        var schoolsSection = NearbySchools.Any() 
            ? $"\n        🏫 Nearby Schools:\n           {string.Join("\n           ", NearbySchools.Select(s => $"• {s}"))}"
            : "";
        var itParksSection = NearbyITParks.Any()
            ? $"\n        🏢 Nearby IT Parks:\n           {string.Join("\n           ", NearbyITParks.Select(p => $"• {p}"))}"
            : "";
            
        return $"""
        ═══════════════════════════════════════════════════════════
        🏠 {Name}
        ═══════════════════════════════════════════════════════════
        📍 Area: {Area}
        🏗️  Builder: {Builder} {(IsFamousBuilder ? "(Famous Builder ⭐)" : "")}
        🛏️  Bedrooms: {Bedrooms} BHK
        📐 Size: {SquareFeet:N0} sq.ft
        💰 Monthly Rent: ₹{MonthlyRent:N0}
        📊 Price/sq.ft: ₹{PricePerSqFt:N0}
        🏢 Type: {PropertyType}
        {petStatus}
        
        📌 Nearby Places:
           {string.Join("\n           ", NearbyPlaces.Select(p => $"• {p}"))}
        {schoolsSection}{itParksSection}
        
        ✨ Amenities:
           {string.Join("\n           ", Amenities.Select(a => $"• {a}"))}
        
        📝 Description: {Description}
        ═══════════════════════════════════════════════════════════
        """;
    }

    public string ToShortString()
    {
        var petIcon = IsPetFriendly ? " 🐕" : "";
        return $"{Bedrooms}BHK in {Area} | ₹{MonthlyRent:N0}/month | {SquareFeet:N0} sq.ft | {Builder}{petIcon}";
    }
}
