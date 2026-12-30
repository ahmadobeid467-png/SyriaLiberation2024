using UnityEngine;

namespace SyriaLiberation.Core
{
    public enum WeatherType
    {
        Clear,
        Cloudy,
        Rain,
        Dust
    }

    public class WorldEnvironmentController : MonoBehaviour
    {
        [Header("الإضاءة والزمن")]
        public Light sunLight;
        [Range(0f, 24f)] public float timeOfDay = 10f;
        public float dayLengthSeconds = 600f; // 10 دقائق لدورة كاملة
        public bool pauseTime;

        [Header("الطقس")]
        public WeatherType currentWeather = WeatherType.Clear;
        public ParticleSystem rainParticles;
        public ParticleSystem dustParticles;

        private void Update()
        {
            if (!pauseTime && dayLengthSeconds > 1f)
            {
                timeOfDay = (timeOfDay + (24f / dayLengthSeconds) * Time.deltaTime) % 24f;
            }

            UpdateSunAndFog();
        }

        public void SetWeather(WeatherType weather)
        {
            currentWeather = weather;

            if (rainParticles != null)
            {
                if (weather == WeatherType.Rain && !rainParticles.isPlaying) rainParticles.Play();
                else if (weather != WeatherType.Rain && rainParticles.isPlaying) rainParticles.Stop();
            }

            if (dustParticles != null)
            {
                if (weather == WeatherType.Dust && !dustParticles.isPlaying) dustParticles.Play();
                else if (weather != WeatherType.Dust && dustParticles.isPlaying) dustParticles.Stop();
            }

            UpdateSunAndFog();
        }

        private void UpdateSunAndFog()
        {
            float normalizedTime = timeOfDay / 24f;
            float sunAngle = (normalizedTime * 360f) - 90f;

            if (sunLight != null)
            {
                sunLight.transform.rotation = Quaternion.Euler(sunAngle, 25f, 0f);
                float daylight = Mathf.Clamp01(Mathf.Sin(normalizedTime * Mathf.PI));

                float weatherIntensityMult = currentWeather switch
                {
                    WeatherType.Clear => 1.0f,
                    WeatherType.Cloudy => 0.72f,
                    WeatherType.Rain => 0.52f,
                    WeatherType.Dust => 0.65f,
                    _ => 1.0f
                };

                sunLight.intensity = Mathf.Lerp(0.08f, 1.35f, daylight) * weatherIntensityMult;
            }

            RenderSettings.fog = currentWeather != WeatherType.Clear;
            if (RenderSettings.fog)
            {
                RenderSettings.fogMode = FogMode.ExponentialSquared;
                RenderSettings.fogDensity = currentWeather switch
                {
                    WeatherType.Cloudy => 0.004f,
                    WeatherType.Rain => 0.012f,
                    WeatherType.Dust => 0.018f,
                    _ => 0.0f
                };

                RenderSettings.fogColor = currentWeather switch
                {
                    WeatherType.Dust => new Color(0.76f, 0.64f, 0.45f),
                    WeatherType.Rain => new Color(0.35f, 0.40f, 0.46f),
                    _ => new Color(0.65f, 0.70f, 0.75f)
                };
            }
        }
    }
}
