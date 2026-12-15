using System.Linq;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UI;

namespace HordeProtocol.PerfDisaster
{
    public sealed class PerfDisasterHud : MonoBehaviour
    {
        private PerfDisasterSpawner spawner;
        private Text label;
        private float smoothedMs;

        private ProfilerRecorder mainThreadRecorder;
        private ProfilerRecorder gcAllocRecorder;
        private ProfilerRecorder drawCallsRecorder;
        private ProfilerRecorder setPassRecorder;
        private ProfilerRecorder materialCountRecorder;

        private void Awake()
        {
            spawner = GetComponent<PerfDisasterSpawner>();
        }

        private void OnEnable()
        {
            mainThreadRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread");
            gcAllocRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
            drawCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
            setPassRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
            materialCountRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Material Count");
        }

        private void OnDisable()
        {
            mainThreadRecorder.Dispose();
            gcAllocRecorder.Dispose();
            drawCallsRecorder.Dispose();
            setPassRecorder.Dispose();
            materialCountRecorder.Dispose();
        }

        private void Start()
        {
            label = CreateLabel();
        }

        private void Update()
        {
            float frameMs = mainThreadRecorder.LastValue * 1e-6f;
            smoothedMs = Mathf.Lerp(smoothedMs, frameMs, 0.1f);
            float shownMs = Mathf.Max(smoothedMs, 0.01f);

            int nearCore = spawner.Enemies.Where(e => e.transform.position.sqrMagnitude < 9f).Count();
            var closest = spawner.Enemies
                .OrderBy(e => e.transform.position.sqrMagnitude)
                .Take(3)
                .Select(e => e.name);

            label.text = "Main Thread: " + shownMs.ToString("F2") + " ms (" + (1000f / shownMs).ToString("F0") + " FPS)\n"
                + "GC Alloc v snímke: " + (gcAllocRecorder.LastValue / 1024f).ToString("F1") + " KB\n"
                + "Draw Calls: " + drawCallsRecorder.LastValue + ", SetPass Calls: " + setPassRecorder.LastValue + "\n"
                + "Materiály v pamäti: " + materialCountRecorder.LastValue + "\n"
                + "Výstrely: " + spawner.Turret.ShotsFired + "\n"
                + "Pri jadre: " + nearCore + "\n"
                + "Najbližšie: " + string.Join(", ", closest);
        }

        private static Text CreateLabel()
        {
            var canvasObject = new GameObject("PerfDisasterHud", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

            var textObject = new GameObject("Stats", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(canvasObject.transform, false);

            var rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(12f, -12f);
            rect.sizeDelta = new Vector2(560f, 220f);

            var text = textObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 18;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }
    }
}
