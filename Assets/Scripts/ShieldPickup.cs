public class ShieldPickup : Interactable
{
    protected override void Apply(PlayerController player)
    {
        base.Apply(player);
        player.AddShield(amount);
    }
}
