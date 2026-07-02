using UnityEngine;

public class RutaCoche : MonoBehaviour
{
    public Drunkcamara drunkCamera;

    [Header("Ruta")]
    public Transform[] puntos;
    public float velocidad = 8f;
    public float velocidadGiro = 3f;
    public float distanciaCambio = 1f;

    private int indice = 0;

    // Controla cuándo comienza el recorrido
    private bool iniciarRuta = false;

    void Start()
    {
        // El efecto de cámara empieza desactivado
        if (drunkCamera != null)
        {
            drunkCamera.efectoActivo = false;
        }
    }

    void Update()
    {
        // Espera hasta que los diálogos terminen
        if (!iniciarRuta)
            return;

        Debug.Log("MOVIENDO");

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

    // Este método lo llamarán los diálogos
    public void IniciarRuta()
    {
        Debug.Log("INICIANDO RUTA");
        iniciarRuta = true;

        if (drunkCamera != null)
        {
            drunkCamera.efectoActivo = true;
        }

        Debug.Log("Comenzó el recorrido del automóvil.");
    }
}