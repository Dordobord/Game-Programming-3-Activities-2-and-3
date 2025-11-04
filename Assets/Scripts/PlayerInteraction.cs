using UnityEngine;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction Attributes")]
    [SerializeField] private float rangeInteract = 3f;
    [SerializeField] private LayerMask interactMask;

    [Header("UI Attributes")]
    [SerializeField] private TextMeshProUGUI promptTextUI;

    private Camera cam;
    private IInteractable currentInteractable;

    void Start()
    {
        cam = Camera.main;
        if (promptTextUI != null)
            promptTextUI.gameObject.SetActive(false);
    }

    void Update()
    {
        DetectInteractable();

        if (Input.GetKeyDown(KeyCode.E) && currentInteractable != null)
        {
            currentInteractable.Interact(this);
        }
    }

    private void DetectInteractable()
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, rangeInteract, interactMask))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            if (interactable != null)
            {
                if (interactable != currentInteractable)
                {
                    currentInteractable = interactable;
                    ViewPrompt(interactable.GetDescription());
                }
                return;
            }
        }

        currentInteractable = null;
        HidePrompt();
    }

    private void HidePrompt()
    {
        if (promptTextUI != null)
            promptTextUI.gameObject.SetActive(false);
    }

    private void ViewPrompt(string msg)
    {
        if (promptTextUI != null)
        {
            promptTextUI.text = $"[E] {msg}";
            promptTextUI.gameObject.SetActive(true);
        }
    }
}
