using System.Collections.Generic;

public class GameState
{
    public int[,] tablero; 
    
    public int jugadorActual;

    public GameState()
    {
        tablero = new int[6, 7];
        jugadorActual = 1;
    }

    public GameState Clonar()
    {
        GameState copia = new GameState();
        copia.jugadorActual = this.jugadorActual;
        
        for (int fila = 0; fila < 6; fila++)
        {
            for (int columna = 0; columna < 7; columna++)
            {
                copia.tablero[fila, columna] = this.tablero[fila, columna];
            }
        }
        return copia;
    }

    public List<int> MovimientosValidos()
    {
        List<int> columnasDisponibles = new List<int>();

        for (int columna = 0; columna < 7; columna++)
        {
            if (tablero[5, columna] == 0) 
            {
                columnasDisponibles.Add(columna); 
            }
        }
        return columnasDisponibles;
    }

    public void AplicarMovimiento(int columnaElegida)
    {
        for (int fila = 0; fila < 6; fila++)
        {
            if (tablero[fila, columnaElegida] == 0)
            {
                tablero[fila, columnaElegida] = jugadorActual;
                
                if (jugadorActual == 1) {
                    jugadorActual = 2;
                } else {
                    jugadorActual = 1;
                }
                
                break;
            }
        }
    }

    public int ComprobarGanador()
    {
        for (int f = 0; f < 6; f++) {
            for (int c = 0; c < 4; c++) {
                if (tablero[f, c] != 0 && tablero[f, c] == tablero[f, c+1] && tablero[f, c] == tablero[f, c+2] && tablero[f, c] == tablero[f, c+3])
                    return tablero[f, c];
            }
        }

        for (int f = 0; f < 3; f++) {
            for (int c = 0; c < 7; c++) {
                if (tablero[f, c] != 0 && tablero[f, c] == tablero[f+1, c] && tablero[f, c] == tablero[f+2, c] && tablero[f, c] == tablero[f+3, c])
                    return tablero[f, c];
            }
        }

        for (int f = 0; f < 3; f++) {
            for (int c = 0; c < 4; c++) {
                if (tablero[f, c] != 0 && tablero[f, c] == tablero[f+1, c+1] && tablero[f, c] == tablero[f+2, c+2] && tablero[f, c] == tablero[f+3, c+3])
                    return tablero[f, c];
            }
        }

        for (int f = 3; f < 6; f++) {
            for (int c = 0; c < 4; c++) {
                if (tablero[f, c] != 0 && tablero[f, c] == tablero[f-1, c+1] && tablero[f, c] == tablero[f-2, c+2] && tablero[f, c] == tablero[f-3, c+3])
                    return tablero[f, c];
            }
        }

        return 0; 
    }
}