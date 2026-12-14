public class HealthPotion : Interactable
{
    protected override void Apply(PlayerController player)
    {
        base.Apply(player);
        player.Heal(amount);
    }
}
