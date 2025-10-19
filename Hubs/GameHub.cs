using Microsoft.AspNetCore.SignalR;
using SenSen.Models;
using System.Collections.Concurrent;

namespace SenSen.Hubs;
public class GameHub : Hub
{
    // در حافظه (InMemory) وضعیت اتاق‌ها و بازیکنان را نگه می‌داریم
    private static ConcurrentDictionary<string, Room> Rooms = new();

    public async Task JoinRoom(string roomName, string userName)
    {
        var room = Rooms.GetOrAdd(roomName, _ => new Room(roomName));
        room.Players.TryAdd(Context.ConnectionId, new Player(userName));

        await Groups.AddToGroupAsync(Context.ConnectionId, roomName);
        await Clients.Group(roomName).SendAsync("PlayerJoined", userName, room.Players.Values.Select(p => p.Name));
    }

    public async Task SetReady(string roomName)
    {
        var room = Rooms[roomName];
        room.Players[Context.ConnectionId].IsReady = true;

        if (room.Players.Values.All(p => p.IsReady))
        {
            await Clients.Group(roomName).SendAsync("AllReady");
        }
    }

    public async Task SubmitForm(string roomName, string who, string where, string doing, string when)
    {
        var room = Rooms[roomName];
        var player = room.Players[Context.ConnectionId];
        player.Answer = new Answer(who, where, doing, when);  // include new field
    
        if (room.Players.Values.All(p => p.Answer is not null))
        {
            var shuffled = room.ShuffleAnswers();  // we’ll update this too
            await Clients.Group(roomName).SendAsync("ShowResults", shuffled);
        }
    }


    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        foreach (var room in Rooms.Values)
        {
            if (room.Players.TryRemove(Context.ConnectionId, out var player))
            {
                await Clients.Group(room.Name).SendAsync("PlayerLeft", player.Name);
            }
        }
    }
}
