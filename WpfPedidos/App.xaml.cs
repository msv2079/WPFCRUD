using System.Globalization;
using System.Windows;
using WpfPedidos.Views;

namespace WpfPedidos
{
	public partial class App : Application
	{
		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);

			var culture = new CultureInfo("pt-BR");
			Thread.CurrentThread.CurrentCulture = culture;
			Thread.CurrentThread.CurrentUICulture = culture;

			FrameworkElement.LanguageProperty.OverrideMetadata(
				typeof(FrameworkElement),
				new FrameworkPropertyMetadata(
					System.Windows.Markup.XmlLanguage.GetLanguage("pt-BR")
				)
			);

			var login = new LoginWindow();
			login.Show();
		}
	}
}
