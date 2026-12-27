using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEditor;

public class CardSwapper : MonoBehaviour
{
    TurnManager turnManager;

    public List<GameObject> activeChildren;
    public List<GameObject> swapChildren;

    GameObject activeObj;
    GameObject swapObj;

    void Start()
    {
        turnManager = GetComponent<TurnManager>();
    }

    public void SwitchCreature(TMP_Dropdown d)
    {
        if (!turnManager.isTurn || turnManager.slots.Count() <= 0) return;

        activeObj = turnManager.activeSlot.gameObject;
        swapObj = turnManager.slots[d.value].gameObject;

        GameObject tempActive = GameObjectUtility.DuplicateGameObject(activeObj);
        tempActive.transform.SetParent(null);
        tempActive.name = activeObj.name;

        GameObject tempSwap = GameObjectUtility.DuplicateGameObject(swapObj);
        tempSwap.transform.SetParent(null);
        tempSwap.name = swapObj.name;


        if (tempSwap.GetComponent<SlotManager>().creature == null) return;

        int i1 = tempActive.transform.childCount;
        int i2 = tempSwap.transform.childCount;

        int n1 = 0;
        int n2 = 0;

        while (n1 < i1)
        {
            activeChildren.Add(tempActive.transform.GetChild(n1).gameObject);

            n1++;
        }
        while (n2 < i2)
        {
            swapChildren.Add(tempSwap.transform.GetChild(n2).gameObject);

            n2++;
        }

        foreach(Transform child in activeObj.transform)
        {
            Destroy(child.gameObject);
        }
        foreach (Transform child in swapObj.transform)
        {
            Destroy(child.gameObject);
        }
        
        foreach (GameObject child in activeChildren)
        {
            Instantiate(child, swapObj.transform);
        }
        foreach (GameObject child in swapChildren)
        {
            Instantiate(child, activeObj.transform);
        }

        Destroy(tempActive);
        Destroy(tempSwap);

        SlotManager activeSlot = activeObj.GetComponent<SlotManager>();
        SlotManager swapSlot = swapObj.GetComponent<SlotManager>();

        activeSlot.creatureSlot = activeObj.transform.GetChild(0).gameObject;
        activeSlot.healthImage = activeObj.transform.GetChild(7).GetComponent<UnityEngine.UI.Image>();

        swapSlot.creatureSlot = swapObj.transform.GetChild(0).gameObject;
        swapSlot.healthImage = swapObj.transform.GetChild(7).GetComponent<UnityEngine.UI.Image>();

        activeSlot.updateCreature();
        activeSlot.updateCreature();
    }
}
