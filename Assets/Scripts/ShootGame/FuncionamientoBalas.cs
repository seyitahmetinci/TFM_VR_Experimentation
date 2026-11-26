using UnityEngine;
using UnityEngine.Serialization;

public class FuncionamientoBalas : MonoBehaviour
{
    [FormerlySerializedAs("vida")]
    [SerializeField] private float lifetimeSeconds;
    private float spawnTime;
 
    void OnEnable() {
        spawnTime = Time.time; 
    }
    void Update() {
        if(Time.time > spawnTime + lifetimeSeconds) { 
            gameObject.SetActive(false); 
        }
    }
    void OnCollisionEnter(Collision collision) {

        if (!collision.gameObject.CompareTag("Disparable")) return;

        Debug.Log("Objetivo destruido");
        ObjetivosManager.Instance.HandleHit();
        gameObject.SetActive(false);
        Debug.Log("Bala destruida");
        Debug.Log("Puntos: " + ObjetivosManager.Instance.Score);

    }
}
