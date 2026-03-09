namespace PelnyFormularzRejestracji;

public partial class MainPage : ContentPage

{

    public MainPage()

    {

        InitializeComponent();

    }



    private List<string> ValidateRegistrationForm()

    {
        /****************************
        nazwa funkcji: ValidateRegistrationForm
        opis funkcji: sprawdza czy są błedy w danych podanych przez użytkownika
        parametry: brak
        zwracany typ i opis: List<string>; zwracane są błędy, które popełnił użytkownik przy wprowadzaniu danych do formularza
        autor: E.P.
        *****************************/


        List<string> errors = new List<string>();



        string email = EmailEntry.Text ?? string.Empty;

        string password = PasswordEntry.Text ?? string.Empty;

        string confirmPassword = ConfirmPasswordEntry.Text ?? string.Empty;

        string ageText = AgeEntry.Text ?? string.Empty;

        bool termsAccepted = TermsCheckBox.IsChecked;

        int age;

        // TODO: Implementujcie wszystkie walidacje 

        // Email: nie pusty, zawiera @ i . 

        // Hasło: nie puste, min 8 znaków, cyfra, wielka litera 

        // Potwierdzenie: nie puste, zgadza się z hasłem 

        // Wiek: liczba, między 13 a 120 

        // Regulamin: musi być zaznaczony 

        if (string.IsNullOrWhiteSpace(email))
        {
            errors.Add("Email nie może być pusty");
        }
        else if(!email.Contains("@")|| !email.Contains("."))
        {
            errors.Add("Email musi zawierać '@' i '.'");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            errors.Add("Hasło nie może być puste");
        }
        else if (!IsPasswordStrong(password))
        {
            errors.Add("Hasło nie jest wystarczająco silne: musi mieć co najmniej 8 znaków i zawierać co najmniej 1 jedną dużą literę i co najmniej jedną cyfrę");
        }

        if (string.IsNullOrWhiteSpace(confirmPassword))
        {
            errors.Add("Potwierdzenie hasła nie może być puste");
        }
        else if (confirmPassword != password)
        {
            errors.Add("Potwierdzenie hasła musi być takie samo jak hasło");
        }

        if (!int.TryParse(ageText, out age))
        {
            errors.Add("Wiek musi być liczbą");
        }
        else if(int.TryParse(ageText, out age)&& age < 13)
        {
            errors.Add("Musisz mieć conajmniej 13 lat");
        }
        else if(int.TryParse(ageText, out age)&& age > 120)
        {
            errors.Add("Wiek musi być realistyczny");
        }

        if (!termsAccepted)
        {
            errors.Add("Musisz zgadzać się z regulaminem");
        }

            return errors;

    }



    private bool IsPasswordStrong(string password)

    {
        /****************************
        nazwa funkcji: IsPasswordStrong
        opis funkcji: sprawdza czy hasło jest silne
        parametry: password - hasło do sprawdzenia
        zwracany typ i opis: bool; zwraca informację czy podane hasło jest silne
        autor: E.P.
        *****************************/

        // TODO: Sprawdzić, czy hasło ma: 

        // – co najmniej 8 znaków 

        // – co najmniej 1 cyfrę 

        // – co najmniej 1 wielką literę 

        if (password.Length>=8 && password.Any(c => char.IsUpper(c)) || password.Any(c => char.IsDigit(c))){
            return true;
        }

        return false;

    }



    private void OnRegisterClicked(object sender, EventArgs e)

    {

        List<string> errors = ValidateRegistrationForm();



        if (errors.Count > 0)

        {

            string errorMessage = string.Join("\n• ", errors);

            DisplayAlert("Błędy walidacji", "• " + errorMessage, "OK");

        }

        else

        {

            DisplayAlert("Sukces", "Rejestracja zakończona pomyślnie!", "OK");



            // Czyszczenie pól 

            EmailEntry.Text = string.Empty;

            PasswordEntry.Text = string.Empty;

            ConfirmPasswordEntry.Text = string.Empty;

            AgeEntry.Text = string.Empty;

            TermsCheckBox.IsChecked = false;

        }

    }

} 