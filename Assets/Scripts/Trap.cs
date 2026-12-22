public class Trap : Interactable
{
    protected override void Apply(PlayerController player)
    {
        player.TakeDamage(amount);
    }

    public override string Describe()
    {
        return base.Describe() + amount + " hasar verir";
    }
}
