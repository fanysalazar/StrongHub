using StrongHub.Data;
using StrongHub.Models;

namespace StrongHub.Controllers;

/// <summary>
/// Registers new members after checking every field.
/// </summary>
public class RegisterController
{
    private readonly IRepository<BasicUser> _users;
    private readonly IRepository<Trainer> _trainers;
    private readonly IRepository<Admin> _admins;

    /// <summary>Creates the controller with the data it needs.</summary>
    public RegisterController(IRepository<BasicUser> users, IRepository<Trainer> trainers, IRepository<Admin> admins)
    {
        _users = users;
        _trainers = trainers;
        _admins = admins;
    }

    /// <summary>
    /// Validates the data and saves a new member. The age, weight and height arrive as text
    /// because they come from text boxes. Throws ValidationException with a clear message.
    /// </summary>
    /// <returns>The new member.</returns>
    public BasicUser Register(string name, string username, string password, string ageText, string weightText, string heightText)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ValidationException("The name is required.");
        }
        if (string.IsNullOrWhiteSpace(username) || username.Trim().Length < 3 || username.Contains(" "))
        {
            throw new ValidationException("The username needs at least 3 characters and no spaces.");
        }
        if (UsernameExists(username.Trim()))
        {
            throw new ValidationException("That username is already used.");
        }

        if (string.IsNullOrEmpty(password) || password.Length < 6)
        {
            throw new ValidationException("The password needs at least 6 characters.");
        }

        int age;
        if (!int.TryParse(ageText, out age) || age < 10 || age > 100)
        {
            throw new ValidationException("The age must be a whole number between 10 and 100.");
        }
        double weight;
        if (!TryReadNumber(weightText, out weight) || weight < 20 || weight > 300)
        {
            throw new ValidationException("The weight must be between 20 and 300 kg.");
        }
        double height;
        if (!TryReadNumber(heightText, out height) || height < 1.0 || height > 2.5)
        {
            throw new ValidationException("The height must be between 1.0 and 2.5 meters.");
        }

        BasicUser user = new BasicUser();
        user.Name = name.Trim();
        user.Username = username.Trim();
        user.Password = PasswordHasher.Hash(password);
        user.Age = age;
        user.WeightKg = weight;
        user.HeightM = height;
        user.Bmi = BasicUser.CalculateBmi(weight, height);
        user.TrainerId = 0;
        _users.Add(user);
        return user;
    }

    /// <summary>
    /// Calculates the BMI from text, only to show a preview while the user types.
    /// Returns 0 when the numbers are not valid yet.
    /// </summary>
    public static double PreviewBmi(string weightText, string heightText)
    {
        double weight;
        double height;
        if (TryReadNumber(weightText, out weight) && TryReadNumber(heightText, out height))
        {
            return BasicUser.CalculateBmi(weight, height);
        }
        return 0;
    }

    /// <summary>True if a member, a trainer or the admin already has that username.</summary>
    private bool UsernameExists(string username)
    {
        return _users.GetAll().Any(u => SameName(u, username))
            || _trainers.GetAll().Any(t => SameName(t, username))
            || _admins.GetAll().Any(a => SameName(a, username));
    }

    /// <summary>True if the user has that username (upper/lower case ignored).</summary>
    private static bool SameName(User user, string username)
    {
        return string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Reads a decimal number written with a comma or with a point.</summary>
    private static bool TryReadNumber(string text, out double number)
    {
        number = 0;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }
        string fixedText = text.Trim().Replace(',', '.');
        return double.TryParse(fixedText, System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out number);
    }
}
