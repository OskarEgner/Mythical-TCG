using UnityEngine;

public class Resource : MonoBehaviour, IResUpd
{
    public ResourceType type;

    SlotManager slotManager;

    void Start()
    {
        slotManager = GetComponentInParent<SlotManager>();
        if (slotManager == null) return;

        slotManager.updateCreature();
    }
    public void UpdateResources()
    {
        slotManager = GetComponentInParent<SlotManager>();
        if (slotManager == null) return;

        slotManager._resourceCards.Add(gameObject);
        slotManager._resources.Add(type);
    }
    public void RemoveResource()
    {
        slotManager._resources.Remove(type);
        Destroy(gameObject);
    }
}
