using System.Collections.Generic;
using UnityEngine;

namespace Linea0.Vista
{
    /// <summary>
    /// Sonidos cortos de Kenney "Interface Sounds" (CC0), en Resources/Sonidos.
    /// Cada uno acompaña una acción para que se note qué pasó; nada del juego depende de oírlos.
    /// Se apagan en Opciones ("Sonido"), y la elección queda guardada en el PC.
    /// </summary>
    public static class Sonido
    {
        const string Clave = "linea0_sonido";
        static bool? activo;
        static AudioSource fuente;
        static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

        public static bool Activo => activo ??= PlayerPrefs.GetInt(Clave, 1) == 1;

        public static void Alternar()
        {
            activo = !Activo;
            PlayerPrefs.SetInt(Clave, Activo ? 1 : 0);
            PlayerPrefs.Save();
        }

        public static void Clic() => Tocar("click_001", 0.4f);       // cualquier botón
        public static void Soltar() => Tocar("drop_002");            // un boleto entra a la vía
        public static void Sacar() => Tocar("back_001");             // un boleto vuelve a la mano
        public static void Llegar() => Tocar("confirmation_001");    // el tren llega a la estación
        public static void Error() => Tocar("error_004", 0.7f);      // pasarse, chocar con el muro o fallar
        public static void Nuevo() => Tocar("maximize_001");         // aparece un boleto nuevo

        static void Tocar(string nombre, float volumen = 1f)
        {
            if (!Activo) return;
            if (fuente == null)
            {
                var go = new GameObject("Sonido");
                Object.DontDestroyOnLoad(go);
                fuente = go.AddComponent<AudioSource>();
            }
            if (!clips.TryGetValue(nombre, out var clip)) clips[nombre] = clip = Resources.Load<AudioClip>("Sonidos/" + nombre);
            if (clip != null) fuente.PlayOneShot(clip, volumen);
        }
    }
}
