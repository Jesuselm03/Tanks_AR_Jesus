using UnityEngine;

public class NativeVibration
{
    private static AndroidJavaObject vibrator = null;
    private static AndroidJavaClass vibrationEffectClass = null;

    public static void Initialize()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                if (currentActivity != null)
                {
                    vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                    vibrationEffectClass = new AndroidJavaClass("android.os.VibrationEffect");
                }
            }
        }
    }

    public static void Vibrate(long milliseconds, int amplitude)
    {
        if (Application.platform == RuntimePlatform.Android && vibrator != null)
        {
            using (AndroidJavaObject effect = vibrationEffectClass.CallStatic<AndroidJavaObject>("createOneShot", milliseconds, amplitude))
            {
                vibrator.Call("vibrate", effect);
            }
        }
    }

    public static void VibrateWaveform(long[] timings, int[] amplitudes, int repeat)
    {
        if (Application.platform == RuntimePlatform.Android && vibrator != null)
        {
            using (AndroidJavaObject effect = vibrationEffectClass.CallStatic<AndroidJavaObject>("createWaveform", timings, amplitudes, repeat))
            {
                vibrator.Call("vibrate", effect);
            }
        }
    }
}
