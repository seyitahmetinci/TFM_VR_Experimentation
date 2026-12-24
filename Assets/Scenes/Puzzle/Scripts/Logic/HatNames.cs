namespace TFM.Puzzle
{
    public static class HatNames
    {
        public static string Clean(string rawName)
        {
            return rawName.Replace("(Clone)", "").Trim();
        }
    }
}
