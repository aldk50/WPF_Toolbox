using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WPF_Toolbox
{

    [ProvideToolboxControl("WPF_Toolbox", true)]
    public partial class Toggle : UserControl,INotifyPropertyChanged
    {
        public Toggle()
        {
            InitializeComponent();
        }
        public bool IsSet
        {
            get { return (bool)GetValue(IsSetProperty); }
            set { SetValue(IsSetProperty, value); }
        }

        public static readonly DependencyProperty IsSetProperty =
            DependencyProperty.Register(nameof(IsSet), typeof(bool), typeof(Toggle), new PropertyMetadata(false, IsToggled));

        private static void IsToggled(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d != null)
            {
                var toggle = (d as Toggle);
                if (e.NewValue is bool && (bool)e.NewValue == true)
                {
                    toggle.offButton.Visibility = Visibility.Hidden;
                    toggle.onButton.Visibility = Visibility.Visible;

                }
                else
                {
                    toggle.onButton.Visibility = Visibility.Hidden;
                    toggle.offButton.Visibility = Visibility.Visible;
                }
            }
        }

        private void onButton_Click(object sender, RoutedEventArgs e)
        {
            IsSet = false;
        }

        private void offButton_Click(object sender, RoutedEventArgs e)
        {
            IsSet = true;
        }


        public Brush ActiveBackground
        {
            get { return (Brush)GetValue(ActiveBackgroundProperty); }
            set { SetValue(ActiveBackgroundProperty, value); OnPropertyChanged(nameof(ActiveBackground)); }
        }

        // Using a DependencyProperty as the backing store for Background.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ActiveBackgroundProperty =
            DependencyProperty.Register(nameof(ActiveBackground), typeof(Brush), typeof(Toggle), new PropertyMetadata(Brushes.Yellow, ActiveBackgroundChanged));

        private static void ActiveBackgroundChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d == null) return;
            var toggle = (Toggle)d;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

}
