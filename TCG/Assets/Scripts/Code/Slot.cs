using UnityEngine;

public class Slot : MonoBehaviour, ISlot
{
    public CardType type;

    public void TakeCard(Transform t)
    {
        if (t.gameObject.tag == type.ToString())
        {
            GameObject card = Instantiate(t.gameObject,transform);

            card.GetComponent<CardGrabber>().enabled = false;
            card.transform.localPosition = Vector2.zero;
            card.transform.GetComponent<RectTransform>().sizeDelta = transform.GetComponent<RectTransform>().sizeDelta;
          
            GetComponentInParent<SlotManager>().updateCreature();

            Destroy(t.gameObject);
        }
    }
}
