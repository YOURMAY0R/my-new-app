using MyNewApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MyNewApp.Services
{
    public class NotificationService : INotifyPropertyChanged
    {
        private static readonly Lazy<NotificationService> lazy = new(() => new NotificationService());
        public static NotificationService Instance => lazy.Value;

        public ObservableCollection<NotificationItem> Notifications { get; set; } = new();

        public int NotificationCount => Notifications.Count(n => n.Status == "Approved" || n.Status == "Disapproved");

        // Badge count only counts Approved or Disapproved notifications
        public int BadgeCount => Notifications.Count(n => n.Status == "Approved" || n.Status == "Disapproved");

        // Whether there is any pending request
        public bool HasPendingNotifications => Notifications.Any(n => n.Status == "Pending" || n.Status == "Waiting");

        // Whether there is any notification at all (for button visibility)
        public bool HasAnyNotifications => Notifications.Any();

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public void AddNotification(NotificationItem item)
        {
            Notifications.Add(item);
            OnPropertyChanged(nameof(BadgeCount));
            OnPropertyChanged(nameof(HasPendingNotifications));
            OnPropertyChanged(nameof(HasAnyNotifications));
        }

        public void UpdateStatus(int id, string newStatus)
        {
            var notif = Notifications.FirstOrDefault(n => n.Id == id);
            if (notif != null)
            {
                notif.Status = newStatus;
                OnPropertyChanged(nameof(BadgeCount));
                OnPropertyChanged(nameof(HasPendingNotifications));
                OnPropertyChanged(nameof(HasAnyNotifications));
            }
        }

        public void RemoveNotification(int id)
        {
            var notif = Notifications.FirstOrDefault(n => n.Id == id);
            if (notif != null)
            {
                Notifications.Remove(notif);
                OnPropertyChanged(nameof(BadgeCount));
                OnPropertyChanged(nameof(HasPendingNotifications));
                OnPropertyChanged(nameof(HasAnyNotifications));
            }
        }

    }



}
