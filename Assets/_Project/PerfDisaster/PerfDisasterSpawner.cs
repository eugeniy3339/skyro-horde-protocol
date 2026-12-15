using System.Collections.Generic;
using UnityEngine;

namespace HordeProtocol.PerfDisaster
{
    // Celú scénu postaví z kódu: jadro s vežou, nepriateľov a šablónu strely. Žiadne assety.
    [RequireComponent(typeof(PerfDisasterHud))]
    public sealed class PerfDisasterSpawner : MonoBehaviour
    {
        public static PerfDisasterSpawner Instance { get; private set; }

        [SerializeField] private int enemyCount = 300;
        [SerializeField] private float spawnRadius = 9f;
        [SerializeField] private float enemyScale = 0.25f;
        [SerializeField] private float enemySpeed = 1.5f;

        private static Sprite square;
        private readonly List<PerfDisasterEnemy> enemies = new List<PerfDisasterEnemy>();

        public IReadOnlyList<PerfDisasterEnemy> Enemies => enemies;
        public float EnemySpeed => enemySpeed;
        public PerfDisasterTurret Turret { get; private set; }
        public GameObject ProjectileTemplate { get; private set; }

        public static Sprite Square
        {
            get
            {
                if (square == null)
                {
                    var texture = new Texture2D(4, 4) { filterMode = FilterMode.Point };
                    var pixels = new Color32[16];
                    for (int i = 0; i < pixels.Length; i++)
                    {
                        pixels[i] = new Color32(255, 255, 255, 255);
                    }

                    texture.SetPixels32(pixels);
                    texture.Apply();
                    square = Sprite.Create(texture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
                }

                return square;
            }
        }

        [SerializeField] private Material referenceMaterial;
        [SerializeField] private Color bodyColor = new Color(1f, 0.35f, 0.35f);
        public Material enemyBodyMaterial { get; private set; }
        [SerializeField] private Color flightColor = new Color(1f, 0.35f, 0.35f);
        public Material bulletFlightMaterial { get; private set; }
        public Material flashMaterial { get; private set; }

        public Transform transform { get; private set; }

        [SerializeField] private Color coreColor;

        private void Awake()
        {
            transform = base.transform;
            Instance = this;

            enemyBodyMaterial = new Material(referenceMaterial);
            enemyBodyMaterial.color = bodyColor;

            bulletFlightMaterial = new Material(referenceMaterial);
            bulletFlightMaterial.color = flightColor;

            flashMaterial = new Material(referenceMaterial);
            flashMaterial.color = Color.white;


            // Bez VSync a bez limitu FPS, aby sa zmena prejavila aj na FPS, nielen v Profileri.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;

            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.orthographic = true;
                cam.orthographicSize = spawnRadius + 1f;
            }

            ProjectileTemplate = CreateSprite("ProjectileTemplate", 0.12f);
            ProjectileTemplate.AddComponent<PerfDisasterProjectile>();
            ProjectileTemplate.SetActive(false);

            GameObject core = CreateSprite("Core", 0.8f);
            core.GetComponent<SpriteRenderer>().material.color = coreColor;
            core.tag = "Player";
            core.GetComponent<SpriteRenderer>().sortingOrder = 1;
            Turret = core.AddComponent<PerfDisasterTurret>();
            Turret.Init(this);

            for (int i = 0; i < enemyCount; i++)
            {
                GameObject go = CreateSprite("Enemy", enemyScale);
                go.transform.position = RandomEdgePosition();
                var enemy = go.AddComponent<PerfDisasterEnemy>();
                enemy.Init(i);
                enemies.Add(enemy);
            }
        }

        public Vector3 RandomEdgePosition()
        {
            Vector2 direction = Random.insideUnitCircle.normalized;
            if (direction == Vector2.zero)
            {
                direction = Vector2.right;
            }

            return transform.position + (Vector3)(direction * spawnRadius);
        }

        private GameObject CreateSprite(string objectName, float scale)
        {
            var go = new GameObject(objectName);
            go.transform.SetParent(transform, false);
            go.transform.localScale = Vector3.one * scale;
            var spriteRenderer = go.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = Square;
            return go;
        }
    }
}
