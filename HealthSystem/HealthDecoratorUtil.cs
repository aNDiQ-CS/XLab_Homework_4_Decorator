namespace XLabDiablo.HealthSystem
{
    public static class HealthDecoratorUtil
    {
        public static bool HasArmor(IHealthComponent comp)
        {
            if (comp == null) return false;
            if (comp is IArmor) return true;
            if (comp is HealthDecorator hd) return HasArmor(hd.Inner);
            return false;
        }
    }
}
