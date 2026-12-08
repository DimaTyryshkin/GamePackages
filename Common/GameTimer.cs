using GamePackages.Core.Validation;
using TMPro;
using UnityEngine;

namespace GamePackages.Core
{
    public class GameTimer : MonoBehaviour
    {
        [SerializeField, IsntNull] TMP_Text timerText;
        static float startTime;
        int lastSeconds = -1;

        private void Update()
        {
            int totalSeconds = (int)(GetTime() - startTime);
            if (totalSeconds != lastSeconds)
            {
                lastSeconds = totalSeconds;
                timerText.SetText("{0:00}:{1:00}", totalSeconds / 60, totalSeconds % 60); // 05:10 
            }
        }

        float GetTime() => Time.realtimeSinceStartup;

        public void ResetStartTime()
        {
            startTime = GetTime();
        }
    }
}
