using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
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
    /// Interaction logic for AddPlaylistButton.xaml
    /// </summary>
    public partial class AddPlaylistButton : UserControl
    {
        public AddPlaylistButton()
        {
            InitializeComponent();
            AddPlaylistImage.Source = AppImages.AddPlaylistIcon;
        }
        private void ClickedOnIt(object sender, MouseButtonEventArgs e)
        {
            WeakReferenceMessenger.Default.Send(new LeftPanelAddingMessaging(2));
        }
    }
}
