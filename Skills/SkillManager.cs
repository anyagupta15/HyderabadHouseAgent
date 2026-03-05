using HyderabadHouseAgent.Models;
using HyderabadHouseAgent.Skills.PetFriendlySkill;
using HyderabadHouseAgent.Skills.SchoolFinderSkill;
using HyderabadHouseAgent.Skills.CommuteCalculatorSkill;

namespace HyderabadHouseAgent.Skills;

/// <summary>
/// Manages and orchestrates all agent skills
/// </summary>
public class SkillManager
{
    private readonly List<ISkill> _skills;

    public SkillManager()
    {
        // Register all available skills
        _skills = new List<ISkill>
        {
            new PetFriendlySkill.PetFriendlySkill(),
            new SchoolFinderSkill.SchoolFinderSkill(),
            new CommuteCalculatorSkill.CommuteCalculatorSkill()
        };
    }

    /// <summary>
    /// Get list of all available skills
    /// </summary>
    public IReadOnlyList<ISkill> GetAllSkills() => _skills.AsReadOnly();

    /// <summary>
    /// Find a skill that can handle the given query
    /// </summary>
    public ISkill? FindSkillForQuery(string query)
    {
        return _skills.FirstOrDefault(s => s.CanHandle(query));
    }

    /// <summary>
    /// Execute the appropriate skill for the query
    /// </summary>
    public SkillResult? TryExecuteSkill(string query, List<House> houses)
    {
        var skill = FindSkillForQuery(query);
        if (skill == null)
            return null;

        return skill.Execute(query, houses);
    }

    /// <summary>
    /// List all available skills with descriptions
    /// </summary>
    public string GetSkillsHelp()
    {
        var response = """
        
        🔧 Available Skills
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        
        """;

        foreach (var skill in _skills)
        {
            response += $"   🎯 {skill.Name}\n";
            response += $"      {skill.Description}\n\n";
        }

        response += """
        
        💡 These skills are automatically activated based on your query!
           Just ask naturally and the right skill will be used.
        
        """;

        return response;
    }
}
