using HyderabadHouseAgent.Models;

namespace HyderabadHouseAgent.Skills;

/// <summary>
/// Base interface for all agent skills
/// </summary>
public interface ISkill
{
    /// <summary>
    /// Name of the skill
    /// </summary>
    string Name { get; }
    
    /// <summary>
    /// Description of what the skill does
    /// </summary>
    string Description { get; }
    
    /// <summary>
    /// Check if this skill can handle the given query
    /// </summary>
    bool CanHandle(string query);
    
    /// <summary>
    /// Execute the skill and return results
    /// </summary>
    SkillResult Execute(string query, List<House> houses);
}

/// <summary>
/// Result returned by a skill execution
/// </summary>
public class SkillResult
{
    /// <summary>
    /// Whether the skill executed successfully
    /// </summary>
    public bool Success { get; set; }
    
    /// <summary>
    /// Formatted message to display to user
    /// </summary>
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// List of houses matching the skill criteria
    /// </summary>
    public List<House> Houses { get; set; } = new();
    
    /// <summary>
    /// Name of the skill that was used
    /// </summary>
    public string SkillUsed { get; set; } = string.Empty;
    
    /// <summary>
    /// Additional data returned by the skill
    /// </summary>
    public Dictionary<string, object> AdditionalData { get; set; } = new();
}
