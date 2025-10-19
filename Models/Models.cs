using System.Collections.Concurrent;
namespace SenSen.Models;
public class Room
{
    public string Name { get; }
    //player id and the object of players
    public ConcurrentDictionary<string, Player> Players { get; } = new();

    public Room(string name)
    {
        Name = name;
    }

    public List<string> ShuffleAnswers()
    {
        var players = Players.Values.ToList();
    
        var whos = players.Select(p => p.Answer!.Who).OrderBy(a => Guid.NewGuid()).ToList();
        var wheres = players.Select(p => p.Answer!.Where).OrderBy(a => Guid.NewGuid()).ToList();
        var doings = players.Select(p => p.Answer!.Doing).OrderBy(a => Guid.NewGuid()).ToList();
        var whens = players.Select(p => p.Answer!.When).OrderBy(a => Guid.NewGuid()).ToList();  // new
    
        var results = new List<string>();
        for (int i = 0; i < players.Count; i++)
        {
            var p = players[i];
            results.Add($"{p.Name} با {whos[i]} در {wheres[i]} در زمان {whens[i]} داشت {doings[i]}!");
        }
    
        return results;
    }

}

public class Player
{
    public string Name { get; }
    public bool IsReady { get; set; }
    public Answer? Answer { get; set; }
    public string ConnectionId { get; }  // Add this

    public Player(string name, string connectionId)
    {
        Name = name;
        ConnectionId = connectionId;
    }
}


public class Answer
{
    public string Who { get; }
    public string Where { get; }
    public string Doing { get; }
    public string When { get; }  // new field

    public Answer(string who, string where, string doing, string when)
    {
        Who = who;
        Where = where;
        Doing = doing;
        When = when;  // assign new field
    }
}

