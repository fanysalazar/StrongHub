using StrongHub.Data;
using StrongHub.Models;

namespace StrongHub.Controllers;

/// <summary>
/// Creates and shows notifications. Also creates the alerts for trainers about
/// members who have not trained or have not been measured.
/// </summary>
public class NotificationController
{
    private readonly IRepository<Notification> _notifications;
    private readonly IRepository<BasicUser> _users;
    private readonly IRepository<Visit> _visits;
    private readonly IRepository<Measurement> _measurements;
    private readonly Session _session;

    /// <summary>Days without a visit before the trainer receives an alert.</summary>
    public int AlertDays { get; set; } = 7;

    /// <summary>Creates the controller with the data it needs.</summary>
    public NotificationController(IRepository<Notification> notifications, IRepository<BasicUser> users,
        IRepository<Visit> visits, IRepository<Measurement> measurements, Session session)
    {
        _notifications = notifications;
        _users = users;
        _visits = visits;
        _measurements = measurements;
        _session = session;
    }

    /// <summary>Saves a new notification for a username.</summary>
    public void Add(string username, string type, string message)
    {
        Notification n = new Notification();
        n.Username = username;
        n.Type = type;
        n.Message = message;
        n.Date = DateTime.Today;
        _notifications.Add(n);
    }

    /// <summary>Returns the notifications of the logged user, newest first.</summary>
    public List<NotificationRow> GetMyNotifications()
    {
        List<Notification> mine = new List<Notification>();
        foreach (Notification n in _notifications.GetAll())
        {
            if (_session.CurrentUser != null && n.Username == _session.CurrentUser.Username)
            {
                mine.Add(n);
            }
        }
        mine.Sort((a, b) => b.Date.CompareTo(a.Date));

        List<NotificationRow> rows = new List<NotificationRow>();
        foreach (Notification n in mine)
        {
            NotificationRow row = new NotificationRow();
            row.Date = n.Date.ToString("yyyy-MM-dd");
            row.Type = n.Type;
            row.Message = n.Message;
            rows.Add(row);
        }
        return rows;
    }

    /// <summary>
    /// For the logged trainer: alerts about each of their members that has not visited the gym
    /// for AlertDays days, or has no measurement in the last 28 days.
    /// Each alert is created only once per day.
    /// </summary>
    public void CreateTrainerAlerts()
    {
        Trainer trainer = _session.GetTrainer();
        if (trainer == null)
        {
            return;
        }
        List<Visit> visits = _visits.GetAll();
        List<Measurement> measurements = _measurements.GetAll();

        foreach (BasicUser member in _users.GetAll())
        {
            if (member.TrainerId != trainer.Id)
            {
                continue;
            }

            // Last visit of the member
            DateTime lastVisit = DateTime.MinValue;
            foreach (Visit v in visits)
            {
                if (v.UserId == member.Id && v.Date > lastVisit)
                {
                    lastVisit = v.Date;
                }
            }
            if (lastVisit == DateTime.MinValue || (DateTime.Today - lastVisit.Date).Days >= AlertDays)
            {
                AddOnce(trainer.Username, "Inactive", member.Name + " has not visited the gym in " + AlertDays + " days or more.");
            }

            // Last measurement of the member
            DateTime lastMeasure = DateTime.MinValue;
            foreach (Measurement m in measurements)
            {
                if (m.UserId == member.Id && m.Date > lastMeasure)
                {
                    lastMeasure = m.Date;
                }
            }
            if (lastMeasure == DateTime.MinValue || (DateTime.Today - lastMeasure.Date).Days >= 28)
            {
                AddOnce(trainer.Username, "Measurement", member.Name + " needs a new body measurement.");
            }
        }
    }

    /// <summary>Adds the notification only if the same one does not exist today.</summary>
    public void AddOnce(string username, string type, string message)
    {
        foreach (Notification n in _notifications.GetAll())
        {
            if (n.Username == username && n.Message == message && n.Date.Date == DateTime.Today)
            {
                return;
            }
        }
        Add(username, type, message);
    }
}
