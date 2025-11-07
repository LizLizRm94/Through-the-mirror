using UnityEngine;

public class PlataformaMovimiento : MonoBehaviour
{
    [Header("Puntos de movimiento")]
    public Transform puntoIzquierdo;
    public Transform puntoDerecho;
    public float speed = 2f;

    private bool moviendoDerecha = true;

    void Update()
    {
        // Mover plataforma
        if (moviendoDerecha)
            transform.position = Vector2.MoveTowards(transform.position, puntoDerecho.position, speed * Time.deltaTime);
        else
            transform.position = Vector2.MoveTowards(transform.position, puntoIzquierdo.position, speed * Time.deltaTime);

        // Cambiar dirección al llegar a los puntos
        if (Vector2.Distance(transform.position, puntoDerecho.position) < 0.05f)
            moviendoDerecha = false;
        else if (Vector2.Distance(transform.position, puntoIzquierdo.position) < 0.05f)
            moviendoDerecha = true;
    }
}
