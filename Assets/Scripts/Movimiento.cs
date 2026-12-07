using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class movimiento : MonoBehaviour
{
    private int contador_coleccionables = 0;
    private Rigidbody rb;
    public AudioSource sonidoMoneda;
    private float velocidad = 10;

    public TMP_Text puntaje;
    public float limiteCaida = -10f;

    private bool ganado = false;
    public GameObject winMenu;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("No se encontró un Rigidbody en el Jugador");
        }
    }

    void Start()
    {
        puntaje.text = contador_coleccionables.ToString("00") + " / 12";
    }

    void Update()
    {
        if (transform.position.y < limiteCaida && !ganado)
        {
            ReiniciarNivel();
        }
    }

    private void FixedUpdate()
    {
        if (ganado)
        {
            return;
        }

        float movimientoH = Input.GetAxis("Horizontal");
        float movimientoV = Input.GetAxis("Vertical");

        Vector3 dirMovimiento = new Vector3(movimientoH, 0.0f, movimientoV);

        rb.AddForce(dirMovimiento * velocidad);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("coleccionable") && !ganado)
        {
            sonidoMoneda.PlayOneShot(sonidoMoneda.clip);

            other.gameObject.SetActive(false);

            contador_coleccionables++;

            Debug.Log("Recogidos: " + contador_coleccionables);

            puntaje.text = contador_coleccionables.ToString("00") + " / 12";

            if (contador_coleccionables >= 12)
            {
                Ganar();
            }
        }
    }

    private void Ganar()
    {
        ganado = true;

        rb.linearVelocity = Vector3.zero;

        winMenu.SetActive(true);

        Debug.Log("¡FELICIDADES! ¡HAS GANADO!");
    }

    private void ReiniciarNivel()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }
}
