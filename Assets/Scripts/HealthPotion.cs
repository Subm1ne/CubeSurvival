public class HealthPotion : Interactable
{
    protected override void Apply(PlayerController player)
    {
        player.Heal(amount);
    }

    public override string Describe()
    {
        return base.Describe() + amount + " can verir";
    }
}
