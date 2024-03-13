using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using AdvancedCalculator.Utilities;

namespace AdvancedCalculator.ViewModels
{
    class MainViewModel : ViewModelBase
    {
		private object _currentView;

		public object CurrentView
		{
			get { return _currentView; }
			set { _currentView = value; OnPropertyChanged(); }
		}

		public ICommand TimeCalcCommand { get; set; }
		public ICommand PercentCalcCommand { get; set; }

        private void Time(object obj) => CurrentView = new TimeCalcViewModel();
        private void Percent(object obj) => CurrentView = new PercentCalcViewModel();
		//private void IPView(object obj) => CurrentView = new IPViewTextBoxViewModel();

        public MainViewModel()
        {
			TimeCalcCommand = new RelayCommand(Time);
			PercentCalcCommand = new RelayCommand(Percent);
			CurrentView = new TimeCalcViewModel();
        }
    }
}
