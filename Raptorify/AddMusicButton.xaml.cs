using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Raptorify
{
    /// <summary>
    /// Interaction logic for AddMusicButton.xaml
    /// </summary>
    public partial class AddMusicButton : UserControl
    {
        public AddMusicButton()
        {
            InitializeComponent();
            AddMusicImage.Source = AppImages.AddMusicIcon;
        }
        private void ClickedOnIt(object sender, MouseButtonEventArgs e)
        {
            WeakReferenceMessenger.Default.Send(new LeftPanelAddingMessaging(1));
        }
    }
}
