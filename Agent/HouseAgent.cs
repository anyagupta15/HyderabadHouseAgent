using HyderabadHouseAgent.Data;
using HyderabadHouseAgent.Models;
using HyderabadHouseAgent.Skills;
using System.Text.RegularExpressions;

namespace HyderabadHouseAgent.Agent;

/// <summary>
/// Conversational agent for finding houses in Hyderabad
/// </summary>
public class HouseAgent
{
    private readonly List<House> _houses;
    private readonly List<string> _areas;
    private readonly List<string> _builders;
    private readonly SkillManager _skillManager;
    private House? _lastViewedHouse;
    private List<House>? _lastSearchResults;

    public HouseAgent()
    {
        _houses = HyderabadHouses.GetAllHouses();
        _areas = HyderabadHouses.GetAllAreas();
        _builders = HyderabadHouses.GetAllBuilders();
        _skillManager = new SkillManager();
    }

    /// <summary>
    /// Process user input and return a response
    /// </summary>
    public string ProcessQuery(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return "Please ask me something about houses in Hyderabad!";

        input = input.ToLower().Trim();

        // Greeting patterns
        if (IsGreeting(input))
            return GetGreetingResponse();

        // Help patterns
        if (IsHelpRequest(input))
            return GetHelpResponse();

        // Skills help
        if (input.Contains("skill"))
            return _skillManager.GetSkillsHelp();

        // Exit patterns
        if (IsExitRequest(input))
            return "exit";

        // Try skills first (Pet Friendly, School Finder, Commute Calculator)
        var skillResult = _skillManager.TryExecuteSkill(input, _houses);
        if (skillResult != null)
        {
            _lastSearchResults = skillResult.Houses;
            return skillResult.Message;
        }

        // Area-specific queries
        var areaMatch = FindAreaInQuery(input);
        if (areaMatch != null)
        {
            if (ContainsRentKeyword(input))
                return GetRentInfoByArea(areaMatch);
            if (ContainsPricePerSqFtKeyword(input))
                return GetPricePerSqFtByArea(areaMatch);
            if (ContainsBedroomKeyword(input, out int beds))
                return GetHousesByAreaAndBedrooms(areaMatch, beds);
            if (ContainsNearbyKeyword(input))
                return GetNearbyPlacesByArea(areaMatch);
            return GetHousesByArea(areaMatch);
        }

        // Builder queries
        if (ContainsBuilderKeyword(input))
        {
            if (input.Contains("famous") || input.Contains("top") || input.Contains("best"))
                return GetFamousBuildersInfo();
            var builderMatch = FindBuilderInQuery(input);
            if (builderMatch != null)
                return GetHousesByBuilder(builderMatch);
            return GetAllBuildersInfo();
        }

        // Bedroom-specific queries
        if (ContainsBedroomKeyword(input, out int bedrooms))
            return GetHousesByBedrooms(bedrooms);

        // Rent queries
        if (ContainsRentKeyword(input))
        {
            if (ContainsBudgetRange(input, out decimal minRent, out decimal maxRent))
                return GetHousesByRentRange(minRent, maxRent);
            if (input.Contains("cheap") || input.Contains("affordable") || input.Contains("low"))
                return GetAffordableHouses();
            if (input.Contains("luxury") || input.Contains("expensive") || input.Contains("premium"))
                return GetLuxuryHouses();
            return GetRentOverview();
        }

        // Price per sq ft queries
        if (ContainsPricePerSqFtKeyword(input))
            return GetPricePerSqFtOverview();

        // Property type queries
        if (input.Contains("villa"))
            return GetVillas();
        if (input.Contains("apartment"))
            return GetApartments();

        // Best/top houses
        if (input.Contains("best") || input.Contains("top") || input.Contains("recommend"))
            return GetRecommendedHouses();

        // All houses
        if (input.Contains("all") && (input.Contains("house") || input.Contains("properties") || input.Contains("listing")))
            return GetAllHousesOverview();

        // Specific house by number
        if (TryGetHouseNumber(input, out int houseNumber))
            return GetHouseDetails(houseNumber);

        // Areas list
        if (input.Contains("area") || input.Contains("location") || input.Contains("places"))
            return GetAllAreasInfo();

        // Compare houses
        if (input.Contains("compare"))
            return CompareHouses();

        // Default response
        return GetDefaultResponse();
    }

