using UnityEngine;

public class EmpurrarObjetos : MonoBehaviour
{
    public float forcaEmpurrao = 2.0f;

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        // Se o objeto não tiver Rigidbody ou for estático, ignora
        if (body == null || body.isKinematic)
            return;

        // Não empurra objetos que estejam debaixo do rato (se estiver a saltar para cima deles)
        if (hit.moveDirection.y < -0.3f)
            return;

        // Calcula a direção do empurrão apenas na horizontal
        Vector3 direcaoEmpurrao = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

        // Aplica a força ao objeto
        body.linearVelocity = direcaoEmpurrao * forcaEmpurrao;
    }
}
