using HyderabadHouseAgent.Models;
using System.Text.RegularExpressions;

namespace HyderabadHouseAgent.Skills.SchoolFinderSkill;

/// <summary>
/// Skill to find properties near schools in Hyderabad
/// </summary>
public class SchoolFinderSkill : ISkill
{
    public string Name => "School Finder";
    public string Description => "Find properties near top schools for families";

    // School-related keywords for detection
    private static readonly string[] SchoolKeywords = 
    {
        "school", "schools", "education", "educational",
        "kids", "children", "child", "family", "families",
        "dps", "oakridge", "chirec", "meridian", "glendale",
        "cbse", "icse", "ib", "international school",
        "near school", "close to school"
    };

    /// <summary>
    /// Check if the query is related to schools
    /// </summary>
    public bool CanHandle(string query)
    {
        var lowerQuery = query.ToLower();
        return SchoolKeywords.Any(keyword => lowerQuery.Contains(keyword));
    }

    /// <summary>
    /// Process school-related query and return filtered results
    /// </summary>
    public SkillResult Execute(string query, List<House> houses)
    {
        var lowerQuery = query.ToLower();
        
        // Filter houses with nearby schools
        var housesNearSchools = houses
            .Where(h => h.NearbySchools.Any())
            .ToList();

        // Check for specific school name
        var specificSchool = FindSpecificSchool(lowerQuery);
        if (specificSchool != null)
        {
            housesNearSchools = housesNearSchools
                .Where(h => h.NearbySchools.Any(s => s.ToLower().Contains(specificSchool.ToLower())))
                .ToList();
        }

        // Check for school board type
        var boardType = FindBoardType(lowerQuery);
        if (boardType != null)
        {
            housesNearSchools = housesNearSchools
                .Where(h => h.NearbySchools.Any(s => s.ToLower().Contains(boardType.ToLower())))
                .ToList();
        }

        // Check if looking for specific bedrooms
        var bedroomMatch = Regex.Match(lowerQuery, @"(\d+)\s*(?:bhk|bedroom|bed)");
        if (bedroomMatch.Success)
        {
            var bedrooms = int.Parse(bedroomMatch.Groups[1].Value);
            housesNearSchools = housesNearSchools.Where(h => h.Bedrooms == bedrooms).ToList();
        }

        // Check for specific area
        foreach (var area in SchoolData.AreaSchoolInfo.Keys)
        {
            if (lowerQuery.Contains(area.ToLower()))
            {
                housesNearSchools = housesNearSchools
                    .Where(h => h.Area.Equals(area, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                break;
            }
        }

        return new SkillResult
        {
            Success = true,
            Houses = housesNearSchools,
            Message = FormatResponse(housesNearSchools, specificSchool, boardType),
            SkillUsed = Name
        };
    }

    private string? FindSpecificSchool(string query)
    {
        var schools = new[] { "oakridge", "dps", "chirec", "meridian", "glendale", "isb", "ish", "silver oaks", "dav", "bhavan" };
        return schools.FirstOrDefault(s => query.Contains(s));
    }

    private string? FindBoardType(string query)
    {
        if (query.Contains("cbse")) return "CBSE";
        if (query.Contains("icse")) return "ICSE";
        if (query.Contains("ib") || query.Contains("international")) return "International";
        if (query.Contains("state")) return "State";
        return null;
    }

    private string FormatResponse(List<House> houses, string? school, string? board)
    {
        if (!houses.Any())
        {
            var filter = school ?? board ?? "schools";
            return $"""
            
            🏫 Properties Near Schools
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            
            No properties found near {filter}.
            
            💡 Best areas for families with school-going children:
               • Gachibowli - Oakridge, ISH
               • Kondapur - Chirec International
               • Madhapur - Meridian, HIS
               • Jubilee Hills - Premium schools
            
            Try searching in these areas!
            
            """;
        }

        var header = school != null 
            ? $"Properties Near {char.ToUpper(school[0]) + school[1..]} School"
            : board != null 
                ? $"Properties Near {board} Schools"
                : "Family-Friendly Properties Near Schools";

        var response = $"""
        
        🏫 {header}
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        Found {houses.Count} properties near schools:
        
        """;

        foreach (var house in houses.OrderBy(h => h.MonthlyRent))
        {
            response += $"  #{house.Id}. {house.Name} - {house.Area}\n";
            response += $"      🛏️ {house.Bedrooms}BHK | 💰 ₹{house.MonthlyRent:N0}/month\n";
            response += $"      🏫 Schools: {string.Join(", ", house.NearbySchools.Take(3))}\n\n";
        }

        response += """
        
        👨‍👩‍👧 Family Tips:
           • Visit schools during admission season (Oct-Feb)
           • Check school bus routes from the property
           • Consider proximity to tuition centers
        
        💡 Say 'show house #X' for full property details!
        
        """;

        return response;
    }
}

/// <summary>
/// School data for Hyderabad areas
/// </summary>
public static class SchoolData
{
    /// <summary>
    /// Top schools by area
    /// </summary>
    public static Dictionary<string, AreaSchoolInfo> AreaSchoolInfo = new()
    {
        ["Gachibowli"] = new AreaSchoolInfo
        {
            TopSchools = new[]
            {
                new SchoolInfo { Name = "Oakridge International School", Type = "International/IB", Distance = "2 km", AnnualFees = "₹4-6 Lakhs", Rating = 5, Facilities = new[] { "Olympic Pool", "Sports Complex", "STEM Lab" } },
                new SchoolInfo { Name = "International School of Hyderabad (ISH)", Type = "International/IB", Distance = "3 km", AnnualFees = "₹5-8 Lakhs", Rating = 5, Facilities = new[] { "Boarding", "Arts Center", "Research Labs" } },
                new SchoolInfo { Name = "DPS Gachibowli", Type = "CBSE", Distance = "4 km", AnnualFees = "₹1.5-2 Lakhs", Rating = 4, Facilities = new[] { "Smart Classes", "Sports Ground", "Music Room" } },
                new SchoolInfo { Name = "Glendale Academy", Type = "CBSE", Distance = "5 km", AnnualFees = "₹1.2-1.8 Lakhs", Rating = 4, Facilities = new[] { "Digital Library", "Playground", "Dance Studio" } },
                new SchoolInfo { Name = "Manthan International School", Type = "CBSE/Cambridge", Distance = "3 km", AnnualFees = "₹2-3 Lakhs", Rating = 4, Facilities = new[] { "Robotics Lab", "Swimming Pool", "Auditorium" } }
            },
            Rating = 5,
            Description = "Premium education hub with international schools and top CBSE options"
        },
        ["Kondapur"] = new AreaSchoolInfo
        {
            TopSchools = new[]
            {
                new SchoolInfo { Name = "Chirec International School", Type = "ICSE/CBSE", Distance = "2 km", AnnualFees = "₹2-3.5 Lakhs", Rating = 5, Facilities = new[] { "Swimming Pool", "Tennis Court", "Performing Arts" } },
                new SchoolInfo { Name = "Silver Oaks International", Type = "CBSE", Distance = "3 km", AnnualFees = "₹1.5-2.5 Lakhs", Rating = 4, Facilities = new[] { "Smart Classes", "Basketball Court", "Science Labs" } },
                new SchoolInfo { Name = "Meridian School", Type = "ICSE", Distance = "4 km", AnnualFees = "₹1.8-2.5 Lakhs", Rating = 4, Facilities = new[] { "Computer Lab", "Library", "Sports Field" } },
                new SchoolInfo { Name = "Sanghamitra School", Type = "CBSE", Distance = "2 km", AnnualFees = "₹80K-1.2 Lakhs", Rating = 3, Facilities = new[] { "Playground", "Science Lab", "Activity Room" } },
                new SchoolInfo { Name = "Epistemo Vikas Leadership School", Type = "CBSE", Distance = "5 km", AnnualFees = "₹1-1.5 Lakhs", Rating = 4, Facilities = new[] { "Leadership Programs", "Sports", "Coding Lab" } }
            },
            Rating = 4,
            Description = "Great mix of premium and affordable schools, family-friendly area"
        },
        ["Hitech City"] = new AreaSchoolInfo
        {
            TopSchools = new[]
            {
                new SchoolInfo { Name = "Hyderabad International School (HIS)", Type = "International", Distance = "2 km", AnnualFees = "₹3-5 Lakhs", Rating = 5, Facilities = new[] { "Olympic Pool", "Auditorium", "STEM Center" } },
                new SchoolInfo { Name = "Silver Oaks Hitech City", Type = "CBSE", Distance = "1 km", AnnualFees = "₹1.5-2 Lakhs", Rating = 4, Facilities = new[] { "Smart Classes", "Sports Complex", "Library" } },
                new SchoolInfo { Name = "Oakridge International Hitech", Type = "IB/IGCSE", Distance = "3 km", AnnualFees = "₹4-6 Lakhs", Rating = 5, Facilities = new[] { "Innovation Hub", "Arts Studio", "Gymnasium" } },
                new SchoolInfo { Name = "The Gaudium School", Type = "IB/IGCSE", Distance = "4 km", AnnualFees = "₹3.5-5 Lakhs", Rating = 5, Facilities = new[] { "Design Lab", "Music Academy", "Sports Arena" } }
            },
            Rating = 4,
            Description = "Close to IT hubs, excellent international school options"
        },
        ["Jubilee Hills"] = new AreaSchoolInfo
        {
            TopSchools = new[]
            {
                new SchoolInfo { Name = "Chirec Public School", Type = "ICSE", Distance = "1 km", AnnualFees = "₹2.5-4 Lakhs", Rating = 5, Facilities = new[] { "Swimming Pool", "Horse Riding", "Art Gallery" } },
                new SchoolInfo { Name = "Jubilee Hills Public School", Type = "State/CBSE", Distance = "2 km", AnnualFees = "₹50K-80K", Rating = 3, Facilities = new[] { "Playground", "Computer Lab", "Library" } },
                new SchoolInfo { Name = "Shloka School", Type = "CBSE", Distance = "3 km", AnnualFees = "₹1-1.5 Lakhs", Rating = 4, Facilities = new[] { "Activity Center", "Science Lab", "Sports Ground" } },
                new SchoolInfo { Name = "Johnson Grammar School", Type = "ICSE", Distance = "4 km", AnnualFees = "₹1.2-1.8 Lakhs", Rating = 4, Facilities = new[] { "Smart Classes", "Auditorium", "Basketball Court" } },
                new SchoolInfo { Name = "Rockwell International", Type = "Cambridge/IGCSE", Distance = "3 km", AnnualFees = "₹3-4 Lakhs", Rating = 5, Facilities = new[] { "Innovation Lab", "Swimming Pool", "Theater" } }
            },
            Rating = 5,
            Description = "Premium residential area with elite schools and celebrity kids"
        },
        ["Madhapur"] = new AreaSchoolInfo
        {
            TopSchools = new[]
            {
                new SchoolInfo { Name = "Meridian School Madhapur", Type = "ICSE", Distance = "1 km", AnnualFees = "₹1.8-2.5 Lakhs", Rating = 4, Facilities = new[] { "Labs", "Library", "Sports Field" } },
                new SchoolInfo { Name = "Hyderabad Public School", Type = "CBSE", Distance = "4 km", AnnualFees = "₹1.5-2 Lakhs", Rating = 4, Facilities = new[] { "Swimming Pool", "Auditorium", "Science Labs" } },
                new SchoolInfo { Name = "Pallavi Model School", Type = "CBSE", Distance = "2 km", AnnualFees = "₹70K-1 Lakh", Rating = 3, Facilities = new[] { "Playground", "Computer Lab", "Activity Room" } },
                new SchoolInfo { Name = "Delhi Public School Madhapur", Type = "CBSE", Distance = "3 km", AnnualFees = "₹1.2-1.8 Lakhs", Rating = 4, Facilities = new[] { "Smart Classes", "Sports Complex", "Music Room" } }
            },
            Rating = 3,
            Description = "Growing area with good CBSE/ICSE options"
        },
        ["Kukatpally"] = new AreaSchoolInfo
        {
            TopSchools = new[]
            {
                new SchoolInfo { Name = "DAV Public School KPHB", Type = "CBSE", Distance = "2 km", AnnualFees = "₹60K-90K", Rating = 4, Facilities = new[] { "Science Labs", "Library", "Sports Ground" } },
                new SchoolInfo { Name = "Meridian School Kukatpally", Type = "ICSE", Distance = "3 km", AnnualFees = "₹1.5-2 Lakhs", Rating = 4, Facilities = new[] { "Smart Classes", "Computer Lab", "Auditorium" } },
                new SchoolInfo { Name = "Sri Chaitanya School", Type = "State/CBSE", Distance = "1 km", AnnualFees = "₹50K-80K", Rating = 3, Facilities = new[] { "Competitive Exam Focus", "Library", "Labs" } },
                new SchoolInfo { Name = "Narayana e-Techno School", Type = "CBSE", Distance = "2 km", AnnualFees = "₹60K-1 Lakh", Rating = 3, Facilities = new[] { "IIT/NEET Focus", "Digital Classes", "Test Series" } },
                new SchoolInfo { Name = "Bhashyam Public School", Type = "CBSE", Distance = "3 km", AnnualFees = "₹50K-80K", Rating = 3, Facilities = new[] { "Science Lab", "Computer Lab", "Playground" } },
                new SchoolInfo { Name = "Gitanjali Devashray", Type = "CBSE/ICSE", Distance = "4 km", AnnualFees = "₹1-1.5 Lakhs", Rating = 4, Facilities = new[] { "Arts Program", "Sports", "Activity Based Learning" } }
            },
            Rating = 3,
            Description = "Affordable education hub with competitive exam focused schools"
        },
        ["Banjara Hills"] = new AreaSchoolInfo
        {
            TopSchools = new[]
            {
                new SchoolInfo { Name = "Vidyaranya High School", Type = "State", Distance = "2 km", AnnualFees = "₹30K-50K", Rating = 4, Facilities = new[] { "Historic Campus", "Library", "Sports Field" } },
                new SchoolInfo { Name = "Bharatiya Vidya Bhavan", Type = "CBSE", Distance = "3 km", AnnualFees = "₹80K-1.2 Lakhs", Rating = 4, Facilities = new[] { "Cultural Programs", "Labs", "Auditorium" } },
                new SchoolInfo { Name = "St. Ann's High School", Type = "State/ICSE", Distance = "2 km", AnnualFees = "₹40K-70K", Rating = 4, Facilities = new[] { "Convent Education", "Playground", "Chapel" } },
                new SchoolInfo { Name = "Wesley Girls High School", Type = "State", Distance = "4 km", AnnualFees = "₹25K-40K", Rating = 3, Facilities = new[] { "Girls Only", "Library", "Sports" } }
            },
            Rating = 4,
            Description = "Central location with prestigious legacy schools"
        },
        ["Financial District"] = new AreaSchoolInfo
        {
            TopSchools = new[]
            {
                new SchoolInfo { Name = "Oakridge International Bachupally", Type = "IB/IGCSE", Distance = "8 km", AnnualFees = "₹4-6 Lakhs", Rating = 5, Facilities = new[] { "Boarding", "Sports Complex", "Innovation Center" } },
                new SchoolInfo { Name = "DPS Narsingi", Type = "CBSE", Distance = "5 km", AnnualFees = "₹1.5-2 Lakhs", Rating = 4, Facilities = new[] { "New Campus", "Smart Classes", "Sports" } },
                new SchoolInfo { Name = "Manthan School Narsingi", Type = "CBSE", Distance = "4 km", AnnualFees = "₹1.8-2.5 Lakhs", Rating = 4, Facilities = new[] { "STEM Labs", "Swimming Pool", "Auditorium" } }
            },
            Rating = 3,
            Description = "Developing area, new premium schools coming up"
        },
        ["Miyapur"] = new AreaSchoolInfo
        {
            TopSchools = new[]
            {
                new SchoolInfo { Name = "Delhi Public School Miyapur", Type = "CBSE", Distance = "2 km", AnnualFees = "₹1.2-1.8 Lakhs", Rating = 4, Facilities = new[] { "New Campus", "Labs", "Sports Ground" } },
                new SchoolInfo { Name = "Sri Chaitanya Techno School", Type = "CBSE", Distance = "1 km", AnnualFees = "₹60K-90K", Rating = 3, Facilities = new[] { "Competitive Focus", "Digital Classes" } },
                new SchoolInfo { Name = "Kendriya Vidyalaya", Type = "CBSE", Distance = "3 km", AnnualFees = "₹15K-25K", Rating = 4, Facilities = new[] { "Central Govt School", "Subsidized", "Sports" } },
                new SchoolInfo { Name = "Pallavi International", Type = "CBSE", Distance = "4 km", AnnualFees = "₹1-1.5 Lakhs", Rating = 3, Facilities = new[] { "Activity Based", "Computer Lab", "Playground" } }
            },
            Rating = 3,
            Description = "Budget-friendly options with good connectivity"
        },
        ["Secunderabad"] = new AreaSchoolInfo
        {
            TopSchools = new[]
            {
                new SchoolInfo { Name = "St. Patrick's High School", Type = "ICSE", Distance = "2 km", AnnualFees = "₹60K-1 Lakh", Rating = 4, Facilities = new[] { "Historic Institution", "Sports Complex", "Library" } },
                new SchoolInfo { Name = "Wesley Boys High School", Type = "State", Distance = "1 km", AnnualFees = "₹30K-50K", Rating = 4, Facilities = new[] { "Legacy School", "Playground", "Chapel" } },
                new SchoolInfo { Name = "All Saints High School", Type = "ICSE", Distance = "3 km", AnnualFees = "₹70K-1 Lakh", Rating = 4, Facilities = new[] { "Convent", "Sports", "Music Room" } },
                new SchoolInfo { Name = "St. Ann's Girls High School", Type = "State", Distance = "2 km", AnnualFees = "₹35K-50K", Rating = 4, Facilities = new[] { "Girls Only", "Discipline Focus", "Library" } },
                new SchoolInfo { Name = "Army Public School", Type = "CBSE", Distance = "4 km", AnnualFees = "₹40K-70K", Rating = 4, Facilities = new[] { "Defence Kids Priority", "NCC", "Sports" } }
            },
            Rating = 4,
            Description = "Historic schools with excellent discipline and values"
        },
        ["Manikonda"] = new AreaSchoolInfo
        {
            TopSchools = new[]
            {
                new SchoolInfo { Name = "Phoenix Greens Global School", Type = "CBSE", Distance = "2 km", AnnualFees = "₹1-1.5 Lakhs", Rating = 3, Facilities = new[] { "New School", "Playground", "Labs" } },
                new SchoolInfo { Name = "The Future Kids School", Type = "CBSE", Distance = "3 km", AnnualFees = "₹80K-1.2 Lakhs", Rating = 3, Facilities = new[] { "Activity Based", "Computer Lab", "Sports" } },
                new SchoolInfo { Name = "DPS Narsingi", Type = "CBSE", Distance = "5 km", AnnualFees = "₹1.5-2 Lakhs", Rating = 4, Facilities = new[] { "Premium DPS", "Sports Complex", "Smart Classes" } }
            },
            Rating = 3,
            Description = "Developing area with new schools emerging"
        }
    };

    /// <summary>
    /// All schools database with detailed info
    /// </summary>
    public static List<SchoolDetailedInfo> AllSchools = new()
    {
        // International Schools
        new SchoolDetailedInfo { Name = "Oakridge International School", Board = "IB/IGCSE", Areas = new[] { "Gachibowli", "Bachupally" }, AnnualFees = "₹4-6 Lakhs", StudentTeacherRatio = "1:12", EstablishedYear = 2005, AdmissionMonth = "October-February", Website = "oakridge.in" },
        new SchoolDetailedInfo { Name = "International School of Hyderabad", Board = "IB", Areas = new[] { "Gachibowli" }, AnnualFees = "₹5-8 Lakhs", StudentTeacherRatio = "1:10", EstablishedYear = 2002, AdmissionMonth = "September-January", Website = "ishyderabad.org" },
        new SchoolDetailedInfo { Name = "Chirec International", Board = "ICSE/CBSE", Areas = new[] { "Kondapur", "Jubilee Hills" }, AnnualFees = "₹2-4 Lakhs", StudentTeacherRatio = "1:15", EstablishedYear = 1988, AdmissionMonth = "November-March", Website = "chirec.ac.in" },
        new SchoolDetailedInfo { Name = "The Gaudium School", Board = "IB/IGCSE", Areas = new[] { "Kollur", "Hitech City" }, AnnualFees = "₹3.5-5 Lakhs", StudentTeacherRatio = "1:12", EstablishedYear = 2015, AdmissionMonth = "October-February", Website = "thegaudium.com" },
        
        // CBSE Schools
        new SchoolDetailedInfo { Name = "Delhi Public School", Board = "CBSE", Areas = new[] { "Gachibowli", "Nacharam", "Miyapur", "Narsingi" }, AnnualFees = "₹1.2-2 Lakhs", StudentTeacherRatio = "1:20", EstablishedYear = 1998, AdmissionMonth = "December-March", Website = "dpshyd.com" },
        new SchoolDetailedInfo { Name = "DAV Public School", Board = "CBSE", Areas = new[] { "Kukatpally", "Uppal" }, AnnualFees = "₹60K-90K", StudentTeacherRatio = "1:25", EstablishedYear = 1985, AdmissionMonth = "January-April", Website = "davhyd.org" },
        new SchoolDetailedInfo { Name = "Glendale Academy", Board = "CBSE", Areas = new[] { "Gachibowli", "Bandlaguda" }, AnnualFees = "₹1.2-1.8 Lakhs", StudentTeacherRatio = "1:18", EstablishedYear = 2004, AdmissionMonth = "November-February", Website = "glendaleacademy.in" },
        
        // Competitive Exam Focus
        new SchoolDetailedInfo { Name = "Sri Chaitanya School", Board = "CBSE/State", Areas = new[] { "Kukatpally", "Miyapur", "LB Nagar" }, AnnualFees = "₹50K-90K", StudentTeacherRatio = "1:30", EstablishedYear = 1986, AdmissionMonth = "March-May", Website = "srichaitanya.net", SpecialFocus = "IIT/NEET Preparation" },
        new SchoolDetailedInfo { Name = "Narayana e-Techno School", Board = "CBSE", Areas = new[] { "Multiple Locations" }, AnnualFees = "₹60K-1 Lakh", StudentTeacherRatio = "1:30", EstablishedYear = 1990, AdmissionMonth = "March-May", Website = "narayana.in", SpecialFocus = "Competitive Exams" }
    };
}

public class AreaSchoolInfo
{
    public SchoolInfo[] TopSchools { get; set; } = Array.Empty<SchoolInfo>();
    public int Rating { get; set; } // 1-5 for school density/quality
    public string Description { get; set; } = string.Empty;
}

public class SchoolInfo
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // CBSE, ICSE, IB, State
    public string Distance { get; set; } = string.Empty;
    public string AnnualFees { get; set; } = string.Empty;
    public int Rating { get; set; } // 1-5
    public string[] Facilities { get; set; } = Array.Empty<string>();
}

public class SchoolDetailedInfo
{
    public string Name { get; set; } = string.Empty;
    public string Board { get; set; } = string.Empty;
    public string[] Areas { get; set; } = Array.Empty<string>();
    public string AnnualFees { get; set; } = string.Empty;
    public string StudentTeacherRatio { get; set; } = string.Empty;
    public int EstablishedYear { get; set; }
    public string AdmissionMonth { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string SpecialFocus { get; set; } = string.Empty;
}
