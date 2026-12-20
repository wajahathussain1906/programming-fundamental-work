namespace GamingAndAnimationClass.Core
{
    /// <summary>
    /// Supported game difficulty levels.
    /// </summary>
    public enum DifficultyLevel
    {
        Easy,
        Medium,
        Hard
    }

    /// <summary>
    /// Holds gameplay tuning values for a selected difficulty level.
    /// </summary>
    public class DifficultySettings
    {
        public DifficultyLevel Level { get; private set; }
        public int EnemyCount { get; private set; }
        public int EnemySpeed { get; private set; }
        public int EnemyHealth { get; private set; }
        public int EnemyFireInterval { get; private set; }
        public int EnemyBulletSpeed { get; private set; }
        public int MeteorSpawnInterval { get; private set; }
        public int MeteorSpeed { get; private set; }
        public int PlayerHealth { get; private set; }
        public int EnemyDamage { get; private set; }
        public int MeteorDamage { get; private set; }

        public DifficultySettings(DifficultyLevel level)
        {
            Level = level;

            switch (level)
            {
                case DifficultyLevel.Easy:
                    EnemyCount = 3;
                    EnemySpeed = 5;
                    EnemyHealth = 1;
                    EnemyFireInterval = 35;
                    EnemyBulletSpeed = 10;
                    MeteorSpawnInterval = 45;
                    MeteorSpeed = 6;
                    PlayerHealth = 100;
                    EnemyDamage = 10;
                    MeteorDamage = 10;
                    break;

                case DifficultyLevel.Medium:
                    EnemyCount = 5;
                    EnemySpeed = 8;
                    EnemyHealth = 2;
                    EnemyFireInterval = 24;
                    EnemyBulletSpeed = 14;
                    MeteorSpawnInterval = 28;
                    MeteorSpeed = 9;
                    PlayerHealth = 100;
                    EnemyDamage = 15;
                    MeteorDamage = 15;
                    break;

                case DifficultyLevel.Hard:
                    EnemyCount = 7;
                    EnemySpeed = 11;
                    EnemyHealth = 3;
                    EnemyFireInterval = 15;
                    EnemyBulletSpeed = 18;
                    MeteorSpawnInterval = 18;
                    MeteorSpeed = 12;
                    PlayerHealth = 100;
                    EnemyDamage = 20;
                    MeteorDamage = 20;
                    break;
            }
        }
    }
}
