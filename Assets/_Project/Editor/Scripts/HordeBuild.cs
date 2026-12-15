using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace HordeProtocol.Editor
{
    public class HordeBuild
    {
        private const string PerfDisasterScene = "Assets/_Project/PerfDisaster/PerfDisaster.unity";
        private const string PerfDisasterPath = "Builds/PerfDisaster/PerfDisaster.exe";

        [MenuItem("Horde/Build/Perf Disaster (Development)")]
        public static void BuildPerfDisasterFromMenu() => BuildPerfDisaster();

        private static bool BuildPerfDisaster()
        {
            var options = new BuildPlayerOptions
            {
                scenes = new[] { PerfDisasterScene },
                locationPathName = PerfDisasterPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development | BuildOptions.ConnectWithProfiler
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[HordeBuild] Perf Disaster (Development): {report.summary.outputPath}");
                return true;
            }

            Debug.LogError($"[HordeBuild] Perf Disaster zlyhal: {report.summary.result}, chýb: {report.summary.totalErrors}.");
            return false;
        }
    }
}
