namespace MonoGameFinelProject;

public static class Lobby2Definition
{
    public static LevelDefinition Create()
    {
        LevelDefinition level = LobbyLevelDefinition.Create();

        level.Id = "lobby-2";
        level.DisplayName = "Lobby 2";

        level.PlayerLocalX = 120f;
        level.GoodKingLocalX = 300f;

        return level;
    }
}