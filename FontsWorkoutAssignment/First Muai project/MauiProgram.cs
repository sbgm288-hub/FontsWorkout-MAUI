using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

namespace First_Muai_project
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                // Initialize the .NET MAUI Community Toolkit
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    #region Custom Fonts
                    fonts.AddFont("MaterialSymbols 1.ttf", "MaterialSymbolsFont");
                    #endregion
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}

