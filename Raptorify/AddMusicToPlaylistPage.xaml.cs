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
    /// Interaction logic for AddMusicToPlaylistPage.xaml
    /// </summary>
    public partial class AddMusicToPlaylistPage : UserControl
    {
        private RaptorPlaylist _playlist;
        public AddMusicToPlaylistPage()
        {
            InitializeComponent();
        }
        public RaptorPlaylist playlist
        {
            get => _playlist;
            set
            {
                _playlist = value;
                ((ImageBrush)PlaylistImage.Fill).ImageSource = new BitmapImage(new Uri(System.IO.Path.GetFullPath(_playlist.imagelarge)));
                PlaylistName.Text = _playlist.name;
                DescriptionName.Text = _playlist.description;
            }
        }
        public void Init(List<AudioTrack> songs)
        {
            songs.ForEach(item =>
            {
                var box = new AudioSelectionBox() { song = item };
                MusicPanel.Children.Add(box);
            });
        }
    }
}
