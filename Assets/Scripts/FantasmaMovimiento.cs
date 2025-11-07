using UnityEngine;

public class FantasmaMovimiento : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 2f;
    [SerializeField] private Transform puntoA;
    [SerializeField] private Transform puntoB;

    private Vector3 destinoActual;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    void Start()
    {
        destinoActual = puntoB.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        // Asegura que la animación se esté reproduciendo
        if (animator != null)
        {
            animator.Play("FantasmaFlotando"); // usa el nombre exacto de tu animación
        }
    }

    void Update()
    {
        // Mover de un punto a otro
        transform.position = Vector2.MoveTowards(transform.position, destinoActual, velocidad * Time.deltaTime);

        // Si llega a un punto, cambia de dirección
        if (Vector2.Distance(transform.position, destinoActual) < 0.1f)
        {
            destinoActual = destinoActual == puntoA.position ? puntoB.position : puntoA.position;

            // Voltea el sprite horizontalmente
            if (spriteRenderer != null)
                spriteRenderer.flipX = !spriteRenderer.flipX;
        }
    }

    private void OnDrawGizmos()
    {
        if (puntoA != null && puntoB != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(puntoA.position, puntoB.position);
            Gizmos.DrawSphere(puntoA.position, 0.1f);
            Gizmos.DrawSphere(puntoB.position, 0.1f);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Alex Tancara"))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
    }

}
