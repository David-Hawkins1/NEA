namespace NEA.Controllers;

public enum ConnectionState
{
    NotAcquired,
    Connecting,
    Connected,
}
public class ConnectionController
{
    private readonly PlayerController _player;
    private readonly FlowerController _flower;

    public ConnectionState State { get; private set; }
        = ConnectionState.NotAcquired;

    public ConnectionController(
        PlayerController player,
        FlowerController flower)
    {
        _player = player;
        _flower = flower;
    }

    public void CollectFlower()
    {
        if (State != ConnectionState.NotAcquired)
            return;

        State = ConnectionState.Connecting;

        _flower.StartCollection();

        CompleteConnection();
    }

    public void CompleteConnection()
    {
        if (State != ConnectionState.Connecting)
            return;

        State = ConnectionState.Connected;

        _player.UnlockFlowerAbilities();
        _flower.AttachToPlayer();
    }
}