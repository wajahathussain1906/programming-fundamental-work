using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GamingAndAnimationClass.Entities;

namespace GamingAndAnimationClass.Core
{
    /// <summary>
    /// Manages all game entities, spawning, collision checks, score, and win/loss state.
    /// </summary>
    public class Game
    {
        public Player Player { get; private set; }
        public List<Enemy> Enemies { get; private set; }
        public List<Bullet> Bullets { get; private set; }
        public List<Meteor> Meteors { get; private set; }
        public DifficultySettings Settings { get; private set; }

        public int Score { get; private set; }
        public bool IsGameOver { get; private set; }
        public bool IsVictory { get; private set; }

        private readonly Random random = new Random();
        private int meteorSpawnTimer;

        public Game(DifficultyLevel difficulty)
        {
            Settings = new DifficultySettings(difficulty);
            Enemies = new List<Enemy>();
            Bullets = new List<Bullet>();
            Meteors = new List<Meteor>();
        }

        /// <summary>
        /// Sets up or resets the game entities on the given form controls collection.
        /// </summary>
        public void Initialize(Control.ControlCollection controls, int formWidth, int formHeight)
        {
            ClearAllObjects(controls);

            Score = 0;
            IsGameOver = false;
            IsVictory = false;
            meteorSpawnTimer = 0;

            // Create player near bottom center
            int playerWidth = 76;
            int playerHeight = 60;
            Point playerStart = new Point((formWidth - playerWidth) / 2, formHeight - playerHeight - 40);
            Player = new Player(
                Properties.Resources.playerShip,
                playerStart,
                new Size(playerWidth, playerHeight),
                speed: 12,
                maxHealth: Settings.PlayerHealth,
                fireCooldownTicks: 5
            );
            controls.Add(Player.Sprite);
            controls.Add(Player.HealthBar);

            // Spawn enemies based on selected difficulty
            SpawnEnemies(controls, formWidth);
        }

        private void SpawnEnemies(Control.ControlCollection controls, int formWidth)
        {
            int enemyWidth = 68;
            int enemyHeight = 56;
            int count = Settings.EnemyCount;
            int usableWidth = Math.Max(200, formWidth - 80);
            int spacing = usableWidth / count;

            Image[] enemySprites = new Image[]
            {
                Properties.Resources.enemyGreen,
                Properties.Resources.enemyOrange,
                Properties.Resources.enemyRed
            };

            for (int i = 0; i < count; i++)
            {
                int x = 40 + (i * spacing) + Math.Max(0, (spacing - enemyWidth) / 2);
                int y = 55 + ((i % 2) * 65);
                bool startRight = (i % 2 == 0);
                int fireOffset = (i * 7) % Settings.EnemyFireInterval;
                Image enemyImg = enemySprites[i % enemySprites.Length];

                Enemy enemy = new Enemy(
                    enemyImg,
                    new Point(x, y),
                    new Size(enemyWidth, enemyHeight),
                    Settings.EnemySpeed,
                    Settings.EnemyHealth,
                    Settings.EnemyFireInterval,
                    fireOffset,
                    startRight,
                    scoreValue: 20
                );

                Enemies.Add(enemy);
                controls.Add(enemy.Sprite);
            }
        }

        /// <summary>
        /// Runs one frame/tick of game logic: movement, firing, spawning, and collisions.
        /// </summary>
        public void Update(Control.ControlCollection controls, int formWidth, int formHeight)
        {
            if (IsGameOver) return;

            // 1. Update player & check player firing
            Player.Update(formWidth, formHeight);
            if (Player.WantsToFire())
            {
                Bullet playerBullet = Player.CreateBullet(Properties.Resources.laserBlue);
                Bullets.Add(playerBullet);
                controls.Add(playerBullet.Sprite);
            }

            // 2. Update enemies & enemy firing
            foreach (Enemy enemy in Enemies)
            {
                enemy.Update(formWidth, formHeight);
                if (enemy.ShouldFire())
                {
                    Bullet enemyBullet = enemy.CreateBullet(
                        Properties.Resources.laserRed,
                        Settings.EnemyBulletSpeed,
                        Settings.EnemyDamage
                    );
                    Bullets.Add(enemyBullet);
                    controls.Add(enemyBullet.Sprite);
                }
            }

            // 3. Spawn meteors periodically
            meteorSpawnTimer++;
            if (meteorSpawnTimer >= Settings.MeteorSpawnInterval)
            {
                meteorSpawnTimer = 0;
                SpawnMeteor(controls, formWidth);
            }

            // 4. Update bullets and meteors
            foreach (Bullet bullet in Bullets)
            {
                bullet.Update(formWidth, formHeight);
            }

            foreach (Meteor meteor in Meteors)
            {
                meteor.Update(formWidth, formHeight);
            }

            // 5. Handle collisions
            HandleCollisions();

            // 6. Remove destroyed or off-screen objects from memory and the form
            CleanupInactive(controls);

            // 7. Check Win / Loss conditions
            if (!Player.IsActive || Player.Health <= 0)
            {
                IsGameOver = true;
                IsVictory = false;
            }
            else if (Enemies.Count == 0)
            {
                IsGameOver = true;
                IsVictory = true;
            }
        }

