using System.Text;

namespace QuestionnaireApp;

public partial class MainPage : ContentPage
{
    private static readonly DateTime InitialEventDate = new(2026, 12, 15);

    public MainPage()
    {
        InitializeComponent();
        UpdateSubmissionState();
    }

    private void OnRequiredFieldChanged(object? sender, TextChangedEventArgs e)
    {
        UpdateSubmissionState();
        ValidationMessageLabel.IsVisible = false;
    }

    private void UpdateSubmissionState()
    {
        ShowResultButton.IsEnabled =
            !string.IsNullOrWhiteSpace(NameEntry.Text) &&
            !string.IsNullOrWhiteSpace(EmailEntry.Text);
    }

    private void OnShowResultClicked(object? sender, EventArgs e)
    {
        var participantName = NameEntry.Text?.Trim() ?? string.Empty;
        var email = EmailEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(participantName) || string.IsNullOrWhiteSpace(email))
        {
            ValidationMessageLabel.Text = "Заполните фамилию, имя и электронную почту.";
            ValidationMessageLabel.IsVisible = true;
            ResultBorder.IsVisible = false;
            return;
        }

        if (!email.Contains('@') || email.StartsWith('@') || email.EndsWith('@'))
        {
            ValidationMessageLabel.Text = "Проверьте адрес электронной почты.";
            ValidationMessageLabel.IsVisible = true;
            ResultBorder.IsVisible = false;
            return;
        }

        var selectedTopics = new List<string>();
        if (ArchitectureCheckBox.IsChecked)
        {
            selectedTopics.Add("архитектура");
        }

        if (CareerCheckBox.IsChecked)
        {
            selectedTopics.Add("карьера");
        }

        var format = OfflineRadioButton.IsChecked
            ? "очно"
            : OnlineRadioButton.IsChecked
                ? "онлайн"
                : "гибридно";

        var summary = new StringBuilder()
            .AppendLine($"Участник: {participantName}")
            .AppendLine($"Электронная почта: {email}")
            .AppendLine($"Направление: {TrackPicker.SelectedItem ?? "не выбрано"}")
            .AppendLine($"Дата участия: {EventDatePicker.Date:dd.MM.yyyy}")
            .AppendLine($"Формат: {format}")
            .AppendLine($"Интересующие темы: {(selectedTopics.Count > 0 ? string.Join(", ", selectedTopics) : "не выбраны")}")
            .AppendLine($"Уровень опыта: {ExperienceSlider.Value:F0} из 10")
            .AppendLine($"Новости: {(NewsSwitch.IsToggled ? "да" : "нет")}")
            .Append($"Ожидания: {(string.IsNullOrWhiteSpace(ExpectationsEditor.Text) ? "не указаны" : ExpectationsEditor.Text.Trim())}")
            .ToString();

        ValidationMessageLabel.IsVisible = false;
        ResultLabel.Text = summary;
        ResultBorder.IsVisible = true;
    }

    private void OnClearClicked(object? sender, EventArgs e)
    {
        NameEntry.Text = string.Empty;
        EmailEntry.Text = string.Empty;
        TrackPicker.SelectedIndex = 0;
        EventDatePicker.Date = InitialEventDate;
        ExpectationsEditor.Text = string.Empty;

        OfflineRadioButton.IsChecked = true;
        OnlineRadioButton.IsChecked = false;
        HybridRadioButton.IsChecked = false;
        ArchitectureCheckBox.IsChecked = false;
        CareerCheckBox.IsChecked = false;
        NewsSwitch.IsToggled = true;
        ExperienceSlider.Value = 5;

        ValidationMessageLabel.Text = "Заполните фамилию, имя и электронную почту.";
        ValidationMessageLabel.IsVisible = false;
        ResultLabel.Text = string.Empty;
        ResultBorder.IsVisible = false;
        UpdateSubmissionState();
    }
}
