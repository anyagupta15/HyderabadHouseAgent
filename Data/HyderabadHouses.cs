using HyderabadHouseAgent.Models;

namespace HyderabadHouseAgent.Data;

/// <summary>
/// Sample house data for Hyderabad properties
/// </summary>
public static class HyderabadHouses
{
    public static List<House> GetAllHouses()
    {
        return new List<House>
        {
            // Gachibowli Area
            new House
            {
                Id = 1,
                Name = "Prestige High Fields",
                Area = "Gachibowli",
                Builder = "Prestige Group",
                IsFamousBuilder = true,
                Bedrooms = 3,
                SquareFeet = 1850,
                MonthlyRent = 45000,
                PricePerSqFt = 24,
                PropertyType = "Apartment",
                IsPetFriendly = true,
                NearbyPlaces = new List<string>
                {
                    "DLF Cyber City - 2 km",
                    "IKEA - 3 km",
                    "International Airport - 25 km",
                    "Mindspace IT Park - 5 km",
                    "Gachibowli Stadium - 1 km"
                },
                NearbySchools = new List<string>
                {
                    "Oakridge International - 2 km",
                    "DPS Gachibowli - 3 km",
                    "Glendale Academy - 4 km"
                },
                NearbyITParks = new List<string>
                {
                    "DLF Cyber City - 2 km",
                    "Wipro Campus - 3 km",
                    "Mindspace - 5 km"
                },
                CommuteTimeMinutes = new Dictionary<string, int>
                {
                    ["DLF Cyber City"] = 10,
                    ["Wipro Campus"] = 5,
                    ["Mindspace"] = 15,
                    ["Financial District"] = 15
                },
                Amenities = new List<string>
                {
                    "Swimming Pool", "Gym", "Club House", "24/7 Security",
                    "Power Backup", "Children's Play Area", "Jogging Track", "Pet Park"
                },
                Description = "Premium 3BHK apartment in the heart of IT corridor with world-class amenities."
            },
            new House
            {
                Id = 2,
                Name = "My Home Bhooja",
                Area = "Gachibowli",
                Builder = "My Home Group",
                IsFamousBuilder = true,
                Bedrooms = 4,
                SquareFeet = 2800,
                MonthlyRent = 75000,
                PricePerSqFt = 27,
                PropertyType = "Apartment",
                IsPetFriendly = true,
                NearbyPlaces = new List<string>
                {
                    "ISB Hyderabad - 3 km",
                    "Wipro Campus - 2 km",
                    "Botanical Garden - 4 km",
                    "Forum Mall - 5 km"
                },
                NearbySchools = new List<string>
                {
                    "International School of Hyderabad - 2 km",
                    "Oakridge International - 3 km"
                },
                NearbyITParks = new List<string>
                {
                    "Wipro Campus - 2 km",
                    "DLF Cyber City - 4 km",
                    "Financial District - 5 km"
                },
                CommuteTimeMinutes = new Dictionary<string, int>
                {
                    ["Wipro Campus"] = 8,
                    ["DLF Cyber City"] = 12,
                    ["Mindspace"] = 18,
                    ["Financial District"] = 12
                },
                Amenities = new List<string>
                {
                    "Private Terrace", "Modular Kitchen", "Swimming Pool",
                    "Tennis Court", "Indoor Games", "Visitor Parking", "Garden"
                },
                Description = "Luxurious 4BHK penthouse with stunning city views and premium finishes."
            },

            // Hitech City Area
            new House
            {
                Id = 3,
                Name = "Aparna Sarovar",
                Area = "Hitech City",
                Builder = "Aparna Constructions",
                IsFamousBuilder = true,
                Bedrooms = 2,
                SquareFeet = 1200,
                MonthlyRent = 28000,
                PricePerSqFt = 23,
                PropertyType = "Apartment",
                IsPetFriendly = false,
                NearbyPlaces = new List<string>
                {
                    "Hitech City Metro Station - 500m",
                    "Inorbit Mall - 2 km",
                    "Microsoft Campus - 3 km",
                    "Cyber Towers - 1 km"
                },
                NearbySchools = new List<string>
                {
                    "Silver Oaks Hitech City - 1 km",
                    "Hyderabad International School - 2 km"
                },
                NearbyITParks = new List<string>
                {
                    "Cyber Towers - 1 km",
                    "Mindspace - 2 km",
                    "Raheja IT Park - 2 km"
                },
                CommuteTimeMinutes = new Dictionary<string, int>
                {
                    ["Cyber Towers"] = 5,
                    ["Mindspace"] = 5,
                    ["Raheja IT Park"] = 5,
                    ["DLF Cyber City"] = 10
                },
                Amenities = new List<string>
                {
                    "Metro Connectivity", "Swimming Pool", "Gym",
                    "Landscaped Gardens", "24/7 Water Supply"
                },
                Description = "Modern 2BHK close to metro station, perfect for IT professionals."
            },
            new House
            {
                Id = 4,
                Name = "Lanco Hills",
                Area = "Hitech City",
                Builder = "Lanco Group",
                IsFamousBuilder = true,
                Bedrooms = 3,
                SquareFeet = 1650,
                MonthlyRent = 38000,
                PricePerSqFt = 23,
                PropertyType = "Apartment",
                IsPetFriendly = true,
                NearbyPlaces = new List<string>
                {
                    "Shilparamam - 2 km",
                    "T-Hub - 4 km",
                    "JNTU - 3 km",
                    "Raheja Mindspace - 1 km"
                },
                NearbySchools = new List<string>
                {
                    "Meridian School - 3 km",
                    "Silver Oaks - 2 km"
                },
                NearbyITParks = new List<string>
                {
                    "Mindspace - 1 km",
                    "Cyber Towers - 2 km",
                    "Raheja IT Park - 3 km"
                },
                CommuteTimeMinutes = new Dictionary<string, int>
                {
                    ["Mindspace"] = 5,
                    ["Cyber Towers"] = 8,
                    ["Raheja IT Park"] = 10,
                    ["DLF Cyber City"] = 15
                },
                Amenities = new List<string>
                {
                    "Hilltop Views", "Infinity Pool", "Spa",
                    "Movie Theater", "Business Center", "Dog Park"
                },
                Description = "Scenic hilltop living with panoramic views of the IT corridor."
            },

            // Banjara Hills Area
            new House
            {
                Id = 5,
                Name = "Lodha Bellezza",
                Area = "Banjara Hills",
                Builder = "Lodha Group",
                IsFamousBuilder = true,
                Bedrooms = 4,
                SquareFeet = 3200,
                MonthlyRent = 95000,
                PricePerSqFt = 30,
                PropertyType = "Villa",
                IsPetFriendly = true,
                NearbyPlaces = new List<string>
                {
                    "KBR Park - 1 km",
                    "GVK One Mall - 2 km",
                    "Apollo Hospital - 3 km",
                    "US Consulate - 4 km",
                    "Five Star Hotels - 1 km"
                },
                NearbySchools = new List<string>
                {
                    "Bharatiya Vidya Bhavan - 2 km",
                    "Vidyaranya High School - 3 km"
                },
                NearbyITParks = new List<string>
                {
                    "Mindspace - 8 km",
                    "Cyber Towers - 7 km"
                },
                CommuteTimeMinutes = new Dictionary<string, int>
                {
                    ["Mindspace"] = 20,
                    ["Cyber Towers"] = 20,
                    ["DLF Cyber City"] = 25,
                    ["Financial District"] = 30
                },
                Amenities = new List<string>
                {
                    "Private Garden", "Home Theater", "Smart Home",
                    "Servant Quarters", "Private Parking", "Rooftop Terrace"
                },
                Description = "Ultra-luxury villa in Hyderabad's most prestigious neighborhood."
            },
            new House
            {
                Id = 6,
                Name = "Sri Sai Apartment",
                Area = "Banjara Hills",
                Builder = "Local Builder",
                IsFamousBuilder = false,
                Bedrooms = 2,
                SquareFeet = 1100,
                MonthlyRent = 32000,
                PricePerSqFt = 29,
                PropertyType = "Apartment",
                IsPetFriendly = false,
                NearbyPlaces = new List<string>
                {
                    "Road No. 10 Restaurants - 500m",
                    "City Center Mall - 3 km",
                    "Yashoda Hospital - 2 km"
                },
                NearbySchools = new List<string>
                {
                    "Vidyaranya High School - 2 km"
                },
                NearbyITParks = new List<string>
                {
                    "Mindspace - 9 km"
                },
                CommuteTimeMinutes = new Dictionary<string, int>
                {
                    ["Mindspace"] = 22,
                    ["Cyber Towers"] = 22,
                    ["DLF Cyber City"] = 28
                },
                Amenities = new List<string>
                {
                    "Lift", "Security", "Parking", "Power Backup"
                },
                Description = "Cozy 2BHK in prime location, ideal for small families."
            },

            // Kondapur Area
            new House
            {
                Id = 7,
                Name = "Rainbow Vistas",
                Area = "Kondapur",
                Builder = "Rainbow Housing",
                IsFamousBuilder = false,
                Bedrooms = 3,
                SquareFeet = 1550,
                MonthlyRent = 32000,
                PricePerSqFt = 21,
                PropertyType = "Apartment",
                IsPetFriendly = true,
                NearbyPlaces = new List<string>
                {
                    "Kondapur Bus Stop - 300m",
                    "Ayyappa Society - 1 km",
                    "D-Mart - 500m",
                    "Kothaguda X Roads - 2 km"
                },
                NearbySchools = new List<string>
                {
                    "Chirec International - 2 km",
                    "Silver Oaks - 3 km",
                    "Meridian School - 4 km"
                },
                NearbyITParks = new List<string>
                {
                    "Mindspace - 3 km",
                    "Cyber Towers - 4 km",
                    "DLF Cyber City - 6 km"
                },
                CommuteTimeMinutes = new Dictionary<string, int>
                {
                    ["Mindspace"] = 10,
                    ["Cyber Towers"] = 10,
                    ["DLF Cyber City"] = 15,
                    ["Financial District"] = 20
                },
                Amenities = new List<string>
                {
                    "Swimming Pool", "Gym", "Community Hall",
                    "Children's Play Area", "Covered Parking", "Pet Area"
                },
                Description = "Family-friendly community with excellent connectivity to IT hubs."
            },
            new House
            {
                Id = 8,
                Name = "Prestige Ivy League",
                Area = "Kondapur",
                Builder = "Prestige Group",
                IsFamousBuilder = true,
                Bedrooms = 2,
                SquareFeet = 1150,
                MonthlyRent = 25000,
                PricePerSqFt = 22,
                PropertyType = "Apartment",
                IsPetFriendly = false,
                NearbyPlaces = new List<string>
                {
                    "Botanical Garden - 3 km",
                    "Cyber Pearl - 4 km",
                    "Bio Diversity Park - 5 km"
                },
                NearbySchools = new List<string>
                {
                    "Chirec International - 3 km",
                    "Silver Oaks - 4 km"
                },
                NearbyITParks = new List<string>
                {
                    "Mindspace - 4 km",
                    "Cyber Towers - 5 km"
                },
                CommuteTimeMinutes = new Dictionary<string, int>
                {
                    ["Mindspace"] = 12,
                    ["Cyber Towers"] = 15,
                    ["DLF Cyber City"] = 18
                },
                Amenities = new List<string>
                {
                    "Jogging Track", "Gym", "Party Hall", "Visitor Parking"
                },
                Description = "Budget-friendly option from a premium builder with quality construction."
            },

            // Jubilee Hills Area
            new House
            {
                Id = 9,
                Name = "Jayabheri Orange County",
                Area = "Jubilee Hills",
                Builder = "Jayabheri Group",
                IsFamousBuilder = true,
                Bedrooms = 5,
                SquareFeet = 4500,
                MonthlyRent = 150000,
                PricePerSqFt = 33,
                PropertyType = "Villa",
                IsPetFriendly = true,
                NearbyPlaces = new List<string>
                {
                    "Film Nagar - 2 km",
                    "Jubilee Hills Check Post - 1 km",
                    "Heart Cup Coffee - 500m",
                    "Peddamma Temple - 3 km"
                },
                NearbySchools = new List<string>
                {
                    "Chirec Public School - 1 km",
                    "Jubilee Hills Public School - 2 km",
                    "Shloka School - 3 km"
                },
                NearbyITParks = new List<string>
                {
                    "Mindspace - 5 km",
                    "Cyber Towers - 6 km"
                },
                CommuteTimeMinutes = new Dictionary<string, int>
                {
                    ["Mindspace"] = 15,
                    ["Cyber Towers"] = 18,
                    ["DLF Cyber City"] = 22,
                    ["Financial District"] = 25
                },
                Amenities = new List<string>
                {
                    "Private Pool", "Home Automation", "Italian Marble",
                    "Designer Interiors", "Landscaped Garden", "Double Height Living"
                },
                Description = "Celebrity-style living in Hyderabad's most exclusive enclave."
            },
            new House
            {
                Id = 10,
                Name = "Country Club Villas",
                Area = "Jubilee Hills",
                Builder = "Country Club",
                IsFamousBuilder = false,
                Bedrooms = 3,
                SquareFeet = 2100,
                MonthlyRent = 55000,
                PricePerSqFt = 26,
                PropertyType = "Villa",
                NearbyPlaces = new List<string>
                {
                    "Country Club - On Campus",
                    "Jubilee Hills Road No. 36 - 1 km",
                    "City Center - 4 km"
                },
                Amenities = new List<string>
                {
                    "Golf Course Access", "Club Membership", "Swimming Pool",
                    "Sports Complex", "Fine Dining"
                },
                Description = "Resort-style living with exclusive club membership benefits."
            },

            // Madhapur Area
            new House
            {
                Id = 11,
                Name = "Vertex Panache",
                Area = "Madhapur",
                Builder = "Vertex Homes",
                IsFamousBuilder = false,
                Bedrooms = 2,
                SquareFeet = 1050,
                MonthlyRent = 22000,
                PricePerSqFt = 21,
                PropertyType = "Apartment",
                NearbyPlaces = new List<string>
                {
                    "Durgam Cheruvu - 2 km",
                    "Madhapur Police Station - 500m",
                    "Mega Hills - 1 km",
                    "Hitex - 3 km"
                },
                Amenities = new List<string>
                {
                    "Gym", "Community Hall", "24/7 Security", "CCTV"
                },
                Description = "Affordable 2BHK in a rapidly developing area near IT parks."
            },
            new House
            {
                Id = 12,
                Name = "Salarpuria Sattva",
                Area = "Madhapur",
                Builder = "Salarpuria Sattva",
                IsFamousBuilder = true,
                Bedrooms = 3,
                SquareFeet = 1750,
                MonthlyRent = 42000,
                PricePerSqFt = 24,
                PropertyType = "Apartment",
                NearbyPlaces = new List<string>
                {
                    "Inorbit Mall - 1 km",
                    "Westin Hotel - 2 km",
                    "Durgam Cheruvu Cable Bridge - 1.5 km"
                },
                Amenities = new List<string>
                {
                    "Lake View", "Swimming Pool", "Squash Court",
                    "Party Lawn", "EV Charging"
                },
                Description = "Premium living with beautiful lake views and modern amenities."
            },

            // Kukatpally Area
            new House
            {
                Id = 13,
                Name = "Manjeera Diamond Towers",
                Area = "Kukatpally",
                Builder = "Manjeera Group",
                IsFamousBuilder = true,
                Bedrooms = 2,
                SquareFeet = 1100,
                MonthlyRent = 18000,
                PricePerSqFt = 16,
                PropertyType = "Apartment",
                NearbyPlaces = new List<string>
                {
                    "KPHB Colony - 2 km",
                    "Manjeera Mall - On Site",
                    "Metro Station - 1 km",
                    "JNTU - 3 km"
                },
                Amenities = new List<string>
                {
                    "Mall Connectivity", "Metro Access", "Gym",
                    "Swimming Pool", "Multiplex"
                },
                Description = "Urban lifestyle with mall at doorstep and excellent metro connectivity."
            },
            new House
            {
                Id = 14,
                Name = "Sri Krishna Residency",
                Area = "Kukatpally",
                Builder = "Local Builder",
                IsFamousBuilder = false,
                Bedrooms = 3,
                SquareFeet = 1400,
                MonthlyRent = 16000,
                PricePerSqFt = 11,
                PropertyType = "Apartment",
                NearbyPlaces = new List<string>
                {
                    "Kukatpally Housing Board - 1 km",
                    "Moosapet Metro - 2 km",
                    "Balaji Temple - 500m"
                },
                Amenities = new List<string>
                {
                    "Lift", "Generator Backup", "Water Storage", "Parking"
                },
                Description = "Budget 3BHK ideal for families looking for affordable housing."
            },

            // Miyapur Area
            new House
            {
                Id = 15,
                Name = "Aparna Cyberzon",
                Area = "Miyapur",
                Builder = "Aparna Constructions",
                IsFamousBuilder = true,
                Bedrooms = 3,
                SquareFeet = 1500,
                MonthlyRent = 22000,
                PricePerSqFt = 15,
                PropertyType = "Apartment",
                NearbyPlaces = new List<string>
                {
                    "Miyapur Metro Station - 1 km",
                    "Allwyn Colony - 2 km",
                    "Chandanagar - 3 km",
                    "Patancheru Industrial Area - 8 km"
                },
                Amenities = new List<string>
                {
                    "Swimming Pool", "Gym", "Badminton Court",
                    "Children's Play Area", "Jogging Track"
                },
                Description = "Affordable premium living in a fast-developing western corridor."
            },

            // Financial District
            new House
            {
                Id = 16,
                Name = "My Home Avatar",
                Area = "Financial District",
                Builder = "My Home Group",
                IsFamousBuilder = true,
                Bedrooms = 4,
                SquareFeet = 2650,
                MonthlyRent = 68000,
                PricePerSqFt = 26,
                PropertyType = "Apartment",
                NearbyPlaces = new List<string>
                {
                    "SEZ - 1 km",
                    "Amazon Campus - 2 km",
                    "Wipro Campus - 3 km",
                    "Outer Ring Road - 500m"
                },
                Amenities = new List<string>
                {
                    "Olympic Pool", "Tennis Court", "Squash",
                    "Business Center", "Concierge Service"
                },
                Description = "Premium residence in the heart of Hyderabad's business hub."
            },

            // Begumpet Area
            new House
            {
                Id = 17,
                Name = "Vasavi Atlantis",
                Area = "Begumpet",
                Builder = "Vasavi Group",
                IsFamousBuilder = true,
                Bedrooms = 3,
                SquareFeet = 1800,
                MonthlyRent = 40000,
                PricePerSqFt = 22,
                PropertyType = "Apartment",
                NearbyPlaces = new List<string>
                {
                    "Begumpet Airport (Old) - 1 km",
                    "Secunderabad Railway Station - 4 km",
                    "Paradise Biryani - 2 km",
                    "Tank Bund - 5 km"
                },
                Amenities = new List<string>
                {
                    "Swimming Pool", "Gym", "Club House",
                    "Central Location", "Good Connectivity"
                },
                Description = "Centrally located apartment with excellent access to all parts of the city."
            },

            // Manikonda Area
            new House
            {
                Id = 18,
                Name = "Brigade Gateway",
                Area = "Manikonda",
                Builder = "Brigade Group",
                IsFamousBuilder = true,
                Bedrooms = 2,
                SquareFeet = 1200,
                MonthlyRent = 24000,
                PricePerSqFt = 20,
                PropertyType = "Apartment",
                NearbyPlaces = new List<string>
                {
                    "ORR Exit - 500m",
                    "Lanco Hills - 2 km",
                    "Puppalguda - 1 km",
                    "Narsingi - 3 km"
                },
                Amenities = new List<string>
                {
                    "Swimming Pool", "Gym", "Indoor Games",
                    "Landscaped Gardens", "Visitor Parking"
                },
                Description = "Well-connected 2BHK from a trusted builder with modern amenities."
            },

            // Secunderabad Area
            new House
            {
                Id = 19,
                Name = "Phoenix One",
                Area = "Secunderabad",
                Builder = "Phoenix Group",
                IsFamousBuilder = false,
                Bedrooms = 3,
                SquareFeet = 1600,
                MonthlyRent = 28000,
                PricePerSqFt = 18,
                PropertyType = "Apartment",
                NearbyPlaces = new List<string>
                {
                    "Secunderabad Clock Tower - 2 km",
                    "Parade Ground - 3 km",
                    "Trimulgherry - 4 km",
                    "Paradise Circle - 1 km"
                },
                Amenities = new List<string>
                {
                    "Gym", "Community Hall", "Power Backup",
                    "Children's Area", "24/7 Security"
                },
                Description = "Spacious apartment in historic Secunderabad with good connectivity."
            },

            // Uppal Area
            new House
            {
                Id = 20,
                Name = "Shriram Blue",
                Area = "Uppal",
                Builder = "Shriram Properties",
                IsFamousBuilder = true,
                Bedrooms = 2,
                SquareFeet = 950,
                MonthlyRent = 14000,
                PricePerSqFt = 15,
                PropertyType = "Apartment",
                NearbyPlaces = new List<string>
                {
                    "Uppal Metro Station - 500m",
                    "ECIL - 3 km",
                    "Habsiguda - 4 km",
                    "Uppal Ring Road - 1 km"
                },
                Amenities = new List<string>
                {
                    "Metro Connectivity", "Gym", "Play Area",
                    "Rainwater Harvesting", "Solar Lighting"
                },
                Description = "Affordable housing with excellent metro connectivity to the city."
            }
        };
    }

    /// <summary>
    /// Gets list of all unique areas in Hyderabad
    /// </summary>
    public static List<string> GetAllAreas()
    {
        return GetAllHouses()
            .Select(h => h.Area)
            .Distinct()
            .OrderBy(a => a)
            .ToList();
    }

    /// <summary>
    /// Gets list of all builders
    /// </summary>
    public static List<string> GetAllBuilders()
    {
        return GetAllHouses()
            .Select(h => h.Builder)
            .Distinct()
            .OrderBy(b => b)
            .ToList();
    }

    /// <summary>
    /// Gets list of famous builders only
    /// </summary>
    public static List<string> GetFamousBuilders()
    {
        return GetAllHouses()
            .Where(h => h.IsFamousBuilder)
            .Select(h => h.Builder)
            .Distinct()
            .OrderBy(b => b)
            .ToList();
    }
}
