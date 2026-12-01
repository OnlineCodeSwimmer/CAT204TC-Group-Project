using System.Collections.Generic;
using System.IO;
using System;
using UnityEngine;

public class RunPurchaseLog : MonoBehaviour
{
    [Serializable]
    private class InventoryEntry
    {
        public int round;
        public string cardName;
        public string cardType;
        public string description;
    }

    [Serializable]
    private class RunReport
    {
        public string runId;
        public List<InventoryEntry> inventoryEntries = new List<InventoryEntry>();
    }

    [SerializeField] private bool enableLogging;

    private RunReport report = new RunReport();

    private void OnEnable()
    {
        if (enableLogging) Export();
    }

    public void RecordInventoryEntry(int round, string cardName, string cardType, string description)
    {
        if (!enableLogging || !isActiveAndEnabled) return;

        InventoryEntry entry = new InventoryEntry();
        entry.round = round;
        entry.cardName = cardName;
        entry.cardType = cardType;
        entry.description = description;
        report.inventoryEntries.Add(entry);
        Export();
    }

    private void Export()
    {
        if (string.IsNullOrEmpty(report.runId)) report.runId = Guid.NewGuid().ToString("N");

        string gameFolder = Path.GetDirectoryName(Application.dataPath);
        string folder = Path.Combine(gameFolder, "PurchaseReports");
        string path = Path.Combine(folder, "run-" + report.runId + ".json");

        try
        {
            Directory.CreateDirectory(folder);
            File.WriteAllText(path, JsonUtility.ToJson(report, true));
            Debug.Log("Inventory report saved to " + path);
        }
        catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
        {
            Debug.LogError("Could not save inventory report to " + path + ": " + exception.Message, this);
        }
    }
}
