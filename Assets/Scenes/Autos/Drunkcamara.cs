using UnityEngine;

public class Drunkcamara : MonoBehaviour
{
    public bool efectoActivo = false;

    public float intensidadPosicion = 0.05f;
    public float intensidadRotacion = 2f;
    public float velocidad = 1.2f;

    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;

    void Start()
    {
        posicionInicial = transform.localPosition;
        rotacionInicial = transform.localRotation;
    }

    void Update()
    {
        if (!efectoActivo)
        {
            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                posicionInicial,
                Time.deltaTime * 3f);

            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                rotacionInicial,
                Time.deltaTime * 3f);

            return;
        }

        float x = Mathf.Sin(Time.time * velocidad) * intensidadPosicion;
        float y = Mathf.Cos(Time.time * velocidad * 0.8f) * intensidadPosicion;

        transform.localPosition = posicionInicial + new Vector3(x, y, 0);

        float z = Mathf.Sin(Time.time * velocidad) * intensidadRotacion;

        transform.localRotation =
            rotacionInicial * Quaternion.Euler(0, 0, z);
    }
}