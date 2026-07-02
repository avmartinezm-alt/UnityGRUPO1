using UnityEngine;

public class DecisionManager : MonoBehaviour
{
    public Animator playerAnimator;
    public GameObject dialogPanel;
    public GameObject dialogD;
    public GameObject bottle;
    public Dialogo dialogoNPC;
    public Mirarmouse mirarMouse;
    public DialogoEfectos dialogoEfectos;
    public ControladorEfectos drunkController;

    public void Consumir()
    {
        dialogPanel.SetActive(false);

        bottle.SetActive(true);

        dialogoNPC.consumio = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        playerAnimator.SetBool("isDrunk", true);

        dialogoEfectos.IniciarSecuencia();


        Debug.Log("Estado borracho activado");
    }

    public void NoConsumir()
    {
        dialogD.SetActive(true);
        dialogPanel.SetActive(false);

        Debug.Log("Decision correcta");
    }

    public void Entendido()
    {
        dialogD.SetActive(false);


        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}