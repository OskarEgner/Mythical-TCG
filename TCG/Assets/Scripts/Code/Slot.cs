using UnityEngine;

public class Slot : MonoBehaviour, ISlot
{
    TurnManager turnManager;
    SlotManager slotManager;

    public bool isActiveSlot;

    public CardType type;

    void Start()
    {
        turnManager = GetComponentInParent<TurnManager>();
        slotManager = GetComponentInParent<SlotManager>();
    }

    public void PhaseCheck(Transform t)
    {
        CardGrabber cardGrab = t.GetComponent<CardGrabber>();

        if (!isActiveSlot && turnManager.activeSlot.creature == null)
        {
            Failed(t, cardGrab);
            return;
        }

        if (type == CardType.Creature && turnManager.creaturePhase)
        {
            TakeCard(t, cardGrab);
            return;
        }

        if (slotManager.creature != null)
        {
            if (type == CardType.AttachPower && turnManager.PowerPhase)
            {
                TakeCard(t, cardGrab);
                return;
            }
            if (type == CardType.Resource && turnManager.resourcePhase)
            {
                TakeCard(t, cardGrab);
                return;
            }
        }

        Failed(t, cardGrab);
    }
    public void TakeCard(Transform t, CardGrabber cardGrab)
    {
        if (!turnManager.isTurn || t.gameObject.tag != type.ToString())
        {
            Failed(t, cardGrab);
            return;
        }
        if (t.gameObject.tag == type.ToString())
        {
            Succeed(t);
        }
    }
    void Failed(Transform t, CardGrabber cardGrab)
    {
        t.position = cardGrab.startPos;
        t.SetParent(cardGrab.startParent);
    }
    void Succeed(Transform t)
    {
        GameObject card = Instantiate(t.gameObject, transform);

        card.GetComponent<CardGrabber>().enabled = false;
        card.transform.localPosition = Vector2.zero;
        card.transform.GetComponent<RectTransform>().sizeDelta = transform.GetComponent<RectTransform>().sizeDelta;

        GetComponentInParent<SlotManager>().updateCreature();

        TurnInteract(card.gameObject);

        Destroy(t.gameObject);
    }
    void TurnInteract(GameObject g)
    {
        if (type == CardType.Creature)
        {
            turnManager.totalCreatures.Add(g);
            turnManager.PlayCreature();
        }
        if (type == CardType.AttachPower)
        {
            turnManager.PlayPower();
        }
        if (type == CardType.Resource)
        {
            turnManager.PlayResource();
        }

    }
}
