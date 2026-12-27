using UnityEngine;

public class Resource : MonoBehaviour
{
    public ResourceType type;

    SlotManager slotManager;

    void Start()
    {
        slotManager = GetComponentInParent<SlotManager>();
        if (slotManager == null) return;

        slotManager.resourceCards.Add(gameObject);
        slotManager.resources.Add(type);
    }
    public void RemoveResource()
    {
        slotManager.resources.Remove(type);
        Destroy(gameObject);
    }
}
