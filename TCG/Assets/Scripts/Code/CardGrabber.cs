using UnityEngine;
using UnityEngine.InputSystem;

public class CardGrabber : MonoBehaviour
{
    HandManager handManager;
    Transform canvasTrans;
    Transform startParent;
    Vector3 startTransform;

    public bool grabbable;
    bool grabbed = false;


    void Start()
    {
        handManager = GetComponentInParent<TurnManager>().GetComponentInChildren<HandManager>();
        canvasTrans = FindAnyObjectByType<Canvas>().transform;
    }
    void FixedUpdate()
    {
        Vector2 mouseVec = InputSystem.actions.FindAction("Point").ReadValue<Vector2>();
        
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(mouseVec);

        if (grabbed) transform.position =  mousePos;
    }

    public void GetGrabbed()
    {
        handManager.ToggleHandView();

        startTransform = transform.position;
        startParent = transform.parent;

        transform.SetParent(canvasTrans);
        grabbed = true;
    }
    public void LetGo()
    {
        grabbed = false;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, -Vector2.up);
        if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Slot"))
        {
            hit.transform.GetComponent<ISlot>().TakeCard(transform);
            return;
        }

        transform.position = startTransform;
        transform.SetParent(startParent);
    }
}
