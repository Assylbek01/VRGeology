using System;
#if UNITY_EDITOR
using UnityEditor.Localization;
#endif
using UnityEngine;
using UnityEngine.Localization;


namespace TaskSystem
{
    [Serializable]
    public class TaskData
    {
        [field: SerializeField] public LocalizedString Header { get; private set; }
        [field: SerializeField] public LocalizedString Description { get; private set; }
        [field: SerializeField] public bool DisableAudio { get; set; }
        [field: SerializeField] public LocalizedAsset<AudioClip> AudioDescription { get; private set; }


#if UNITY_EDITOR
        public void SetAudio()
        {
            if (Description == null || Description.TableEntryReference.KeyId == 0) return;
            
            var tableCollection = LocalizationEditorSettings.GetStringTableCollection(Description.TableReference);
            var textEntry = tableCollection.SharedData.GetEntry(Description.TableEntryReference.KeyId);

            var audiosTable = LocalizationEditorSettings.GetAssetTableCollection("Audios");
            var audioEntry = audiosTable.SharedData.GetEntry(textEntry.Key);

            if (audioEntry != null)
            {
                AudioDescription.TableReference = "Audios";
                AudioDescription.TableEntryReference = audioEntry.Key;
            }
            else
            {
                AudioDescription.TableReference = "";
                AudioDescription.TableEntryReference = "";
            }
        }
#endif
    }
}