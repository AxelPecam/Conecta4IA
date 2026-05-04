using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public GameState partida;
    public GameObject fichaPrefab; 
    public GameObject agujeroPrefab; 
    
    private bool juegoTerminado = false;
    private bool esperandoIA = false; 
    private List<GameObject> fichasEnTablero = new List<GameObject>();

    private IAMonteCarlo inteligenciaArtificial;

    void Start()
    {
        DibujarTableroVacio();
        inteligenciaArtificial = new IAMonteCarlo();
        IniciarNuevaPartida();
    }

    void IniciarNuevaPartida()
    {
        foreach (GameObject ficha in fichasEnTablero)
        {
            Destroy(ficha);
        }
        fichasEnTablero.Clear(); 

        partida = new GameState(); 
        juegoTerminado = false;
        esperandoIA = false;
        
        Debug.Log("Partida iniciada. Turno Rojo. Presiona 'R' para reiniciar.");
    }

    void DibujarTableroVacio()
    {
        for (int x = 0; x < 7; x++)
        {
            for (int y = 0; y < 6; y++)
            {
                Vector3 posicionAgujero = new Vector3(x, y, 0.5f);
                Instantiate(agujeroPrefab, posicionAgujero, Quaternion.identity);
            }
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            IniciarNuevaPartida();
            return; 
        }

        if (juegoTerminado) return;

        // TURNO DEL HUMANO
        if (partida.jugadorActual == 1 && !esperandoIA)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector2 posicionMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                int columna = Mathf.RoundToInt(posicionMouse.x);

                if (columna >= 0 && columna <= 6)
                {
                    if (partida.MovimientosValidos().Contains(columna))
                    {
                        JugarTurno(columna);
                    }
                }
            }
        }
        // TURNO DE LA IA MONTE CARLO
        else if (partida.jugadorActual == 2 && !esperandoIA)
        {
            StartCoroutine(TurnoIAConRetraso());
        }
    }

    IEnumerator TurnoIAConRetraso()
    {
        esperandoIA = true;

        int mejorColumna = inteligenciaArtificial.ElegirMejorMovimiento(partida, 2);

        yield return new WaitForSeconds(0.3f);

        JugarTurno(mejorColumna);

        esperandoIA = false;
    }

    void JugarTurno(int columna)
    {
        if (juegoTerminado) return;

        int jugadorActual = partida.jugadorActual;
        int filaDondeCae = 0;
        
        for (int f = 0; f < 6; f++)
        {
            if (partida.tablero[f, columna] == 0)
            {
                filaDondeCae = f;
                break;
            }
        }

        partida.AplicarMovimiento(columna);

        Vector3 posicionVisual = new Vector3(columna, filaDondeCae, 0);
        GameObject nuevaFicha = Instantiate(fichaPrefab, posicionVisual, Quaternion.identity);

        fichasEnTablero.Add(nuevaFicha);

        SpriteRenderer render = nuevaFicha.GetComponent<SpriteRenderer>();
        if (jugadorActual == 1)
        {
            render.color = Color.red; 
        }
        else
        {
            render.color = Color.yellow; 
        }

        int ganador = partida.ComprobarGanador();
        if (ganador != 0)
        {
            Debug.Log("¡JUEGO TERMINADO! Ganó el jugador " + ganador + ". Presiona 'R' para jugar de nuevo.");
            juegoTerminado = true; 
        }
        else if (partida.MovimientosValidos().Count == 0)
        {
            Debug.Log("¡EMPATE! El tablero está lleno. Presiona 'R' para jugar de nuevo.");
            juegoTerminado = true;
        }
    }
}