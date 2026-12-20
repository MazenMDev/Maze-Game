using System.Text.Json.Serialization;

namespace MazeGame.Bridge
{
    public class SearchResult
    {
        [JsonPropertyName("explored")]
        public List<int[]> Explored { get; set; } = new();

        [JsonPropertyName("frontier_added")]
        public List<List<int[]>> FrontierAdded { get; set; } = new();

        [JsonPropertyName("explored_g")]
        public List<int> ExploredG { get; set; } = new();

        [JsonPropertyName("explored_h")]
        public List<int> ExploredH { get; set; } = new();

        [JsonPropertyName("frontier_added_g")]
        public List<List<int>> FrontierAddedG { get; set; } = new();

        [JsonPropertyName("frontier_added_h")]
        public List<List<int>> FrontierAddedH { get; set; } = new();

        [JsonPropertyName("path")]
        public List<int[]> Path { get; set; } = new();

        [JsonPropertyName("goal_reached")]
        public int[]? GoalReached { get; set; }

        [JsonPropertyName("path_cost")]
        public int PathCost { get; set; }

        [JsonPropertyName("expanded")]
        public int Expanded { get; set; }

        [JsonPropertyName("time_ms")]
        public double TimeMs { get; set; }

        [JsonPropertyName("algorithm")]
        public string Algorithm { get; set; } = "BFS";
    }
}