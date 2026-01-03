var limiter  = new RateLimiter();

Console.WriteLine(limiter.IsAllowed("user1"));
Console.WriteLine(limiter.IsAllowed("user1"));
Console.WriteLine(limiter.IsAllowed("user1"));
Console.WriteLine(limiter.IsAllowed("user1"));
Console.WriteLine(limiter.IsAllowed("user1"));
Console.WriteLine(limiter.IsAllowed("user1"));


public class RateLimiter
{

private Dictionary<String, List<DateTime>> _userRequests = new();

public bool IsAllowed(string userId)
{
    if (!_userRequests.ContainsKey(userId))
    {
        _userRequests[userId] = new List<DateTime>();
    }

    var requests = _userRequests[userId];
    requests.RemoveAll(r => (DateTime.Now - r).TotalSeconds > 60);

    if (requests.Count < 5)
    {
        requests.Add(DateTime.Now);
        return true;
    }
    else
    {
        return false;
    }
}

}
    

