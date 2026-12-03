using System.IO;
using UnityEditor;
using UnityEngine;
#if UNITY_EDITOR

namespace BigDreamLab
{
    public class Rename : MonoBehaviour
    {
        [MenuItem("Tools/Do")]
        public static void Do()
        {
            var path = "D:/Work/BigDream/VRGeology/Assets/Project/Source/AudioTips/en-US";
            var currentEnd = "_en.mp3";
            var targetEnd = "_en-US.mp3";
            var files = Directory.GetFiles(path);
            foreach (var file in files)
            {
                if (file.EndsWith(currentEnd))
                {
                    string newName = file.Replace(currentEnd, targetEnd);

                    if (File.Exists(newName))
                        continue;

                    File.Move(file, newName);

                }
            }
        }
    }
}

#endif