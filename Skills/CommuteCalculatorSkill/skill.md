# Commute Calculator Skill

## Overview
This skill helps users find properties based on commute time to their workplace. Particularly useful for IT professionals in Hyderabad's tech corridors.

## Capabilities
- Calculate approx. commute time from property to IT parks
- Filter houses within specified commute time
- Show travel options (car, metro, bus)
- Recommend best areas for specific workplaces

## Sample Queries
- "Houses near Mindspace"
- "30 minutes from DLF Cyber City"
- "Close to Microsoft campus"
- "Short commute to Wipro"
- "Near Hitech City metro"
- "Houses for Amazon employees"
- "Work at Google, where should I stay?"

## Keywords Detected
- commute, travel, office, work, workplace
- IT park names: Mindspace, DLF, Raheja, Cyber Towers, SEZ
- Company names: Microsoft, Google, Amazon, Wipro, TCS, Infosys
- Metro, transport, distance, minutes

## Major IT Parks in Hyderabad

### Hitech City / Madhapur
1. **Mindspace IT Park** - Major companies: Wipro, Cognizant, Cap Gemini
2. **Cyber Towers** - TCS, Infosys
3. **DLF Cyber City** - Amazon, Google
4. **Raheja IT Park** - Microsoft, Apple

### Gachibowli
1. **DLF IT SEZ** - Multiple MNCs
2. **Wipro Campus** - Wipro headquarters
3. **ISB Campus Area** - Consulting firms

### Financial District (Nanakramguda)
1. **Salarpuria SEZ** - Various tech companies
2. **Raheja Mindspace** - IT firms
3. **Amazon Campus** - Amazon India

## Commute Time Matrix (Minutes by Car - Peak Hours)

| From / To | Mindspace | DLF | Wipro | Financial District |
|-----------|-----------|-----|-------|-------------------|
| Gachibowli | 15 | 10 | 5 | 15 |
| Kondapur | 10 | 15 | 15 | 20 |
| Madhapur | 5 | 10 | 15 | 20 |
| Hitech City | 5 | 10 | 15 | 25 |
| Kukatpally | 25 | 30 | 30 | 40 |
| Miyapur | 35 | 40 | 40 | 50 |
| Banjara Hills | 20 | 25 | 25 | 30 |

## Metro Connectivity
- **Blue Line**: Miyapur ↔ LB Nagar (via Ameerpet)
- **Hitech City Station**: Near Cyber Towers, Mindspace
- **Raidurg Station**: Near DLF, Financial District
- **Jubilee Hills Station**: Access to premium areas

## Response Format
Returns properties with:
- Estimated commute time to specified workplace
- Transport options available
- Metro accessibility
- Monthly rent

## Data Fields Used
- `NearbyITParks` (List<string>) - IT parks near property
- `CommuteTimeMinutes` (Dictionary) - Pre-calculated commute times
- `Area` - For metro connectivity info
