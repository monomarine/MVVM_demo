using System.Windows;

namespace _6var
{
    // Минимальный InitializeComponent() — без бизнес-логики.
    // Вся логика и состояние — во ViewModel.
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
    }
}