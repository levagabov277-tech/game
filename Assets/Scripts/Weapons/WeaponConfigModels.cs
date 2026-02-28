using System;

namespace Project.Weapons
{
    [Serializable]
    public class WeaponConfig
    {
        public WeaponDefinition[] Weapons;
    }

    [Serializable]
    public class WeaponDefinition
    {
        public string Id;
        public string DisplayName;
        public int Damage;
        public float FireRate;
        public int MagazineSize;
    }
}
