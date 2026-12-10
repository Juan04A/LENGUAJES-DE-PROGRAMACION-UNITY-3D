using UnityEngine;

public class GeneradorDeRocas : MonoBehaviour
{
    public GameObject prefabRoca;
    public GameObject jugador;
    public float intervalo = 3f;
    public float altura = 15f;
    public float distanciaAdelante = 35f;
    public float masaRoca = 1500f;
    public int cantidadRocas = 3;
    public float separacionLateral = 8f;

    void Start()
    {
        InvokeRepeating("SoltarRocas", 2f, intervalo);
    }

    void SoltarRocas()
    {
        for (int i = 0; i < cantidadRocas; i++)
        {
            float desplazamiento = Random.Range(-separacionLateral, separacionLateral);

            Vector3 posicion = jugador.transform.position
                             + jugador.transform.forward * distanciaAdelante
                             + jugador.transform.right * desplazamiento
                             + Vector3.up * altura;

            GameObject roca = Instantiate(prefabRoca, posicion, Quaternion.identity);
            Rigidbody cuerpo = roca.AddComponent<Rigidbody>();
            cuerpo.mass = masaRoca;
            Destroy(roca, 10f);
        }
    }
}
