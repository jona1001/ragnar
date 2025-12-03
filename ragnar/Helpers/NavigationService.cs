
using System;
using System.Windows.Controls;

namespace Ragnar.Helpers
{

    public class NavigationService
    {
        private readonly ContentControl _host;
        public NavigationService(ContentControl host) => _host = host;
        public void Navigate(UserControl view) => _host.Content = view;
    }

}

