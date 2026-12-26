namespace MonoGameFinelProject;

public static  class Part2ADefinition
{
    public static LevelDefinition Create()
    {
        var level = new LevelDefinition
        {
            Purpose = LevelPurpose.Gameplay,
            Id = "2A",
            DisplayName = "Biome 2 - Part A",
            Difficulty = "Normal",
            SectionWidth = 2400f,
            GroundY = 940f,
            PlayerLocalX = 120f
        };

        BiomeLayers.ApplyBiome2(level);

        var section = new LevelSectionDefinition
        {
            Index = 0,
            CampsiteCount = 1
        };

        section.Enemies.Add(
            new EnemySpawnDefinition(EnemyKind.Goblin, 700f));

        section.Enemies.Add(
            new EnemySpawnDefinition(EnemyKind.Knight, 1500f));

        level.Sections.Add(section);

        return level;
    }
}