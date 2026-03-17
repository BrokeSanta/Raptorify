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
    /// Interaction logic for PlaylistChoice.xaml
    /// </summary>
    public partial class PlaylistChoice : UserControl
    {
        public event EventHandler ClickedOnDelete;
        public event EventHandler ClickedOnPlay;
        public PlaylistChoice()
        {
            InitializeComponent();
            PlayAndStopIcon.Source = AppImages.Play;
            DeleteSongFromPlaylistImage.Source = AppImages.RemoveFromPlaylist;
        }
        private AudioTrack mytrack;
        public AudioTrack track
        {
            get => mytrack;
            set
            {
                mytrack = value;
                SongName.Text = mytrack.name;
                ((ImageBrush)SongImage.Fill).ImageSource = new BitmapImage(new Uri(System.IO.Path.GetFullPath(mytrack.imagelarge)));
            }
        }
        private void ClickedOnRight(object sender, MouseButtonEventArgs e)
        {
            ClickedOnDelete?.Invoke(this, e);
        }
        private void ClickedOnLeft(object sender, MouseButtonEventArgs e)
        {
            ClickedOnPlay?.Invoke(this, e);
        }
    }
}
