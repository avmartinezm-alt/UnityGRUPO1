using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogoEfectos : MonoBehaviour
{
    public string escenaAula = "aula";

    public GameObject efecto1;
    public GameObject efecto2;
    public GameObject efecto3;
    public GameObject efecto4;
    public GameObject efectoFinal;

    public void IniciarSecuencia()
    {
        StartCoroutine(SecuenciaDialogos());
    }

    IEnumerator SecuenciaDialogos()
    {
        efecto1.SetActive(true);
        yield return new WaitForSeconds(5f);
        efecto1.SetActive(false);

        yield return new WaitForSeconds(2f);

        efecto2.SetActive(true);
        yield return new WaitForSeconds(5f);
        efecto2.SetActive(false);

        yield return new WaitForSeconds(2f);

        efecto3.SetActive(true);
        yield return new WaitForSeconds(5f);
        efecto3.SetActive(false);

        yield return new WaitForSeconds(2f);

        efecto4.SetActive(true);
        yield return new WaitForSeconds(6f);
        efecto4.SetActive(false);

        yield return new WaitForSeconds(2f);

        efectoFinal.SetActive(true);
        yield return new WaitForSeconds(3f);
        efectoFinal.SetActive(false);

        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene(escenaAula);
    }
}
