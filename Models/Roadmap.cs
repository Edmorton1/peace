namespace App.Models;

public class RoadMap
{
    public Form Form { get; set; } = new();
    public List<Step> Steps { get; set; } = [];
}
