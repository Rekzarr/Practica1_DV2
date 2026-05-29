using System.Collections;
using System.Linq;
using UnityEngine;

public class LightsSequence : MonoBehaviour
{
    [Header("Configuración de Elementos")]
    [SerializeField] private Light[] luces; // Las 4 luces de la escena
    
    [SerializeField] private int[] ordenSecuencia = { 0, 3, 1, 2, 0, 1 }; 

    [Header("Configuración de Tiempos")]
    [SerializeField] private float tiempoEncendido = 1.0f; // Tiempo que dura encendida cada luz
    [SerializeField] private float tiempoApagadoEntreLuces = 1.0f; // Tiempo que todo queda apagado entre luces
    [SerializeField] private float tiempoEsperaBucle = 5.0f; // Tiempo muerto antes de reiniciar la secuencia completa

    private void Start()
    {
        if (luces.Length == 0 || ordenSecuencia.Length == 0 || ordenSecuencia.Any(n => n<0 || n>3))
        {
            Debug.LogError("Configura las luces y la secuencia en el Inspector correctamente.");
            return;
        }

        // Asegura que todo empiece apagado
        ApagarTodasLasLuces();
        
        StartCoroutine(LoopSecuenciaPersonalizada());
    }

    private IEnumerator LoopSecuenciaPersonalizada()
    {
        while (true)
        {
            // Recorre el array de la secuencia personalizada
            for (int i = 0; i < ordenSecuencia.Length; i++)
            {
                int indiceLuz = ordenSecuencia[i];

                // Validación para evitar errores si pones un número fuera de rango
                if (indiceLuz >= 0 && indiceLuz < luces.Length)
                {
                    // 1. Enciende la luz actual por 1 segundo
                    luces[indiceLuz].enabled = true;
                    yield return new WaitForSeconds(tiempoEncendido);

                    // 2. Apaga la luz actual
                    luces[indiceLuz].enabled = false;
                    
                    // 3. Espera 1 segundo con todas las luces apagadas antes de la siguiente
                    yield return new WaitForSeconds(tiempoApagadoEntreLuces);
                }
            }

            // 4. Termina la secuencia completa y espera 5 segundos antes de reiniciar
            yield return new WaitForSeconds(tiempoEsperaBucle);
        }
    }

    private void ApagarTodasLasLuces()
    {
        foreach (Light luz in luces)
        {
            if (luz != null) luz.enabled = false;
        }
    }

    public bool IsISelectionGood(int i, int selection)
    {
        if (selection < 0 || selection > 3 ||
            i < 0 || i > (ordenSecuencia.Length - 1)) return false;
        return ordenSecuencia[i] == selection;
    }

    public bool IsILastSelection(int i)
    {
        return i == (ordenSecuencia.Length - 1);
    }


}
