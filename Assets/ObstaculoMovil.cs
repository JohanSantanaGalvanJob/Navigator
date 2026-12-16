using UnityEngine;

public class ObstaculoMovil : MonoBehaviour {
    public float velocidad = 2f;
    public float distancia = 3f;

    private Vector3 posicionInicial;

    void Start() {
        posicionInicial = transform.position;
    }

    void Update() {
        transform.position = posicionInicial +
            Vector3.right * Mathf.Sin(Time.time * velocidad) * distancia;
    }
}
