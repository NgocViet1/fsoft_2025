using Microsoft.Extensions.Caching.Memory;
 
public class OnlineUserTracker
{
    private readonly IMemoryCache _cache;
    private readonly TimeSpan _timeout = TimeSpan.FromMinutes(10);
 
    public OnlineUserTracker(IMemoryCache cache)
    {
        _cache = cache;
    }
 
    public void MarkOnline(int userId)
    {
        _cache.Set($"OnlineUser_{userId}", true, _timeout);
 
        var list = _cache.Get<List<int>>("OnlineUserList") ?? new List<int>();
        if (!list.Contains(userId))
        {
            list.Add(userId);
            _cache.Set("OnlineUserList", list, _timeout);
        }
    }
 
    public List<int> GetOnlineUserIds()
    {
        var list = _cache.Get<List<int>>("OnlineUserList") ?? new List<int>();
        return list.Where(id => _cache.TryGetValue($"OnlineUser_{id}", out _)).ToList();
    }
 
    public void MarkOffline(int userId)
{
    _cache.Remove($"OnlineUser_{userId}");
 
    var list = _cache.Get<List<int>>("OnlineUserList") ?? new List<int>();
    if (list.Contains(userId))
    {
        list.Remove(userId);
        _cache.Set("OnlineUserList", list, _timeout);
    }
}
 
}
 