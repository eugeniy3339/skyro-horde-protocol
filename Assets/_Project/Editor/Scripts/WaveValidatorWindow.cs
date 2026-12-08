using HordeProtocol.Data;
using HordeProtocol.Tests;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace HordeProtocol.Editor
{
    public sealed class WaveValidatorWindow : EditorWindow
    {
        [MenuItem("Horde/Validate Waves")]
        public static void Open()
        {
            GetWindow<WaveValidatorWindow>("Wave validator");
        }

        private void OnGUI()
        {
            if (GUILayout.Button("Validate"))
            {
                if(!WavesValidator.Validate(out List<(string, WaveDefenition)> errorsLogs))
                {
                    foreach(var errorsLog in errorsLogs)
                    {
                        Debug.LogError(errorsLog.Item1, errorsLog.Item2);
                    }
                }
            }
        }
    }
}
