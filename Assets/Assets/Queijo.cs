using UnityEngine;

public class Queijo : MonoBehaviour
{
    public float velocidadeRotacao = 50f;

    void Update()
    {
        // Faz o queijo rodar devagar para chamar a atenção
        transform.Rotate(0, velocidadeRotacao * Time.deltaTime, 0);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.AdicionarQueijo();
            Destroy(gameObject); // Faz o queijo desaparecer
        }
    }
}