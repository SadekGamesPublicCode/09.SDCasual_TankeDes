using UnityEngine;
#if UNITY_ANDROID
using Unity.Notifications.Android;
#elif UNITY_IOS
using Unity.Notifications.iOS;
#endif
using System;

public class ReminderNoticfySC : MonoBehaviour
{
    void Start()
    {
#if UNITY_ANDROID
        var channel = new AndroidNotificationChannel()
        {
            Id = "daily_reminder",
            Name = "Daily Reminders",
            Importance = Importance.Default,
            Description = "Reminds you to claim daily rewards",
        };
        AndroidNotificationCenter.RegisterNotificationChannel(channel);
#endif
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            ScheduleDailyNotification();
        }
        else
        {
            // Clear pending notifications when player returns
#if UNITY_ANDROID
            AndroidNotificationCenter.CancelAllScheduledNotifications();
#elif UNITY_IOS
            iOSNotificationCenter.RemoveAllScheduledNotifications();
#endif
        }
    }

    void ScheduleDailyNotification()
    {
#if UNITY_ANDROID
        var notification = new AndroidNotification
        {
            Title = "Enemy Tank Incoming!",
            Text = "Your crew is waithing, sir!",
            FireTime = DateTime.Now.AddHours(24),
            RepeatInterval = new TimeSpan(24, 0, 0)
        };
        AndroidNotificationCenter.SendNotification(notification, "daily_reminder");
#elif UNITY_IOS
        var timeTrigger = new iOSNotificationTimeIntervalTrigger()
        {
            TimeInterval = new TimeSpan(24, 0, 0),
            Repeats = true
        };
        var notification = new iOSNotification()
        {
            Identifier = "daily_reminder_id",
            Title = "Your Dinosaur is Ready!!",
            Body = "Run now to let your little dinosuar keep runnning.",
            ShowInForeground = false,
            Trigger = timeTrigger,
        };
        iOSNotificationCenter.ScheduleNotification(notification);
#endif
    }
}
