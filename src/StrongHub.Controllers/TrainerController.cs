using StrongHub.Data;
using StrongHub.Models;

namespace StrongHub.Controllers;

/// <summary>
/// Shows the trainers and lets a member choose one.
/// </summary>
public class TrainerController
{
    private readonly IRepository<Trainer> _trainers;
    private readonly IRepository<BasicUser> _users;
    private readonly Session _session;

    /// <summary>Creates the controller with the data it needs.</summary>
    public TrainerController(IRepository<Trainer> trainers, IRepository<BasicUser> users, Session session)
    {
        _trainers = trainers;
        _users = users;
        _session = session;
    }

    /// <summary>Returns the trainers filtered by type: "All", "Personal" or "Gym".</summary>
    public List<TrainerRow> GetTrainers(string type)
    {
        List<TrainerRow> rows = new List<TrainerRow>();
        foreach (Trainer t in _trainers.GetAll())
        {
            if (type == "All" || t.Type == type)
            {
                TrainerRow row = new TrainerRow();
                row.Id = t.Id;
                row.Name = t.Name;
                row.Type = t.Type;
                rows.Add(row);
            }
        }
        return rows;
    }

    /// <summary>Assigns a trainer to the logged member and saves it.</summary>
    public void AssignTrainer(int trainerId)
    {
        BasicUser member = _session.GetMember();
        if (member == null)
        {
            throw new ValidationException("Only members can choose a trainer.");
        }
        if (_trainers.GetById(trainerId) == null)
        {
            throw new ValidationException("Select a trainer first.");
        }
        member.TrainerId = trainerId;
        _users.Update(member);
    }

    /// <summary>Text that says which trainer the logged member has.</summary>
    public string GetCurrentTrainerText()
    {
        BasicUser member = _session.GetMember();
        if (member == null || member.TrainerId == 0)
        {
            return "You have no trainer yet.";
        }
        Trainer trainer = _trainers.GetById(member.TrainerId);
        if (trainer == null)
        {
            return "You have no trainer yet.";
        }
        return "Your trainer: " + trainer.Name + " (" + trainer.Type + ")";
    }
}