    #region Pattern Detection Methods

    private bool IsGreeting(string input)
    {
        string[] greetings = { "hello", "hey", "good morning", "good afternoon", "good evening", "namaste", "hola" };
        // Check for exact "hi" as a standalone word, not part of other words like "hitech"
        bool isHi = Regex.IsMatch(input, @"\bhi\b") && !input.Contains("hitech") && !input.Contains("hit");
        return isHi || greetings.Any(g => input.Contains(g)) || (input.Length < 5 && !Regex.IsMatch(input, @"\d"));
    }

    private bool IsHelpRequest(string input)
    {
        return input.Contains("help") || input.Contains("what can you do") || input.Contains("how to use");
    }

    private bool IsExitRequest(string input)
    {
        string[] exitWords = { "exit", "quit", "bye", "goodbye", "close", "end" };
        return exitWords.Any(e => input == e || input.StartsWith(e + " "));
    }

    private string? FindAreaInQuery(string input)
    {
        foreach (var area in _areas)
        {
            if (input.Contains(area.ToLower()))
                return area;
        }
        // Check for common abbreviations
        if (input.Contains("hitec") || input.Contains("hi-tech"))
            return "Hitech City";
        if (input.Contains("fin dist") || input.Contains("financial"))
            return "Financial District";
        return null;
    }

    private string? FindBuilderInQuery(string input)
    {
        foreach (var builder in _builders)
        {
            if (input.Contains(builder.ToLower()))
                return builder;
        }
        // Check for partial matches
        if (input.Contains("prestige")) return "Prestige Group";
        if (input.Contains("my home")) return "My Home Group";
        if (input.Contains("aparna")) return "Aparna Constructions";
        if (input.Contains("lodha")) return "Lodha Group";
        if (input.Contains("salarpuria")) return "Salarpuria Sattva";
        if (input.Contains("brigade")) return "Brigade Group";
        return null;
    }

    private bool ContainsRentKeyword(string input)
    {
        string[] keywords = { "rent", "price", "cost", "monthly", "budget" };
        return keywords.Any(k => input.Contains(k));
    }

    private bool ContainsPricePerSqFtKeyword(string input)
    {
        return input.Contains("sq ft") || input.Contains("square feet") || input.Contains("sqft") ||
               input.Contains("per feet") || input.Contains("rate");
    }

    private bool ContainsBedroomKeyword(string input, out int bedrooms)
    {
        bedrooms = 0;
        var match = Regex.Match(input, @"(\d+)\s*(?:bhk|bedroom|bed|br)");
        if (match.Success)
        {
            bedrooms = int.Parse(match.Groups[1].Value);
            return true;
        }
        return false;
    }

    private bool ContainsNearbyKeyword(string input)
    {
        return input.Contains("nearby") || input.Contains("near") || input.Contains("close to") ||
               input.Contains("around") || input.Contains("what is near");
    }

    private bool ContainsBuilderKeyword(string input)
    {
        return input.Contains("builder") || input.Contains("developer") || input.Contains("construction");
    }

    private bool ContainsBudgetRange(string input, out decimal minRent, out decimal maxRent)
    {
        minRent = 0;
        maxRent = decimal.MaxValue;

        // Pattern: between X and Y
        var rangeMatch = Regex.Match(input, @"between\s*(\d+)k?\s*(?:and|to|-)\s*(\d+)k?");
        if (rangeMatch.Success)
        {
            minRent = ParseAmount(rangeMatch.Groups[1].Value);
            maxRent = ParseAmount(rangeMatch.Groups[2].Value);
            return true;
        }

        // Pattern: under/below X
        var underMatch = Regex.Match(input, @"(?:under|below|less than|max)\s*(\d+)k?");
        if (underMatch.Success)
        {
            maxRent = ParseAmount(underMatch.Groups[1].Value);
            return true;
        }

        // Pattern: above/over X
        var overMatch = Regex.Match(input, @"(?:above|over|more than|min|atleast)\s*(\d+)k?");
        if (overMatch.Success)
        {
            minRent = ParseAmount(overMatch.Groups[1].Value);
            return true;
        }

        return false;
    }

