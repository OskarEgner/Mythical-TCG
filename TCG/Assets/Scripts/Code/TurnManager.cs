using TMPro;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class TurnManager : MonoBehaviour
{
    public string playerName;

    [SerializeField] TurnManager opponent;
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] GameObject darkening;

    [Header("Game Info")]
    public bool isTurn;
    public bool isFirstTurn = true;
    public bool starts;
    public SlotManager activeSlot;
    public GameObject inactiveSlots;
    public SlotManager[] slots;

    [Header("Turn Phases")]
    public bool creaturePhase = false;
    public bool resourcePhase = false;
    public bool PowerPhase = false;
    public bool ActionPhase = false;

    [Header("Attack")]
    [SerializeField] TMP_Dropdown attackChoice;
    [SerializeField] PowerSlot power;
    public AttackType activeAttack;
    public List<ResourceType> availableRes;

    [Header("Card Info")]
    public List<GameObject> totalCreatures;

    void Awake()
    {
        if (!starts) StartTurn();
        else nameText.color = Color.red;
    }
    public void StartTurn()
    {
        if (isTurn) return;
        isTurn = true;

        darkening.SetActive(false);

        if (isFirstTurn && !starts)
        {
            creaturePhase = true;
        }
        if (isFirstTurn && starts)
        {
            creaturePhase = true;
            resourcePhase = true;
            PowerPhase = true;
        }
        else
        {
            creaturePhase = true;
            resourcePhase = true;
            PowerPhase = true;
            ActionPhase = true;
        }

        if (activeSlot._creature == null && totalCreatures.Count > 0)
        {
            
        }

        if (activeAttack == AttackType.noAttack) attackChoice.value = 0;
        if (activeAttack == AttackType.lightAttack) attackChoice.value = 1;
        if (activeAttack == AttackType.heavyAttack) attackChoice.value = 2;

        nameText.color = Color.blue;
    }
    public void PlayCreature()
    {
        if (!isTurn || !creaturePhase) return;

        if (!starts && isFirstTurn)
        {
            creaturePhase = false;
            SwitchTurn();
        }
    }
    public void PlayResource()
    {
        if (!isTurn || !resourcePhase) return;
        creaturePhase = false;
        resourcePhase = false;
    }
    public void PlayPower()
    {
        if (!isTurn || !PowerPhase) return;

        PowerPhase = false;
    }
    public void ChangeAttack()
    {
        if (!isTurn) return;

        if (attackChoice.value == 0) activeAttack = AttackType.noAttack;
        if (attackChoice.value == 1) activeAttack = AttackType.lightAttack;
        if (attackChoice.value == 2) activeAttack = AttackType.heavyAttack;
    }
    public void PlayAttack()
    {
        if (!isTurn || activeSlot._creature == null) return;

        availableRes = activeSlot._resources;

        if (activeAttack == AttackType.noAttack)
        {
            ActionPhase = false;

            power.UsePower();

            Invoke(nameof(SwitchTurn), 0.5f);
        }

        if (!ActionPhase) return;

        if (activeAttack == AttackType.lightAttack && CheckAttack(availableRes, activeSlot._creature.lightReq))
        {
            opponent.activeSlot.UpdateHealth(-activeSlot._creature.lightDamage);
            ActionPhase = false;

            power.UsePower();

            Invoke(nameof(SwitchTurn), 0.5f);
        }

        if (activeAttack == AttackType.heavyAttack && CheckAttack(availableRes, activeSlot._creature.heavyReq))
        {
            opponent.activeSlot.UpdateHealth(-activeSlot._creature.heavyDamage);
            ActionPhase = false;

            power.UsePower();

            Invoke(nameof(SwitchTurn), 0.5f);
        }
    }
    public void SwitchTurn()
    {
        if (isTurn != true) return;

        if (isFirstTurn) isFirstTurn = false;

        darkening.SetActive(true);

        isTurn = false;
        opponent.StartTurn();

        creaturePhase = false;
        resourcePhase = false;
        PowerPhase = false;
        ActionPhase = false;

        nameText.color = Color.red;
    }
    bool CheckAttack(List<ResourceType> res, ResourceType[] req)
    {
        List<ResourceType> availableRes = new();

        foreach (ResourceType type in res) availableRes.Add(type);

        foreach (ResourceType type in req)
        {
            if (availableRes.Contains(type)) availableRes.Remove(type);

            else return false;
        }
        return true;
    }
}
