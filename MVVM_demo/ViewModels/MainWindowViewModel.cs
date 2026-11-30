using MVVM_demo.Commands;
using MVVM_demo.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace MVVM_demo.ViewModels
{
    internal class MainWindowViewModel : BaseViewModel
    {
        private readonly Calculator _calculator = new();
        private decimal _price = 5000m;
        private decimal _persent = 10m;
        private bool _isNDS = true;
        private decimal _totalPrice = 0m;

        //результат будет меняться только командой
        public decimal TotalPrice 
        {
            get => _totalPrice;
            set
            {
                SetProperty(ref _totalPrice, value);
                CopyCommand.RaiseCanExecuteChanged();
            }
        } 

        public MainWindowViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => TotalPrice > 0);
        }
        //------свойства
        public decimal Price
        {
            get => _price;
            set => SetProperty(ref _price, value);
        }
        public decimal Persent
        {
            get => _persent;
            set => SetProperty(ref _persent, value);
        }
    
    
        public bool IsNDS
        {
            get => _isNDS;
            set => SetProperty(ref _isNDS, value);
        }

        //--------команды
        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        // методы, с совпадабщей сигнатурой для записи в команды

        private void Calculate()
        {
            TotalPrice = _calculator.FinalPrice(_price, _persent, _isNDS);
        }

        private void Reset()
        {
            Price = 5000m;
            Persent = 10m;
            IsNDS = true;
            TotalPrice = 0m;
        }

        private void Copy()
        {
            Clipboard.SetText(TotalPrice.ToString());
        }

    }
}
