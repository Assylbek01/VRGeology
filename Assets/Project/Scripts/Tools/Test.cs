#if UNITY_EDITOR
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;
using System.Reflection;
using System.Collections;
using UnityEditor;
using System.Text;
using UnityEngine.Networking;

public class Test : MonoBehaviour
{
    [SerializeField] private Locale sourceLocale;
    [SerializeField] private Locale targetLocale;
    [SerializeField] private StringTableCollection sourceCollection;

    [ContextMenu("Сбросить sourceCollection столбец locale")]
    private void ClearTableByLocale()
    {
        if (sourceCollection == null || sourceLocale == null)
        {
            Debug.LogError("StringTableCollection или Locale не назначен.");
            return;
        }

        StringTable targetTable = sourceCollection.GetTable(sourceLocale.Identifier) as StringTable;

        if (targetTable == null)
        {
            Debug.LogError($"Строковая таблица для локали '{sourceLocale.name}' не найдена.");
            return;
        }

        Debug.Log($"--- Вывод и сброс текстов для локали: {sourceLocale.name} (Таблица: {targetTable.TableCollectionName}) ---");

        System.Type sharedDataType = targetTable.SharedData.GetType();
        FieldInfo entriesField = null;
        string fieldName = "";

        entriesField = sharedDataType.GetField("m_Entries", BindingFlags.Instance | BindingFlags.NonPublic);
        if (entriesField != null) { fieldName = "m_Entries"; }

        if (entriesField == null)
        {
            entriesField = sharedDataType.GetField("Entries", BindingFlags.Instance | BindingFlags.NonPublic);
            if (entriesField != null) { fieldName = "Entries"; }
        }

        if (entriesField == null)
        {
            Debug.LogError("Критическая ошибка: Не удалось найти внутреннее поле с записями.");
            return;
        }

        IEnumerable sharedEntriesCollection = entriesField.GetValue(targetTable.SharedData) as IEnumerable;

        if (sharedEntriesCollection == null)
        {
            Debug.LogError($"Поле '{fieldName}' не является IEnumerable.");
            return;
        }

        int count = 0;

        foreach (var item in sharedEntriesCollection)
        {
            if (item == null) continue;

            PropertyInfo keyProperty = item.GetType().GetProperty("Key");
            PropertyInfo idProperty = item.GetType().GetProperty("Id");

            if (keyProperty == null || idProperty == null)
                continue;

            string key = keyProperty.GetValue(item) as string;
            long keyId = (long)idProperty.GetValue(item);

            StringTableEntry localizedEntry = targetTable.GetEntry(keyId);

            if (localizedEntry == null)
            {
                Debug.LogWarning($"Ключ: {key} не имеет локализованной записи в '{sourceLocale.name}'.");
                continue;
            }

            string oldValue = localizedEntry.LocalizedValue;
            localizedEntry.Value = "";

            Debug.Log($"Сброшен ключ: {key} | Было: \"{oldValue}\"");

            count++;
        }

        // Отмечаем таблицу как изменённую
        EditorUtility.SetDirty(targetTable);

        // Сохраняем изменения
        AssetDatabase.SaveAssets();

        Debug.Log($"--- Завершено: Сброшено {count} строк. ---");
    }

    [ContextMenu("Перевести и сохранить")]
    private void TranslateTableEntries()
    {
        if (sourceCollection == null || sourceLocale == null || targetLocale == null)
        {
            Debug.LogError("Назначь все поля: локали и таблицы.");
            return;
        }

        var sourceTable = sourceCollection.GetTable(sourceLocale.Identifier) as StringTable;

        if (sourceTable == null)
        {
            Debug.LogError("Не удалось найти таблицы для локалей.");
            return;
        }

        StartCoroutine(TranslateEntriesCoroutine(sourceTable));
    }

