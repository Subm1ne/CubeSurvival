public class ShieldPickup : Interactable
{
    protected override void Apply(PlayerController player)
    {
        player.AddShield(amount);
    }

    public override string Describe()
    {
        return base.Describe() + amount + " kalkan verir";
    }
}
