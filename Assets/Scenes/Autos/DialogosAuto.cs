using System.Collections;
using UnityEngine;

public class DialogosAuto : MonoBehaviour
{
    public GameObject dialogo1;
    public GameObject dialogo2;
    public GameObject dialogo3;

    public RutaCoche rutaCoche;

    void Start()
    {
        Debug.Log("Dialogos Auto iniciado");
        StartCoroutine(Secuencia());
    }

    IEnumerator Secuencia()
    {
        dialogo1.SetActive(true);
        yield return new WaitForSeconds(7f);
        dialogo1.SetActive(false);

        yield return new WaitForSeconds(1f);

        dialogo2.SetActive(true);
        yield return new WaitForSeconds(8f);
        dialogo2.SetActive(false);

        yield return new WaitForSeconds(1f);

        dialogo3.SetActive(true);
        yield return new WaitForSeconds(8f);
        dialogo3.SetActive(false);

        Debug.Log("Iniciando recorrido");

        rutaCoche.IniciarRuta();
    }
}
