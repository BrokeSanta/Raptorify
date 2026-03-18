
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
            MainScreen.Closing += MainWindow_Closing;
            ad = new();
            ad.Cache("sponge.mp3");
            ad.Instantiate("bobo", "sponge.mp3", 50, true);
            ad.Play("bobo");
            tracks = ManagerSystem.GetMusic();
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
            WeakReferenceMessenger.Default.Register<AddMusicToPlaylistMessage>(this, (r, m) =>
            {
                var AdditionPage = new AddMusicToPlaylistPage() { playlist = m.Value };
                AdditionPage.Init(tracks);
                PageHost.Content = AdditionPage;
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
        private void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // Dispose your audio system here
            ad?.Dispose();
        }
    }
}