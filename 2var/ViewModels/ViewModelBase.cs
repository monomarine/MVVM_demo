using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace _2var.ViewModels
{
    
    // Скопировал просто из MVVM_demo тк не меняется ничего вприципе по сути 
    
    internal abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected bool SetProperty<T>(ref T oldValue, T newValue, [CallerMemberName] string? prop = null)
        {
            //если нет изменений
            if (EqualityComparer<T>.Default.Equals(oldValue, newValue)) // гранатирует сравнение по значению даже для ссылочных типов
                return false;

            //если есть изменения
            oldValue = newValue;
            OnPropertyChanged(prop);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