    private decimal ParseAmount(string value)
    {
        var amount = decimal.Parse(value);
        if (amount < 1000) // Assume it's in thousands (e.g., "30k" or just "30")
            amount *= 1000;
        return amount;
    }

    private bool TryGetHouseNumber(string input, out int number)
    {
        number = 0;
        var match = Regex.Match(input, @"(?:number|#|house|property|show)\s*(\d+)");
        if (match.Success)
        {
            number = int.Parse(match.Groups[1].Value);
            return true;
        }
        return false;
    }

    #endregion

    #region Response Generation Methods

    private string GetGreetingResponse()
    {
        return """
        
        🏠 Welcome to the Hyderabad House Finder Agent! 🏠
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        
        I can help you find the perfect house in Hyderabad!
        
        Ask me about:
        • Houses in specific areas (Gachibowli, Hitech City, Banjara Hills, etc.)
        • Rent prices and budget options
        • Number of bedrooms (2BHK, 3BHK, etc.)
        • Famous builders
        • Nearby places and amenities
        • Price per square foot
        
        Type 'help' for more options or just ask your question!
        
        """;
    }

    private string GetHelpResponse()
    {
        return $"""
        
        📋 HELP - How to use Hyderabad House Finder
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        
        Here are some example questions you can ask:
        
        🏘️ BY AREA:
           • "Show houses in Gachibowli"
           • "What's available in Hitech City?"
           • "Rent prices in Banjara Hills"
        
        💰 BY BUDGET:
           • "Houses under 30000 rent"
           • "Budget between 20k and 40k"
           • "Affordable houses"
           • "Luxury properties"
        
        🛏️ BY BEDROOMS:
           • "Show 3BHK apartments"
           • "2 bedroom houses"
           • "3BHK in Kondapur"
        
        🏗️ BY BUILDER:
           • "Famous builders"
           • "Houses by Prestige"
           • "My Home properties"
        
        � PET-FRIENDLY (Skill):
           • "Pet friendly houses"
           • "I have a dog, which apartments allow pets?"
           • "Pet friendly 3BHK"
        
        🏫 SCHOOLS (Skill):
           • "Houses near good schools"
           • "3BHK near DPS"
           • "Close to international schools"
        
        🚗 COMMUTE (Skill):
           • "Houses near Microsoft"
           • "30 minutes from Mindspace"
           • "Close to DLF Cyber City"
        
        📍 NEARBY PLACES:
           • "What's near Gachibowli houses?"
           • "Nearby places in Hitech City"
        
        📊 PRICE INFO:
           • "Price per sq ft"
           • "Rate in Financial District"
        
        📋 GENERAL:
           • "Show all areas"
           • "Best houses"
           • "Compare properties"
           • "Show house #5" (for details)
           • "skills" (see available skills)
        
        Available Areas: {string.Join(", ", _areas)}
        
        Type 'exit' to quit.
        
        """;
    }

    private string GetHousesByArea(string area)
    {
        var houses = _houses.Where(h => h.Area.Equals(area, StringComparison.OrdinalIgnoreCase)).ToList();
        _lastSearchResults = houses;

        if (!houses.Any())
            return $"No houses found in {area}.";

        var response = $"""
        
        🏘️ Houses in {area}
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        Found {houses.Count} properties:
        
        """;

        foreach (var house in houses)
        {
            response += $"  #{house.Id}. {house.ToShortString()}\n";
        }

        response += $"\n💡 Tip: Say 'show house #{houses.First().Id}' for full details\n";
        return response;
    }

