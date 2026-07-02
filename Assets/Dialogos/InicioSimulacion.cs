using UnityEngine;

public class InicioSimulacion : MonoBehaviour
{
    public GameObject panelInicio;
    public Mirarmouse mirarMouse;

    void Start()
    {
        panelInicio.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        mirarMouse.enabled = false;
    }

    public void Comenzar()
    {
        Debug.Log("BOTON FUNCIONA");
        panelInicio.SetActive(false);

        mirarMouse.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}