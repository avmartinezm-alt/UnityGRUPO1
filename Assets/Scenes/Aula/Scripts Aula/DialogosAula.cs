using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogosAula : MonoBehaviour
{
    public string EscenaAutos = "autos";
    public GameObject dialogoAula;
    public GameObject dialogoSintomas;
    public GameObject dialogoConsecuencias;
    

    void Start()
    {
        StartCoroutine(SecuenciaDialogos());
    }

    IEnumerator SecuenciaDialogos()
    {
        // Diálogo 1
        dialogoAula.SetActive(true);
        yield return new WaitForSeconds(6f);
        dialogoAula.SetActive(false);

        yield return new WaitForSeconds(1f);

        // Diálogo 2
        dialogoSintomas.SetActive(true);
        yield return new WaitForSeconds(6f);
        dialogoSintomas.SetActive(false);

        yield return new WaitForSeconds(1f);

        // Diálogo 3
        dialogoConsecuencias.SetActive(true);
        yield return new WaitForSeconds(6f);
        dialogoConsecuencias.SetActive(false);

        yield return new WaitForSeconds(10f);

        SceneManager.LoadScene(EscenaAutos);
    }
}
