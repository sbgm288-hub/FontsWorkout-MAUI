using First_Muai_project.ViewModels;
using First_Muai_project.Views;

namespace First_Muai_project
{
    public partial class AppShell : Shell
    {
        public AppShell(AppShellViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;

            // דפים שעוברים אליהם בקוד ולא מופיעים בתפריט
            Routing.RegisterRoute(nameof(NewCheckPage), typeof(NewCheckPage));
            Routing.RegisterRoute(nameof(ResultPage), typeof(ResultPage));
        }
    }
}
