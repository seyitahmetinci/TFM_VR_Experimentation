public static class GameScenes
{
    public const string StartMenu = "0-StartMenu";
    public const string Room = "RoomScene";
    public const string GameOver = "GameOverScene";

    public static string NameOf(GameType game) => game switch
    {
        GameType.Shooter        =>  "ShooterScene",
        GameType.ObstacleCourse =>  "ObstacleCourseScene",
        GameType.Puzzle         =>  "PuzzleScene",
        GameType.Navigation     =>  "NavigationScene",
        _ => throw new System.ArgumentOutOfRangeException(nameof(game))
    };
}
