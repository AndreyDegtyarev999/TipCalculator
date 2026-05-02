using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace TipCalculator.ViewModels
{
    public class TipCalculatorViewModel : ViewModelBase
    {
        private double _billAmount;
        private double _tipPercentage;
        private int _numberOfPeople;
        private bool _roundUp;
        public TipCalculatorViewModel()
        {
            _billAmount = 0;
            _tipPercentage = 10;
            _numberOfPeople = 1;
            _roundUp = false;
            CalculateCommand = new RelayCommand(Recalculate, CanCalculate);
            ResetCommand = new RelayCommand(Reset, _ => true);
            Recalculate(null);
        }
        public double BillAmount
        {
            get => _billAmount;
            set
            {
                if (SetProperty(ref _billAmount, value))
                {
                    Recalculate(null);
                    (CalculateCommand as RelayCommand)?.RaiseCanExecuteChanged();
                }
            }
        }
        public double TipPercentage
        {
            get => _tipPercentage;
            set
            {
                if (SetProperty(ref _tipPercentage, value))
                {
                    Recalculate(null);
                }
            }
        }
        public int NumberOfPeople
        {
            get => _numberOfPeople;
            set
            {
                int corrected = Math.Max(1, value);
                if (SetProperty(ref _numberOfPeople, corrected))
                {
                    Recalculate(null);
                    (CalculateCommand as RelayCommand)?.RaiseCanExecuteChanged();
                }
            }
        }
        public bool RoundUp
        {
            get => _roundUp;
            set
            {
                if (SetProperty(ref _roundUp, value))
                {
                    Recalculate(null);
                }
            }
        }
        public double TipAmount { get; private set; }
        public double TotalAmount { get; private set; }
        public double AmountPerPerson { get; private set; }
        public ICommand CalculateCommand { get; }
        public ICommand ResetCommand { get; }
        private void Recalculate(object parameter)
        {
            double tip = BillAmount * (TipPercentage / 100.0);
            double total = BillAmount + tip;
            double perPerson = total / NumberOfPeople;
            if (RoundUp)
            {
                total = Math.Ceiling(total);
                perPerson = Math.Ceiling(perPerson);
                tip = total - BillAmount;
            }
            TipAmount = tip;
            TotalAmount = total;
            AmountPerPerson = perPerson;
            OnPropertyChanged(nameof(TipAmount));
            OnPropertyChanged(nameof(TotalAmount));
            OnPropertyChanged(nameof(AmountPerPerson));
        }
        private bool CanCalculate(object parameter) => BillAmount > 0 && NumberOfPeople >= 1;
        private void Reset(object parameter)
        {
            BillAmount = 0;
            TipPercentage = 10;
            NumberOfPeople = 1;
            RoundUp = false;
        }
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}