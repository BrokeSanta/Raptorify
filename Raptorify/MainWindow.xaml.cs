
using CommunityToolkit.Mvvm.Messaging;
using Newtonsoft.Json;
using Project_Sigmaraptor;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private AudioSystem ad;
        private List<AudioTrack> tracks;
        public MainWindow()
        {
            InitializeComponent();
            tracks = ManagerSystem.GetMusic();
            ad = new();
            ad.Instantiate("bobo", "game_theory.mp3", 40, true);
            ad.Play("bobo");
            GeneralSetUp();
            SetUpLeft();
            WeakReferenceMessenger.Default.Register<PlaylistClickedMessage>(this, (r, m) =>
            {
                PageHost.Content = new PlaylistPage() { playlist = m.Value };
            });
            WeakReferenceMessenger.Default.Register<SongPlayingMessage>(this, (r, m) =>
            {
                AudioTrack song = m.Value;
                ((ImageBrush)BottomSongImage.Fill).ImageSource = new BitmapImage(new Uri(System.IO.Path.GetFullPath(song.imagelarge)));
                BottomSongName.Text = song.name;
            });
            WeakReferenceMessenger.Default.Register<SongDeletedMessage>(this, (r, m) =>
            {
                RaptorPlaylist? newplaylist = ManagerSystem.CheckAndGetASpesificPlaylist(m.Value);
                if (newplaylist != null)
                {
                    newplaylist.ReadyTheSongs(tracks);
                    PageHost.Content = new PlaylistPage() { playlist = newplaylist };
                }
                else
                    PageHost.Content = null;
            });
            WeakReferenceMessenger.Default.Register<LeftPanelAddingMessaging>(this, (r,m) =>
            {
                if (m.Value == 1)
                    PageHost.Content = new AddMusicPage();
                else if (m.Value == 2)
                    PageHost.Content = new AddPlaylistPageOne();
                else
                    PageHost.Content = null;
            });
            WeakReferenceMessenger.Default.Register<CreatePlaylistStepTwoMessage>(this, (r, m) =>
            {

            });
        }
        private void SetUpLeft()
        {
            List<RaptorPlaylist> playlists = ManagerSystem.GetPlaylists();
            LeftPanel.Children.Add(new AddMusicButton());
            LeftPanel.Children.Add(new AddPlaylistButton());
            playlists.ForEach(item =>
            {
                item.ReadyTheSongs(tracks);
                var row = new RowTemplate()
                {
                    playlist = item
                };
                LeftPanel.Children.Add(row);
            });
        }
        private void GeneralSetUp()
        {
            MainScreen.Icon = new BitmapImage(AppImages.Icon);
            ((ImageBrush)BottomSongImage.Fill).ImageSource = new BitmapImage(AppImages.NoAlbumSong);
            PlayOrStopImage.Source = AppImages.Play;
            RepeatImage.Source = AppImages.RepeatNonActive;
            ShuffleImage.Source = AppImages.ShuffleNonActive;
        }
    }
}