    private string GetRentInfoByArea(string area)
    {
        var houses = _houses.Where(h => h.Area.Equals(area, StringComparison.OrdinalIgnoreCase)).ToList();

        if (!houses.Any())
            return $"No houses found in {area}.";

        var minRent = houses.Min(h => h.MonthlyRent);
        var maxRent = houses.Max(h => h.MonthlyRent);
        var avgRent = houses.Average(h => h.MonthlyRent);

        return $"""
        
        💰 Rent Information for {area}
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        
        📊 Rent Range: ₹{minRent:N0} - ₹{maxRent:N0} per month
        📈 Average Rent: ₹{avgRent:N0} per month
        🏠 Properties Available: {houses.Count}
        
        Breakdown by bedrooms:
        {GetRentBreakdownByBedrooms(houses)}
        
        """;
    }

    private string GetRentBreakdownByBedrooms(List<House> houses)
    {
        var grouped = houses.GroupBy(h => h.Bedrooms).OrderBy(g => g.Key);
        var result = "";
        foreach (var group in grouped)
        {
            var avg = group.Average(h => h.MonthlyRent);
            result += $"   • {group.Key}BHK: ₹{group.Min(h => h.MonthlyRent):N0} - ₹{group.Max(h => h.MonthlyRent):N0} (Avg: ₹{avg:N0})\n";
        }
        return result;
    }

    private string GetPricePerSqFtByArea(string area)
    {
        var houses = _houses.Where(h => h.Area.Equals(area, StringComparison.OrdinalIgnoreCase)).ToList();

        if (!houses.Any())
            return $"No houses found in {area}.";

        var minRate = houses.Min(h => h.PricePerSqFt);
        var maxRate = houses.Max(h => h.PricePerSqFt);
        var avgRate = houses.Average(h => h.PricePerSqFt);

        return $"""
        
        📐 Price per Sq.Ft in {area}
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        
        📊 Rate Range: ₹{minRate:N0} - ₹{maxRate:N0} per sq.ft
        📈 Average Rate: ₹{avgRate:N0} per sq.ft
        
        Properties:
        {string.Join("\n", houses.Select(h => $"   • {h.Name}: ₹{h.PricePerSqFt:N0}/sq.ft ({h.Bedrooms}BHK, {h.SquareFeet:N0} sq.ft)"))}
        
        """;
    }

    private string GetHousesByAreaAndBedrooms(string area, int bedrooms)
    {
        var houses = _houses.Where(h =>
            h.Area.Equals(area, StringComparison.OrdinalIgnoreCase) &&
            h.Bedrooms == bedrooms).ToList();
        _lastSearchResults = houses;

        if (!houses.Any())
            return $"No {bedrooms}BHK houses found in {area}.";

        var response = $"""
        
        🏘️ {bedrooms}BHK Houses in {area}
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        Found {houses.Count} properties:
        
        """;

        foreach (var house in houses)
        {
            response += $"  #{house.Id}. {house.Name}\n";
            response += $"      💰 ₹{house.MonthlyRent:N0}/month | 📐 {house.SquareFeet:N0} sq.ft | 🏗️ {house.Builder}\n\n";
        }

        return response;
    }

    private string GetNearbyPlacesByArea(string area)
    {
        var houses = _houses.Where(h => h.Area.Equals(area, StringComparison.OrdinalIgnoreCase)).ToList();

        if (!houses.Any())
            return $"No houses found in {area}.";

        var allNearby = houses.SelectMany(h => h.NearbyPlaces).Distinct().ToList();

        return $"""
        
        📍 Nearby Places in {area}
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        
        Key landmarks and amenities near properties in {area}:
        
        {string.Join("\n", allNearby.Select(p => $"   • {p}"))}
        
        🏠 Properties available: {houses.Count}
        
        """;
    }

    private string GetHousesByBedrooms(int bedrooms)
    {
        var houses = _houses.Where(h => h.Bedrooms == bedrooms).ToList();
        _lastSearchResults = houses;

        if (!houses.Any())
            return $"No {bedrooms}BHK houses found.";

        var response = $"""
        
        🛏️ All {bedrooms}BHK Houses in Hyderabad
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        Found {houses.Count} properties:
        
        """;

        foreach (var house in houses.OrderBy(h => h.MonthlyRent))
        {
            response += $"  #{house.Id}. {house.ToShortString()}\n";
        }

        return response;
    }

