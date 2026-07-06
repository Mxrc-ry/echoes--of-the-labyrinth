using System.Collections.Generic;
using UnityEngine;

public class PlayerKeyInventory : MonoBehaviour
{
    [Header("Visible Inventory For Testing")]
    public List<string> keysVisible = new List<string>();

    private HashSet<string> keys = new HashSet<string>();

    public void AddKey(string keyName)
    {
        if (string.IsNullOrEmpty(keyName))
        {
            Debug.LogWarning("Tried to add an empty key name.");
            return;
        }

        if (keys.Add(keyName))
        {
            keysVisible.Add(keyName);
            Debug.Log("Inventory now has key: " + keyName);
        }
        else
        {
            Debug.Log("Player already has key: " + keyName);
        }
    }

    public bool HasKey(string keyName)
    {
        return keys.Contains(keyName);
    }

    public void RemoveKey(string keyName)
    {
        if (keys.Remove(keyName))
        {
            keysVisible.Remove(keyName);
            Debug.Log("Removed key: " + keyName);
        }
    }
}