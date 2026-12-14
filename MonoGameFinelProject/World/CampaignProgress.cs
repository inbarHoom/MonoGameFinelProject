using System.Collections.Generic;

namespace MonoGameFinelProject;

public enum LevelPartId
{
    Part1A,
    Part1B,
    Part2A,
    Part2B,
    Part3A,
    Part3B
}


public sealed class CampaignProgress
{
    private readonly HashSet<LevelPartId> _unlockedParts = new()
    {
        LevelPartId.Part1A
    };

    private readonly HashSet<LevelPartId> _completedParts = new();

    public bool IsUnlocked(LevelPartId part)
    {
        return _unlockedParts.Contains(part);
    }

    public bool IsCompleted(LevelPartId part)
    {
        return _completedParts.Contains(part);
    }

    // Returns true only the first time this part is completed.
    public bool MarkCompleted(LevelPartId part)
    {
        if (!_completedParts.Add(part))
            return false;

        switch (part)
        {
            case LevelPartId.Part1A:
                _unlockedParts.Add(LevelPartId.Part1B);
                break;
            case LevelPartId.Part1B:
                _unlockedParts.Add(LevelPartId.Part2A);
                break;
            case LevelPartId.Part2A:
                _unlockedParts.Add(LevelPartId.Part2B);
                break;
            case LevelPartId.Part2B:
                _unlockedParts.Add(LevelPartId.Part3A);
                break;
            case LevelPartId.Part3A:
                _unlockedParts.Add(LevelPartId.Part3B);
                break;
        }

        return true;
    }
}