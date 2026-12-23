using UnityEngine;

public class Resource : MonoBehaviour
{
    public ResourceType type;

    SlotManager slotManager;

    void Start()
    {
        slotManager = GetComponentInParent<SlotManager>();
        if (slotManager == null) return;

        slotManager.resources.Add(type);
    }
    public void RemoveResource()
    {
        slotManager.resources.Remove(type);
    }
}