    private string GetHousesByRentRange(decimal minRent, decimal maxRent)
    {
        var houses = _houses.Where(h =>
            h.MonthlyRent >= minRent && h.MonthlyRent <= maxRent)
            .OrderBy(h => h.MonthlyRent).ToList();
        _lastSearchResults = houses;

        if (!houses.Any())
            return $"No houses found in the rent range ₹{minRent:N0} - ₹{maxRent:N0}.";

        var response = $"""
        
        💰 Houses with Rent ₹{minRent:N0} - ₹{maxRent:N0}
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        Found {houses.Count} properties:
        
        """;

        foreach (var house in houses)
        {
            response += $"  #{house.Id}. {house.ToShortString()}\n";
        }

        return response;
    }

    private string GetAffordableHouses()
    {
        var houses = _houses.OrderBy(h => h.MonthlyRent).Take(5).ToList();
        _lastSearchResults = houses;

        var response = """
        
        💸 Most Affordable Houses in Hyderabad
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        Top 5 budget-friendly options:
        
        """;

        foreach (var house in houses)
        {
            response += $"  #{house.Id}. {house.ToShortString()}\n";
        }

        return response;
    }

    private string GetLuxuryHouses()
    {
        var houses = _houses.OrderByDescending(h => h.MonthlyRent).Take(5).ToList();
        _lastSearchResults = houses;

        var response = """
        
        👑 Premium Luxury Houses in Hyderabad
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        Top 5 premium properties:
        
        """;

        foreach (var house in houses)
        {
            response += $"  #{house.Id}. {house.ToShortString()}\n";
        }

        return response;
    }

    private string GetRentOverview()
    {
        var byArea = _houses.GroupBy(h => h.Area)
            .Select(g => new { Area = g.Key, AvgRent = g.Average(h => h.MonthlyRent) })
            .OrderBy(x => x.AvgRent);

        var response = """
        
        💰 Rent Overview - Hyderabad
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        Average monthly rent by area:
        
        """;

        foreach (var area in byArea)
        {
            response += $"   {area.Area,-20} ₹{area.AvgRent:N0}\n";
        }

        response += $"""
        
        📊 Overall Statistics:
           • Lowest Rent: ₹{_houses.Min(h => h.MonthlyRent):N0} (Uppal)
           • Highest Rent: ₹{_houses.Max(h => h.MonthlyRent):N0} (Jubilee Hills)
           • Average Rent: ₹{_houses.Average(h => h.MonthlyRent):N0}
        
        💡 Ask about specific areas or budget range for detailed options!
        
        """;

        return response;
    }

    private string GetPricePerSqFtOverview()
    {
        var byArea = _houses.GroupBy(h => h.Area)
            .Select(g => new { Area = g.Key, AvgRate = g.Average(h => h.PricePerSqFt) })
            .OrderByDescending(x => x.AvgRate);

        var response = """
        
        📐 Price per Sq.Ft Overview - Hyderabad
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        Average rate by area (₹/sq.ft):
        
        """;

        foreach (var area in byArea)
        {
            var bar = new string('█', (int)(area.AvgRate));
            response += $"   {area.Area,-20} ₹{area.AvgRate:N0}  {bar}\n";
        }

        response += $"""
        
        📊 Overall Statistics:
           • Lowest Rate: ₹{_houses.Min(h => h.PricePerSqFt):N0}/sq.ft
           • Highest Rate: ₹{_houses.Max(h => h.PricePerSqFt):N0}/sq.ft
           • Average Rate: ₹{_houses.Average(h => h.PricePerSqFt):N0}/sq.ft
        
        """;

        return response;
    }

    private string GetVillas()
    {
        var villas = _houses.Where(h => h.PropertyType == "Villa").ToList();
        _lastSearchResults = villas;

        var response = """
        
        🏡 Villas in Hyderabad
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        
        """;

        foreach (var villa in villas.OrderBy(h => h.MonthlyRent))
        {
            response += $"  #{villa.Id}. {villa.Name} - {villa.Area}\n";
            response += $"      {villa.Bedrooms}BHK | {villa.SquareFeet:N0} sq.ft | ₹{villa.MonthlyRent:N0}/month | {villa.Builder}\n\n";
        }

        return response;
    }

