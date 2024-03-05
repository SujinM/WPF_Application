using AdvancedCalculator.Models;
using AdvancedCalculator.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace AdvancedCalculator.ViewModels
{
    public class TimeCalcViewModel:ViewModelBase
    {
		private TimeConvertorModel _timeConvertor;
		private string _inputTime;

		public string InputTime
		{
			get { return _inputTime; }
			set { _inputTime = value; OnPropertyChanged(); }
		}

		private double _result;

		public double Result
		{
			get { return _result; }
			set { _result = value; OnPropertyChanged(); }
		}

		public ICommand ConvertCommand { get; }

        public TimeCalcViewModel()
        {
            _timeConvertor = new TimeConvertorModel();
			ConvertCommand = new RelayCommand(ConvertTime);
        }

        private void ConvertTime(object obj)
        {
            Result = _timeConvertor.ConvertTimeToDecimal(InputTime);
        }
    }
}
