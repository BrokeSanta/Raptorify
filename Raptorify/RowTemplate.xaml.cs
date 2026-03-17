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
    /// Interaction logic for RowTemplate.xaml
    /// </summary>
    public partial class RowTemplate : UserControl
    {
        private RaptorPlaylist inlandplaylist;
        public RowTemplate()
        {
            InitializeComponent();
        }
        public RaptorPlaylist playlist
        {
            get => inlandplaylist;
            set
            {
                inlandplaylist = value;
                TitleName.Text = inlandplaylist.name;
                ((ImageBrush)PhotoRect.Fill).ImageSource = new BitmapImage(new Uri(System.IO.Path.GetFullPath(inlandplaylist.imagelarge)));
            }
        }
        private void ClickedOnIt(object sender, MouseButtonEventArgs e)
        {
            WeakReferenceMessenger.Default.Send(new PlaylistClickedMessage(playlist));
        }
    }
}
