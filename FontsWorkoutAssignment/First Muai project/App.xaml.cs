using First_Muai_project.Models;
using First_Muai_project.ViewModels;
using First_Muai_project.Views;

namespace First_Muai_project
{
    public partial class App : Application
    {
        // המשתמש המחובר. null - אף אחד לא מחובר
        public User? CurrentUser { get; set; } = null;

        public App()
        {
            InitializeComponent();
        }

        // מתחילים ללא Shell: רק מסך הכניסה (וממנו אפשר לעבור להרשמה)
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new SignInPage()));
        }

        // נקרא אחרי התחברות או הרשמה מוצלחת: שומרים את המשתמש ועוברים ל-Shell
        public static void EnterApp(User user)
        {
            App app = (App)Current!;
            app.CurrentUser = user;
            app.Windows[0].Page = new AppShell(new AppShellViewModel());
        }
    }
}
