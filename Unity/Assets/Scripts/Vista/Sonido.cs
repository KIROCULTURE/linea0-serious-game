using System.Collections.Generic;
using UnityEngine;

namespace Linea0.Vista
{
    /// <summary>
    /// Efectos de sonido (Kenney "Interface Sounds", CC0, en Resources/Sonidos) y música de fondo
    /// ("Happy Clappy Loop" de OwlishMedia, CC0, en Resources/Musica). Nada del juego depende de oírlos.
    /// Cada uno tiene su volumen, que se cambia con una barra en Opciones y queda guardado en el PC (0 = apagado).
    /// </summary>
    public static class Sonido
    {
        const string ClaveEfectos = "linea0_vol_efectos", ClaveMusica = "linea0_vol_musica";
        static float? efectos, musicaVol;
        static AudioSource fuente, musica;
        static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

        /// <summary>Volumen de los efectos, de 0 a 1. Parte al 100 %.</summary>
        public static float VolumenEfectos
        {
            get => efectos ??= PlayerPrefs.GetFloat(ClaveEfectos, 1f);
            set { efectos = value; PlayerPrefs.SetFloat(ClaveEfectos, value); PlayerPrefs.Save(); }
        }

        /// <summary>Volumen de la música, de 0 a 1. Parte al 50 %: se oye bien, pero queda de fondo.</summary>
        public static float VolumenMusica
        {
            get => musicaVol ??= PlayerPrefs.GetFloat(ClaveMusica, 0.5f);
            set { musicaVol = value; PlayerPrefs.SetFloat(ClaveMusica, value); PlayerPrefs.Save(); }
        }

        public static void Clic() => Tocar("click_001", 0.4f);       // cualquier botón
        public static void Soltar() => Tocar("drop_002");            // un boleto entra a la vía
        public static void Sacar() => Tocar("back_001");             // un boleto vuelve a la mano
        public static void Llegar() => Tocar("confirmation_001");    // el tren llega a la estación
        public static void Error() => Tocar("error_004", 0.7f);      // pasarse, chocar con el muro o fallar
        public static void Nuevo() => Tocar("maximize_001");         // aparece un boleto nuevo

        /// <summary>Se llama en cada frame. La primera vez empieza el loop de música.
        /// Con 'bajar' (una guía o la pausa en pantalla) baja a la mitad; con 'callar' (menú principal) se apaga.
        /// Los cambios de volumen son suaves.</summary>
        public static void Musica(bool bajar, bool callar = false)
        {
            if (musica == null)
            {
                musica = NuevaFuente("Musica");
                musica.clip = Resources.Load<AudioClip>("Musica/HappyClappyLoop");
                musica.loop = true;
                musica.volume = 0;
                if (musica.clip != null) musica.Play();
            }
            // techo de 0,6: aun con la barra al 100 % la música queda bajo los efectos y la voz del profe
            float meta = callar ? 0f : VolumenMusica * 0.6f * (bajar ? 0.5f : 1f);
            musica.volume = Mathf.MoveTowards(musica.volume, meta, Time.unscaledDeltaTime * 0.5f);
        }

        static void Tocar(string nombre, float volumen = 1f)
        {
            if (VolumenEfectos <= 0) return;
            if (fuente == null) fuente = NuevaFuente("Sonido");
            if (!clips.TryGetValue(nombre, out var clip)) clips[nombre] = clip = Resources.Load<AudioClip>("Sonidos/" + nombre);
            if (clip != null) fuente.PlayOneShot(clip, volumen * VolumenEfectos);
        }

        static AudioSource NuevaFuente(string nombre)
        {
            var go = new GameObject(nombre);
            Object.DontDestroyOnLoad(go);
            return go.AddComponent<AudioSource>();
        }
    }
}
