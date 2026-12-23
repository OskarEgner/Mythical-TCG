using TMPro;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public string playerName;

    public bool isTurn;
    public bool starts;

    [SerializeField] TurnManager opponent;
    [SerializeField] SlotManager activeSlot;
    [SerializeField] TextMeshProUGUI nameText;

    [Header("Turn Phases")]
    public bool creaturePhase;
    public bool resourcePhase;
    public bool PowerPhase;
    public bool attackPhase;

    [Header("Attack")]
    [SerializeField] TMP_Dropdown attackChoice;
    public AttackType activeAttack;

    void Awake()
    {
        if (starts) StartTurn();
        else nameText.color = Color.red;
    }

    public void StartTurn()
    {
        if (isTurn) return;
        isTurn = true;

        creaturePhase = true;
        resourcePhase = true;
        PowerPhase = true;
        attackPhase = true;

        if (activeAttack == AttackType.lightAttack) attackChoice.value = 0;
        if (activeAttack == AttackType.heavyAttack) attackChoice.value = 1;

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

        if (attackChoice.value == 0) activeAttack = AttackType.lightAttack;
        else if (attackChoice.value == 1) activeAttack = AttackType.heavyAttack;

        Debug.Log(playerName + " changedTo: " + activeAttack);
    }
    public void PlayAttack()
    {
        if (!isTurn || !attackPhase) return;

        if (activeAttack == AttackType.lightAttack)
            opponent.activeSlot.UpdateHealth(-activeSlot.creature.lightDamage);

        if (activeAttack == AttackType.heavyAttack)
            opponent.activeSlot.UpdateHealth(-activeSlot.creature.heavyDamage);

        attackPhase = false;
        Invoke(nameof(SwitchTurn),0.5f);

        Debug.Log(playerName + " attacked");
    }
    public void SwitchTurn()
    {
        if (isTurn != true) return;

        isTurn = false;
        opponent.StartTurn();

        creaturePhase = false;
        resourcePhase = false;
        PowerPhase = false;
        attackPhase = false;

        nameText.color = Color.red;

        Debug.Log(playerName + " endedTurn");
    }
}
