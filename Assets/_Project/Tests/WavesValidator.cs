using HordeProtocol.Data;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace HordeProtocol.Tests
{
    public static class WavesValidator
    {
        public static bool Validate()
        {
            return Validate(out var errorsLogs);
        }

        public static bool Validate(out List<(string, WaveDefenition)> errorsLogs)
        {
            var guids = AssetDatabase.FindAssets("t:" + "WaveDefenition");
            bool success = true;
            errorsLogs = new List<(string, WaveDefenition)>();

            for(int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                var asset = (WaveDefenition)AssetDatabase.LoadAssetAtPath(path, typeof(WaveDefenition));

                if(!ValidateScriptableObject(asset, out string errorsLog))
                {
                    success = false;
                    errorsLogs.Add((errorsLog, asset));
                }
            }

            return success;
        }

        private static bool ValidateScriptableObject(WaveDefenition waveDefenition, out string errorsLog)
        {
            bool success = true;
            errorsLog = string.Empty;

            foreach (var enemyToSpawn in waveDefenition.EnemiesToSpawn)
            {
                if (enemyToSpawn.EnemyDefenition == null) {
                    errorsLog += ("--> Enemy Defenition is not setted up in " + waveDefenition.name + "!!! If you dont set it up correctly your enemy wont be spawned. \n");
                    success = false;
                }
                if (enemyToSpawn.Count <= 0) {
                    errorsLog += ("--> Enemies count to spawn is setuped to 0 or less in " + waveDefenition.name + "!!! If you dont set it up correctly your enemy wont be spawned. \n");
                    success = false;
                }
            }

            return success;
        }
    }
}
