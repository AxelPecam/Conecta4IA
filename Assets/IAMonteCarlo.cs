using System;
using System.Collections.Generic;

public class NodoMCTS
{
    public GameState estado;
    public NodoMCTS padre;
    public List<NodoMCTS> hijos;
    
    public int visitas; 
    public double victorias; 
    
    public int accionTomada;
    public List<int> accionesNoIntentadas;

    public NodoMCTS(GameState estadoActual, NodoMCTS nodoPadre, int accion)
    {
        estado = estadoActual;
        padre = nodoPadre;
        accionTomada = accion;
        hijos = new List<NodoMCTS>();
        visitas = 0;
        victorias = 0;
        
        accionesNoIntentadas = estado.MovimientosValidos();
    }
}

public class IAMonteCarlo
{
    public int ElegirMejorMovimiento(GameState estadoRaiz, int jugadorIA)
    {
        NodoMCTS raiz = new NodoMCTS(estadoRaiz.Clonar(), null, -1);

        int iteraciones = 10000; 

        for (int i = 0; i < iteraciones; i++)
        {
            NodoMCTS nodoActual = raiz;

            while (nodoActual.accionesNoIntentadas.Count == 0 && nodoActual.hijos.Count > 0)
            {
                nodoActual = SeleccionarMejorHijo(nodoActual);
            }

            if (nodoActual.accionesNoIntentadas.Count > 0 && nodoActual.estado.ComprobarGanador() == 0)
            {
                nodoActual = Expandir(nodoActual);
            }

            int resultado = SimularPartidaAzar(nodoActual.estado.Clonar());

            PropagarHaciaAtras(nodoActual, resultado, jugadorIA);
        }

        return ObtenerHijoMasVisitado(raiz).accionTomada;
    }

    private NodoMCTS SeleccionarMejorHijo(NodoMCTS padre)
    {
        NodoMCTS mejorHijo = null;
        double mejorPuntaje = double.MinValue;
        
        double C = Math.Sqrt(2); 

        foreach (NodoMCTS hijo in padre.hijos)
        {
            double puntaje = (hijo.victorias / hijo.visitas) + C * Math.Sqrt(Math.Log(padre.visitas) / hijo.visitas);
            
            if (puntaje > mejorPuntaje)
            {
                mejorPuntaje = puntaje;
                mejorHijo = hijo;
            }
        }
        return mejorHijo;
    }

    private NodoMCTS Expandir(NodoMCTS nodo)
    {
        int accion = nodo.accionesNoIntentadas[0];
        nodo.accionesNoIntentadas.RemoveAt(0);

        GameState nuevoEstado = nodo.estado.Clonar();
        nuevoEstado.AplicarMovimiento(accion);

        NodoMCTS nuevoHijo = new NodoMCTS(nuevoEstado, nodo, accion);
        nodo.hijos.Add(nuevoHijo);

        return nuevoHijo;
    }

    private int SimularPartidaAzar(GameState estadoSimulacion)
    {
        Random rnd = new Random();
        
        while (estadoSimulacion.ComprobarGanador() == 0 && estadoSimulacion.MovimientosValidos().Count > 0)
        {
            List<int> posibles = estadoSimulacion.MovimientosValidos();
            int accionAzar = posibles[rnd.Next(posibles.Count)];
            estadoSimulacion.AplicarMovimiento(accionAzar);
        }
        
        return estadoSimulacion.ComprobarGanador();
    }

    private void PropagarHaciaAtras(NodoMCTS nodo, int resultado, int jugadorIA)
    {
        NodoMCTS actual = nodo;
        while (actual != null)
        {
            actual.visitas++;
            
            if (resultado == jugadorIA)
            {
                actual.victorias += 1.0;
            }
            else if (resultado == 0) 
            {
                actual.victorias += 0.5;
            }

            actual = actual.padre;
        }
    }

    private NodoMCTS ObtenerHijoMasVisitado(NodoMCTS nodoRaiz)
    {
        NodoMCTS masVisitado = null;
        int maxVisitas = -1;

        foreach (NodoMCTS hijo in nodoRaiz.hijos)
        {
            if (hijo.visitas > maxVisitas)
            {
                maxVisitas = hijo.visitas;
                masVisitado = hijo;
            }
        }
        return masVisitado;
    }
}