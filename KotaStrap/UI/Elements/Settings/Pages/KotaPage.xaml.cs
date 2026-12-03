using System.Windows.Media.Imaging;

using KotaStrap.UI.ViewModels.Settings;

namespace KotaStrap.UI.Elements.Settings.Pages
{
    /// <summary>
    /// Interaction logic for KotaPage.xaml
    /// </summary>
    public partial class KotaPage
    {
        public KotaPage()
        {
            DataContext = new KotaViewModel();
            InitializeComponent();

            string logo = App.Settings.Prop.Theme.GetFinal() == Theme.Light ? "WordmarkLight.png" : "WordmarkDark.png";
            Wordmark.Source = new BitmapImage(new Uri($"pack://application:,,,/Resources/{logo}"));
        }
    }
}