    private string GetApartments()
    {
        var apartments = _houses.Where(h => h.PropertyType == "Apartment").ToList();
        _lastSearchResults = apartments;

        return $"""
        
        🏢 Apartments in Hyderabad
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        Found {apartments.Count} apartments across Hyderabad.
        
        By Budget:
        💸 Budget (Under ₹25K): {apartments.Count(a => a.MonthlyRent < 25000)} options
        💰 Mid-Range (₹25K-50K): {apartments.Count(a => a.MonthlyRent >= 25000 && a.MonthlyRent <= 50000)} options
        👑 Premium (Above ₹50K): {apartments.Count(a => a.MonthlyRent > 50000)} options
        
        💡 Ask for specific budget range or area for detailed listings!
        
        """;
    }

    private string GetFamousBuildersInfo()
    {
        var famousBuilders = _houses
            .Where(h => h.IsFamousBuilder)
            .GroupBy(h => h.Builder)
            .Select(g => new
            {
                Builder = g.Key,
                Count = g.Count(),
                Areas = string.Join(", ", g.Select(h => h.Area).Distinct()),
                AvgRent = g.Average(h => h.MonthlyRent)
            })
            .OrderByDescending(b => b.Count);

        var response = """
        
        ⭐ Famous Builders in Hyderabad
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        Top developers with properties in our listing:
        
        """;

        foreach (var builder in famousBuilders)
        {
            response += $"""
            
            🏗️ {builder.Builder}
               Properties: {builder.Count}
               Areas: {builder.Areas}
               Avg Rent: ₹{builder.AvgRent:N0}/month
            
            """;
        }

        return response;
    }

    private string GetHousesByBuilder(string builder)
    {
        var houses = _houses.Where(h =>
            h.Builder.Contains(builder, StringComparison.OrdinalIgnoreCase)).ToList();
        _lastSearchResults = houses;

        if (!houses.Any())
            return $"No properties found by {builder}.";

        var response = $"""
        
        🏗️ Properties by {houses.First().Builder}
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        
        """;

        foreach (var house in houses.OrderBy(h => h.MonthlyRent))
        {
            response += $"  #{house.Id}. {house.Name} - {house.Area}\n";
            response += $"      {house.Bedrooms}BHK | {house.SquareFeet:N0} sq.ft | ₹{house.MonthlyRent:N0}/month\n\n";
        }

        return response;
    }

    private string GetAllBuildersInfo()
    {
        var builders = _houses
            .GroupBy(h => h.Builder)
            .OrderByDescending(g => g.Count());

        var response = """
        
        🏗️ All Builders in Hyderabad
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        
        """;

        foreach (var group in builders)
        {
            var isFamous = group.First().IsFamousBuilder ? " ⭐" : "";
            response += $"   • {group.Key}{isFamous} ({group.Count()} properties)\n";
        }

        response += "\n💡 Ask about specific builder for their properties!\n";
        return response;
    }

    private string GetRecommendedHouses()
    {
        // Recommend based on combination of factors
        var recommended = _houses
            .Where(h => h.IsFamousBuilder)
            .OrderByDescending(h => h.Amenities.Count)
            .ThenBy(h => h.PricePerSqFt)
            .Take(5)
            .ToList();
        _lastSearchResults = recommended;

        var response = """
        
        ⭐ Top Recommended Houses in Hyderabad
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        Best value properties from famous builders:
        
        """;

        int rank = 1;
        foreach (var house in recommended)
        {
            response += $"""
            
            {rank}. {house.Name} - {house.Area}
               🛏️ {house.Bedrooms}BHK | 📐 {house.SquareFeet:N0} sq.ft | 💰 ₹{house.MonthlyRent:N0}/month
               🏗️ {house.Builder} | ✨ {house.Amenities.Count} amenities
            
            """;
            rank++;
        }

        response += "\n💡 Say 'show house #X' for complete details!\n";
        return response;
    }

