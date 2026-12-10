namespace StrongHub.Models;

/// <summary>
/// A gym member. Stores personal data, body data and goals.
/// </summary>
public class BasicUser : User
{
    /// <summary>Age in years.</summary>
    public int Age { get; set; }

    /// <summary>Current weight in kilograms.</summary>
    public double WeightKg { get; set; }

    /// <summary>Height in meters.</summary>
    public double HeightM { get; set; }

    /// <summary>Body Mass Index calculated from weight and height.</summary>
    public double Bmi { get; set; }

    /// <summary>Id of the assigned trainer. 0 means no trainer.</summary>
    public int TrainerId { get; set; }

    /// <summary>Body fat percentage the member wants to reach.</summary>
    public double GoalBodyFatPercent { get; set; }

    /// <summary>Muscle mass in kilograms the member wants to reach.</summary>
    public double GoalMuscleKg { get; set; }

    /// <summary>
    /// Calculates BMI = weight / (height * height), rounded to 2 decimals.
    /// Returns 0 when the weight or the height are not valid.
    /// </summary>
    /// <param name="weightKg">Weight in kilograms.</param>
    /// <param name="heightM">Height in meters.</param>
    public static double CalculateBmi(double weightKg, double heightM)
    {
        if (weightKg <= 0 || heightM <= 0)
        {
            return 0;
        }
        return Math.Round(weightKg / (heightM * heightM), 2);
    }

    /// <summary>Text shown in lists: "Name (username)".</summary>
    public override string ToString()
    {
        return Name + " (" + Username + ")";
    }
}
