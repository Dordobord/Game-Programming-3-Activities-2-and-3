using UnityEngine;

public class ObjectPickUp : MonoBehaviour, IInteractable
{
    [SerializeField] private float holdDistance = 3f;
    [SerializeField] private float throwForce = 10f;

    private Rigidbody rb;
    private bool isHolding = false;
    private Transform holdPoint;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Interact(PlayerInteraction interactor)
    {
        if (!isHolding)
        {
            PickupObject(interactor);
        }
        else
        {
            ThrowObject();
        }
    }

    private void PickupObject(PlayerInteraction interactor)
    {
        rb.useGravity = false;
        rb.isKinematic = true;
        holdPoint = interactor.transform;
        transform.SetParent(holdPoint);
        transform.localPosition = new Vector3(0, 0, holdDistance);
        isHolding = true;
    }

    private void ThrowObject()
    {
        transform.SetParent(null);
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.linearVelocity = holdPoint.forward * throwForce;
        isHolding = false;
        holdPoint = null;
    }

    public string GetDescription()
    {
        if (isHolding)
        {
            return "Throw";
        }
        else
        {
            return "Grab";
        }
    }
}
