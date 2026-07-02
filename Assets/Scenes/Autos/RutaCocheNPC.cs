using UnityEngine;

public class RutaCocheNPC : MonoBehaviour
{
    public Drunkcamara drunkCamera;

    public Transform[] puntos;
    public float velocidad = 8f;
    public float velocidadGiro = 3f;
    public float distanciaCambio = 1f;

    private int indice = 0;

    void Start()
    {

    }

    void Update()
    {
        if (indice >= puntos.Length)
            return;

        Transform objetivo = puntos[indice];

        Vector3 direccion = objetivo.position - transform.position;
        direccion.y = 0;

        if (direccion != Vector3.zero)
        {
            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotacionObjetivo,
                velocidadGiro * Time.deltaTime);
        }

        transform.position += transform.forward * velocidad * Time.deltaTime;

        if (Vector3.Distance(transform.position, objetivo.position) < distanciaCambio)
        {
            indice++;
        }
    }
}