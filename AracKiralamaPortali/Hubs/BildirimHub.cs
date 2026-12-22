using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AracKiralamaPortali.Hubs
{
    public class BildirimHub : Hub
    {
        private static int _onlineCount = 0;

        public override async Task OnConnectedAsync()
        {
            Interlocked.Increment(ref _onlineCount);
            if (Context.User != null && Context.User.IsInRole("Admin"))
                await Groups.AddToGroupAsync(Context.ConnectionId, "Yoneticiler");

            await Clients.Group("Yoneticiler").SendAsync("CevrimiciSayisi", _onlineCount);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            Interlocked.Decrement(ref _onlineCount);
            await Clients.Group("Yoneticiler").SendAsync("CevrimiciSayisi", _onlineCount);
            await base.OnDisconnectedAsync(exception);
        }

        [Authorize(Roles = "Admin")]
        public async Task DuyuruGonder(string mesaj)
        {
            if (string.IsNullOrWhiteSpace(mesaj)) return;
            await Clients.All.SendAsync("Duyuru", mesaj.Trim());
        }
    }
}