    private IEnumerator TranslateEntriesCoroutine(StringTable sourceTable)
    {
        // Получаем таблицу назначения
        var targetTable = sourceCollection.GetTable(targetLocale.Identifier) as StringTable;
        if (targetTable == null)
        {
            Debug.LogError("❌ Не удалось найти таблицу для targetLocale.");
            yield break;
        }

        foreach (var sharedEntry in sourceTable.SharedData.Entries)
        {
            string key = sharedEntry.Key;
            var sourceEntry = sourceTable.GetEntry(key);

            if (sourceEntry == null || string.IsNullOrEmpty(sourceEntry.Value))
                continue;

            string sourceText = sourceEntry.Value;

            // Проверяем запись в таблице перевода
            var targetEntry = targetTable.GetEntry(key);

            // 🧠 Если перевод уже есть — пропускаем
            if (targetEntry != null && !string.IsNullOrEmpty(targetEntry.Value))
            {
                Debug.Log($"⏩ Пропущено: ключ '{key}' уже переведён ({targetEntry.Value})");
                continue;
            }

            Debug.Log($"Переводим ключ: {key} | Текст: {sourceText}");

            string translatedText = null;
            yield return StartCoroutine(TranslateWithOpenAI(sourceText, "ru", "en", result => translatedText = result));

            if (!string.IsNullOrEmpty(translatedText))
            {
                if (targetEntry == null)
                {
                    targetEntry = targetTable.AddEntry(key, translatedText);
                    Debug.Log($"➕ Создана новая запись: {key} ➜ {translatedText}");
                }
                else
                {
                    targetEntry.Value = translatedText;
                    Debug.Log($"✔ Переведено: {sourceText} ➜ {translatedText}");
                }
            }
            else
            {
                Debug.LogWarning($"❌ Не удалось перевести: {sourceText}");
            }

            // Пауза между запросами — чтобы не превысить лимиты
            yield return new WaitForSeconds(0.5f);
        }

        // Сохраняем изменения
        EditorUtility.SetDirty(targetTable);
        AssetDatabase.SaveAssets();

        Debug.Log("✅ Перевод завершён и сохранён в таблице целевой локали.");
    }

    private IEnumerator TranslateWithOpenAI(string text, string sourceLang, string targetLang, System.Action<string> callback)
    {
        string apiKey = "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";
        string url = "https://api.openai.com/v1/chat/completions";

        OpenAIRequest requestData = new OpenAIRequest
        {
            model = "gpt-4o-mini",
            messages = new OpenAIMessage[]
            {
            new OpenAIMessage { role = "system", content = $"You are a translation assistant. Translate the following text from {sourceLang} to {targetLang}. Respond with translation only." },
            new OpenAIMessage { role = "user", content = text }
            }
        };

        string jsonData = JsonUtility.ToJson(requestData);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);

        using (UnityWebRequest www = new UnityWebRequest(url, "POST"))
        {
            www.uploadHandler = new UploadHandlerRaw(bodyRaw);
            www.downloadHandler = new DownloadHandlerBuffer();
            www.SetRequestHeader("Content-Type", "application/json");
            www.SetRequestHeader("Authorization", "Bearer " + apiKey);

            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("OpenAI translation error: " + www.error + "\n" + www.downloadHandler.text);
                callback(null);
            }
            else
            {
                var responseJson = www.downloadHandler.text;
                var result = JsonUtility.FromJson<OpenAIResponse>(responseJson);
                if (result != null && result.choices != null && result.choices.Length > 0)
                {
                    callback(result.choices[0].message.content.Trim());
                }
                else
                {
                    Debug.LogWarning("⚠️ Не удалось распарсить ответ OpenAI:\n" + responseJson);
                    callback(null);
                }
            }
        }
    }

    [System.Serializable]
    private class OpenAIResponse
    {
        public Choice[] choices;
    }

    [System.Serializable]
    private class Choice
    {
        public Message message;
    }

    [System.Serializable]
    private class Message
    {
        public string role;
        public string content;
    }

    [System.Serializable]
    private class OpenAIMessage
    {
        public string role;
        public string content;
    }

    [System.Serializable]
    private class OpenAIRequest
    {
        public string model;
        public OpenAIMessage[] messages;
    }

}
#endif