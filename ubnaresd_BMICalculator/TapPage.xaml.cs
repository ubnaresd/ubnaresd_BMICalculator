namespace ubnaresd_BMICalculator;

public partial class TapPage : ContentPage
{
	string choice = "";
	public TapPage()
	{
		InitializeComponent();
	}

	private void TapMale_Tapped(object sender, TappedEventArgs e)
	{
		choice = "Male";
		FrameMale.BorderColor = Color.FromArgb("#0a0e29");
		FrameFemale.BorderColor = Color.FromArgb("#fdfdfd");
	}

    private void TapFemale_Tapped(object sender, TappedEventArgs e)
    {
        choice = "Female";
        FrameMale.BorderColor = Color.FromArgb("#fdfdfd");
		FrameFemale.BorderColor = Color.FromArgb("#0a0e29");
	}

	double CalculateBmi(double weightLb, double heightIn)
	{
		if (heightIn <= 0) return 0;
		return (weightLb * 703) / (heightIn * heightIn);
	}

	string GetStatus(double bmi)
	{
		if (choice == "Male")
		{
			if (bmi < 18.5) return "Undereight";
			if (bmi < 25) return "Normal weight";
			if (bmi < 30) return "Overweight";
			return "Obese";
		}
		else
		{
			if (bmi < 18) return "Underweight";
			if (bmi < 24) return "Normal weight";
			if (bmi < 29) return "Overweight";
			return "Obese";
		}
	}

	string GetRecommendations(string status)
	{
		switch (status)
		{
			case "Underweight":
				return "-Increase calorie intake with nutrient-rich foods (e.g., nuts, lean protein, whole grains).\n" +
					   "-Incorporate strength training to build muscle mass.\n" +
					   "-Consult a nutritionist if needed.";

			case "Normal weight":
				return "-Maintain a balanced diet with proteins, healthy fats, and fiber.\n" +
					   "-Stay physically active with at least 150 minutes of exercise per week.\n" +
					   "-Keep regular check-ups to monitor overall health.";

			case "Overweight":
				return "-Reduce processed foods and focus on portion control. \n" +
					   "-Engage in regular aerobic exercises (e.g., jogging, swimming) and strength training.\n" +
					   "-Drink plenty of water and track your progress.";
			case "Obese":
			default:
				return "-Consult a doctor for personalized guidance. Start with low-impact exercises (e.g., walking, cycling).\n" +
					   "-Follow a structured weight-loss meal plan and consider behavioral therapy for lifestyle changes.\n" +
					   "-Avoid sugary drinks and maintain a consistent sleep schedule.";
		}

	}

	private async void BtnCalculate_Clicked(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(choice))
		{
			await DisplayAlert("Missing data", "Please select your gender first.", "Ok");
            return;
        }

		double height = SliderHeight.Value;
		double weight = SliderWeight.Value;
		double bmi = CalculateBmi(weight, height);
		string status = GetStatus(bmi);
		string recs = GetRecommendations(status);

		string msg = $"Gender: {choice}\n" +
					 $"BMI: {bmi:F0}\n" +
					 $"Health Status: {status}\n" +
					 "Recommendations:\n" + recs;

		await DisplayAlert("Your calculated BMI results are:", msg, "Ok");
	}
}