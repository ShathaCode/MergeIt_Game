using UnityEngine;

namespace SuikaMerge.Core
{
    public enum ControlMode
    {
        Both = 0,
        MouseOnly = 1,
        KeyboardOnly = 2
    }

    public static class GameSettings
    {
        private const string KeyMusicVol = "Suika_MusicVol";
        private const string KeySfxVol = "Suika_SfxVol";
        private const string KeyMuted = "Suika_Muted";
        private const string KeyControlMode = "Suika_ControlMode";
        private const string KeyFullscreen = "Suika_Fullscreen";

        public static float MusicVolume
        {
            get => PlayerPrefs.GetFloat(KeyMusicVol, 0.55f);
            set { PlayerPrefs.SetFloat(KeyMusicVol, Mathf.Clamp01(value)); PlayerPrefs.Save(); }
        }

        public static float SfxVolume
        {
            get => PlayerPrefs.GetFloat(KeySfxVol, 0.85f);
            set { PlayerPrefs.SetFloat(KeySfxVol, Mathf.Clamp01(value)); PlayerPrefs.Save(); }
        }

        public static bool IsMuted
        {
            get => PlayerPrefs.GetInt(KeyMuted, 0) == 1;
            set { PlayerPrefs.SetInt(KeyMuted, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static ControlMode CurrentControlMode
        {
            get => (ControlMode)Mathf.Clamp(PlayerPrefs.GetInt(KeyControlMode, 0), 0, 2);
            set { PlayerPrefs.SetInt(KeyControlMode, (int)value); PlayerPrefs.Save(); }
        }

        public static bool IsFullscreen
        {
            get => PlayerPrefs.GetInt(KeyFullscreen, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(KeyFullscreen, value ? 1 : 0);
                PlayerPrefs.Save();
                Screen.fullScreen = value;
            }
        }
    }
}