    private string GetAllHousesOverview()
    {
        return $"""
        
        📊 Hyderabad Property Overview
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        
        Total Properties: {_houses.Count}
        
        By Type:
           • Apartments: {_houses.Count(h => h.PropertyType == "Apartment")}
           • Villas: {_houses.Count(h => h.PropertyType == "Villa")}
        
        By Bedrooms:
        {string.Join("\n", _houses.GroupBy(h => h.Bedrooms).OrderBy(g => g.Key).Select(g => $"   • {g.Key}BHK: {g.Count()} properties"))}
        
        By Area:
        {string.Join("\n", _houses.GroupBy(h => h.Area).OrderBy(g => g.Key).Select(g => $"   • {g.Key}: {g.Count()} properties"))}
        
        Price Range: ₹{_houses.Min(h => h.MonthlyRent):N0} - ₹{_houses.Max(h => h.MonthlyRent):N0}/month
        
        💡 Ask about specific area, budget, or bedrooms for detailed listings!
        
        """;
    }

    private string GetHouseDetails(int id)
    {
        var house = _houses.FirstOrDefault(h => h.Id == id);
        if (house == null)
            return $"No house found with ID #{id}. Valid IDs are 1-{_houses.Count}.";

        _lastViewedHouse = house;
        return house.ToString();
    }

    private string GetAllAreasInfo()
    {
        var areaInfo = _houses.GroupBy(h => h.Area)
            .Select(g => new
            {
                Area = g.Key,
                Count = g.Count(),
                MinRent = g.Min(h => h.MonthlyRent),
                MaxRent = g.Max(h => h.MonthlyRent)
            })
            .OrderBy(a => a.Area);

        var response = """
        
        📍 Areas in Hyderabad
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        
        """;

        foreach (var area in areaInfo)
        {
            response += $"   • {area.Area}: {area.Count} properties (₹{area.MinRent:N0} - ₹{area.MaxRent:N0})\n";
        }

        response += "\n💡 Ask about any area for detailed listings!\n";
        return response;
    }

    private string CompareHouses()
    {
        if (_lastSearchResults == null || _lastSearchResults.Count < 2)
        {
            return """
            
            🔄 Compare Properties
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            
            First, search for houses (by area, bedrooms, or budget)
            and then I can compare them for you!
            
            Example: "Show houses in Gachibowli" then "compare"
            
            """;
        }

        var houses = _lastSearchResults.Take(4).ToList();

        var response = """
        
        🔄 Property Comparison
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        
        """;

        response += $"{"Property",-25} {"Rent",-12} {"Size",-10} {"₹/sqft",-8} {"BHK",-5}\n";
        response += new string('-', 65) + "\n";

        foreach (var h in houses)
        {
            var name = h.Name.Length > 23 ? h.Name[..20] + "..." : h.Name;
            response += $"{name,-25} ₹{h.MonthlyRent,-10:N0} {h.SquareFeet,-8:N0} ₹{h.PricePerSqFt,-6:N0} {h.Bedrooms}BHK\n";
        }

        // Add recommendation
        var bestValue = houses.OrderBy(h => h.PricePerSqFt).First();
        var mostSpace = houses.OrderByDescending(h => h.SquareFeet).First();

        response += $"""
        
        
        💡 Quick Analysis:
           • Best Value (lowest ₹/sqft): {bestValue.Name}
           • Most Space: {mostSpace.Name} ({mostSpace.SquareFeet:N0} sq.ft)
        
        """;

        return response;
    }

    private string GetDefaultResponse()
    {
        return """
        
        🤔 I'm not sure what you're looking for.
        
        Try asking about:
        • Houses in a specific area (e.g., "houses in Gachibowli")
        • Budget options (e.g., "houses under 30k rent")
        • Bedrooms (e.g., "3BHK apartments")
        • Builders (e.g., "famous builders")
        • Price info (e.g., "price per sq ft")
        
        Type 'help' for more examples or 'areas' to see all locations!
        
        """;
    }

    #endregion
}