        private void SpawnMeteor(Control.ControlCollection controls, int formWidth)
        {
            int meteorSize = 44;
            int x = random.Next(20, Math.Max(30, formWidth - meteorSize - 20));
            Meteor meteor = new Meteor(
                Properties.Resources.meteorBrown,
                new Point(x, -meteorSize),
                new Size(meteorSize, meteorSize),
                Settings.MeteorSpeed,
                Settings.MeteorDamage,
                scoreValue: 5
            );
            Meteors.Add(meteor);
            controls.Add(meteor.Sprite);
        }

        private void HandleCollisions()
        {
            Rectangle playerBounds = Player.GetBounds();

            foreach (Bullet bullet in Bullets)
            {
                if (!bullet.IsActive) continue;
                Rectangle bulletBounds = bullet.GetBounds();

                if (bullet.IsPlayerBullet)
                {
                    // Check player bullet vs enemies
                    foreach (Enemy enemy in Enemies)
                    {
                        if (enemy.IsActive && bulletBounds.IntersectsWith(enemy.GetBounds()))
                        {
                            bullet.IsActive = false;
                            enemy.TakeDamage(bullet.Damage);
                            if (!enemy.IsActive)
                            {
                                Score += enemy.ScoreValue;
                            }
                            break;
                        }
                    }

                    if (!bullet.IsActive) continue;

                    // Check player bullet vs meteors
                    foreach (Meteor meteor in Meteors)
                    {
                        if (meteor.IsActive && bulletBounds.IntersectsWith(meteor.GetBounds()))
                        {
                            bullet.IsActive = false;
                            meteor.IsActive = false;
                            Score += meteor.ScoreValue;
                            break;
                        }
                    }
                }
                else
                {
                    // Enemy bullet vs player
                    if (bulletBounds.IntersectsWith(playerBounds))
                    {
                        bullet.IsActive = false;
                        Player.TakeDamage(bullet.Damage);
                    }
                }
            }

            // Meteors vs player
            foreach (Meteor meteor in Meteors)
            {
                if (meteor.IsActive && meteor.GetBounds().IntersectsWith(playerBounds))
                {
                    meteor.IsActive = false;
                    Player.TakeDamage(meteor.Damage);
                }
            }
        }

        private void CleanupInactive(Control.ControlCollection controls)
        {
            for (int i = Bullets.Count - 1; i >= 0; i--)
            {
                if (!Bullets[i].IsActive)
                {
                    Bullets[i].Destroy(controls);
                    Bullets.RemoveAt(i);
                }
            }

            for (int i = Enemies.Count - 1; i >= 0; i--)
            {
                if (!Enemies[i].IsActive)
                {
                    Enemies[i].Destroy(controls);
                    Enemies.RemoveAt(i);
                }
            }

            for (int i = Meteors.Count - 1; i >= 0; i--)
            {
                if (!Meteors[i].IsActive)
                {
                    Meteors[i].Destroy(controls);
                    Meteors.RemoveAt(i);
                }
            }
        }

        public void ClearAllObjects(Control.ControlCollection controls)
        {
            if (Player != null)
            {
                Player.Destroy(controls);
                Player = null;
            }

            foreach (Enemy enemy in Enemies)
            {
                enemy.Destroy(controls);
            }
            Enemies.Clear();

            foreach (Bullet bullet in Bullets)
            {
                bullet.Destroy(controls);
            }
            Bullets.Clear();

            foreach (Meteor meteor in Meteors)
            {
                meteor.Destroy(controls);
            }
            Meteors.Clear();
        }
    }
}
