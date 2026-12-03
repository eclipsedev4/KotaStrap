using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KotaStrap.UI.ViewModels.Settings;

namespace KotaStrap.UI.Elements.Settings.Pages
{
    /// <summary>
    /// Interaction logic for KotaStrapPage.xaml
    /// </summary>
    public partial class KotaStrapPage
    {
        public KotaStrapPage()
        {
            DataContext = new KotaStrapViewModel();
            InitializeComponent();
        }
    }
}
