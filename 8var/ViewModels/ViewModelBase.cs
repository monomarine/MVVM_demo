using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace _8var.ViewModels
{
    //базовый класс для ViewModel
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        //метод для уведомления интерфейса об изменении свойства
        //CallerMemberName автоматически получает имя измененного свойства
        protected void OnPropertyChanged(
            [CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        //метод для безопасного изменения значения свойства
        //если значение изменилось - сохраняем его и отправляем уведомление
        protected bool SetProperty<T>(
            ref T field,
            T value,
            [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return false;
            }

            field = value;
            OnPropertyChanged(propertyName);

            return true;
        }
    }
}