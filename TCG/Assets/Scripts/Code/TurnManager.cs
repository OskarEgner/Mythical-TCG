using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class TurnManager : MonoBehaviour
{
    public string playerName;

    public bool isTurn;
    public bool starts;

    [SerializeField] TurnManager opponent;
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] GameObject darkening;
    public SlotManager activeSlot;

    [Header("Turn Phases")]
    public bool creaturePhase;
    public bool resourcePhase;
    public bool PowerPhase;
    public bool attackPhase;

    [Header("Attack")]
    [SerializeField] TMP_Dropdown attackChoice;
    [SerializeField] PowerSlot power;
    public AttackType activeAttack;
    public List<ResourceType> availableRes;

    void Awake()
    {
        if (starts) StartTurn();
        else nameText.color = Color.red;
    }
    public void StartTurn()
    {
        if (isTurn) return;
        isTurn = true;

        darkening.SetActive(false);

        creaturePhase = true;
        resourcePhase = true;
        PowerPhase = true;
        attackPhase = true;

        if (activeAttack == AttackType.noAttack) attackChoice.value = 0;
        if (activeAttack == AttackType.lightAttack) attackChoice.value = 1;
        if (activeAttack == AttackType.heavyAttack) attackChoice.value = 2;

        nameText.color = Color.blue;

        Debug.Log(playerName + " startedTurn");
    }
    public void PlayCreature()
    {
        if (!isTurn || !creaturePhase) return;

        Debug.Log(playerName + " playedCreature");
    }
    public void PlayResource()
    {
        if (!isTurn || !resourcePhase) return;

        availableRes = activeSlot.resources;

        creaturePhase = false;
        resourcePhase = false;
        Debug.Log(playerName + " playedResource");
    }
    public void PlayPower()
    {
        if (!isTurn || !PowerPhase) return;

        PowerPhase = false;
        Debug.Log(playerName + " playedPower");
    }
    public void ChangeAttack()
    {
        if (!isTurn) return;

        if (attackChoice.value == 1) activeAttack = AttackType.lightAttack;
        else if (attackChoice.value == 2) activeAttack = AttackType.heavyAttack;

        Debug.Log(playerName + " changedTo: " + activeAttack);
    }
    public void PlayAttack()
    {
        if (!isTurn || !attackPhase || activeSlot.creature == null) return;

        if (activeAttack == AttackType.noAttack)
        {
            attackPhase = false;

            power.UsePower();

            Invoke(nameof(SwitchTurn), 0.5f);
        }

        if (activeAttack == AttackType.lightAttack && CheckAttack(availableRes, activeSlot.creature.lightReq))
        {
            opponent.activeSlot.UpdateHealth(-activeSlot.creature.lightDamage);
            attackPhase = false;

            power.UsePower();

            Invoke(nameof(SwitchTurn), 0.5f);
        }

        if (activeAttack == AttackType.heavyAttack && CheckAttack(availableRes, activeSlot.creature.heavyReq))
        {
            opponent.activeSlot.UpdateHealth(-activeSlot.creature.heavyDamage);
            attackPhase = false;

            power.UsePower();

            Invoke(nameof(SwitchTurn), 0.5f);
        }
    }
    public void SwitchTurn()
    {
        if (isTurn != true) return;

        darkening.SetActive(true);

        isTurn = false;
        opponent.StartTurn();

        creaturePhase = false;
        resourcePhase = false;
        PowerPhase = false;
        attackPhase = false;

        nameText.color = Color.red;

        Debug.Log(playerName + " endedTurn");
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
