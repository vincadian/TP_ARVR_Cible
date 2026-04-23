using UnityEngine;

using UnityEngine.XR.Interaction.Toolkit;

 

public class ObjetInteractif : MonoBehaviour

{

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

    private Material mat;

 

    void Awake()

    {

        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        grabInteractable.selectEntered.AddListener(OnGrab);

        grabInteractable.selectExited.AddListener(OnRelease);

        mat = GetComponent<Renderer>().material;

    }

 

    void OnGrab(SelectEnterEventArgs args)

    {

        Debug.Log("Objet attrapé !");

        mat.SetColor("_BaseColor", Color.green);

    }

 

    void OnRelease(SelectExitEventArgs args)

    {

        Debug.Log("Objet lâché !");

        mat.SetColor("_BaseColor", Color.white);

    }

}
