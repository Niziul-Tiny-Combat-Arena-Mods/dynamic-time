using BepInEx;
using BepInEx.Configuration;
using Falcon.Game2.UI;
using Falcon.World;
using System.Collections.Generic;
using UnityEngine;

namespace dynamic_time;

[BepInPlugin("dynamic-time", "Dynamic Time", "1.2.0")]
[BepInProcess("Arena.exe")]
public class Plugin : BaseUnityPlugin
{
    internal static Dictionary<TimeOfDay, float> timeOfDayPresets;

    internal static TimeOfDay currentTimeOfDay;

    private ConfigEntry<KeyCode> cycleTimePresetKey;

    private ConfigEntry<KeyCode> toggleTimescaleKey;

    private void Awake()
    {
        cycleTimePresetKey = Config.Bind(
            "Keys",
            "CycleTimePreset",
            KeyCode.Alpha0,
            "Key used to cycle to the next time-of-day preset.");

        toggleTimescaleKey = Config.Bind(
            "Keys",
            "ToggleTimescale",
            KeyCode.Alpha9,
            "Key used to toggle between paused and accelerated time.");

        currentTimeOfDay = TimeOfDay.Dawn;

        timeOfDayPresets = new Dictionary<TimeOfDay, float>
        {
            { TimeOfDay.Dawn, 6f },
            { TimeOfDay.Morning, 9f },
            { TimeOfDay.Noon, 12f },
            { TimeOfDay.Afternoon, 15f },
            { TimeOfDay.Evening, 17.75f },
            { TimeOfDay.Night, 22f }
        };
    }

    private void Update()
    {
        // Only run while the quick mission builder is open, as before.
        if (SingletonMonobehaviour<QuickMissionBuilder>.Instance == null)
        {
            return;
        }

        var environment = Environment.Instance;

        if (environment == null)
        {
            return;
        }

        if (environment.Timescale == 0f)
        {
            float targetHours = timeOfDayPresets[currentTimeOfDay];

            // TimeSpan.Hours truncates, so compare TotalHours with a tolerance.
            if (Mathf.Abs((float)environment.TODTimespan.TotalHours - targetHours) > 0.01f)
            {
                environment.SetTimeOfDayPreset(currentTimeOfDay);
            }
        }

        if (Input.GetKeyUp(cycleTimePresetKey.Value))
        {
            currentTimeOfDay = (TimeOfDay)(((int)currentTimeOfDay + 1) % 6);
        }

        if (Input.GetKeyUp(toggleTimescaleKey.Value))
        {
            environment.Timescale = environment.Timescale == 0f ? 48f : 0f;
        }
    }
}
