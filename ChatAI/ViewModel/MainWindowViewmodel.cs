using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatAI.ViewModel
{
    public partial class MainWindow : BindableBase
    {
        private readonly IRegionManager _regionManager;

        public DelegateCommand NavigateHomeCommand { get; }
        public DelegateCommand NavigateNavigationCommand { get; }
        public MainWindow(IRegionManager regionManager)
        {
            _regionManager = regionManager;

            NavigateHomeCommand = new DelegateCommand(OpenHome);
            NavigateNavigationCommand = new DelegateCommand(OpenNavigation);
        }

        private void OpenHome()
        {
            _regionManager.RequestNavigate("MainRegion", "HomeView");
        }

        private void OpenNavigation()
        {

        }
    }
}
