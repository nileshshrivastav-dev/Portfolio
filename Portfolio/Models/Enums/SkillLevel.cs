namespace Portfolio.Models.Enums;

/// <summary>
/// Self-assessed competency for a skill. Drives both the badge shown on the public
/// site and the ordering hint used when the resume is generated.
/// </summary>
public enum SkillLevel
{
    Beginner = 1,
    Intermediate = 2,
    Advanced = 3,
    Expert = 4
}
