public class BombSpawner : ObjectSpawner<Bomb>
{
    protected override void ActionOnGet(Bomb bomb)
    {
        bomb.ResetVelocity();
        bomb.SetColor(Prefab.GetColor());

        base.ActionOnGet(bomb);
    }
}
