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
    public partial class PlaylistPage : UserControl
    {
        public PlaylistPage()
        {
            InitializeComponent();
        }

        private RaptorPlaylist playlistmyown;
        public RaptorPlaylist playlist
        {
            get => playlistmyown;
            set
            {
                playlistmyown = value;
                PlaylistName.Text = playlistmyown.name;
                DescriptionName.Text = playlistmyown.description;
                BitmapImage photo = new(new Uri(System.IO.Path.GetFullPath(playlistmyown.imagelarge)));
                ((ImageBrush)PlaylistImage.Fill).ImageSource = photo;
                ApplyDominantColors(photo);
                playlistmyown.songs.ForEach(item =>
                {
                    var songshow = new PlaylistChoice { track = item };
                    songshow.ClickedOnDelete += Songshow_ClickedOnDelete;
                    songshow.ClickedOnPlay += Songshow_ClickedOnPlay;
                    RightPanel.Children.Add(songshow);
                });
            }
        }

        private void Songshow_ClickedOnPlay(object? sender, EventArgs e)
        {
            var choice = (PlaylistChoice)sender!;
            WeakReferenceMessenger.Default.Send(new SongPlayingMessage(choice.track));
        }

        private void Songshow_ClickedOnDelete(object? sender, EventArgs e)
        {
            var song = (PlaylistChoice)sender!;
            playlist.songs.Remove(song.track);
            playlist.songreferences.Remove(song.track.songreference);
            playlist.SaveAsJson();
            WeakReferenceMessenger.Default.Send(new SongDeletedMessage(playlist));
        }

        private List<Color> GetDominantColors(BitmapSource bitmap, int count)
        {
            var formatted = new FormatConvertedBitmap(bitmap, PixelFormats.Bgra32, null, 0);
            int width = formatted.PixelWidth;
            int height = formatted.PixelHeight;
            byte[] pixels = new byte[width * height * 4];
            formatted.CopyPixels(pixels, width * 4, 0);

            var buckets = new Dictionary<(byte r, byte g, byte b), int>();

            for (int i = 0; i < pixels.Length; i += 4)
            {
                byte b = (byte)(pixels[i] / 32 * 32);
                byte g = (byte)(pixels[i + 1] / 32 * 32);
                byte r = (byte)(pixels[i + 2] / 32 * 32);
                byte a = pixels[i + 3];

                if (a < 128) continue;

                var key = (r, g, b);
                if (buckets.ContainsKey(key))
                    buckets[key]++;
                else
                    buckets[key] = 1;
            }

            return buckets
                .OrderByDescending(x => x.Value)
                .Take(count)
                .Select(x => Color.FromRgb(x.Key.r, x.Key.g, x.Key.b))
                .ToList();
        }
        private void ApplyDominantColors(BitmapSource bitmap)
        {
            if (bitmap == null) return;

            var colors = GetDominantColors(bitmap, 5);
            if (colors.Count < 2) return;

            var bg = colors[0];
            var text = colors.FirstOrDefault(c => HasEnoughContrast(bg, c));
            if (text == default) text = GetContrastColor(bg);

            // Spotify-style gradient: dominant color → dark
            Rowzerocanvas.Background = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),  // top
                EndPoint = new Point(0, 1),    // bottom
                GradientStops = new GradientStopCollection
                {
                    new GradientStop(bg, 0.0),// dominant color at top
                    new GradientStop(BlendColors(bg, Color.FromRgb(18, 18, 18), 0.4), 0.4),
                    new GradientStop(Color.FromRgb(18, 18, 18), 3)
                }
            };
            RightPanel.Background = new SolidColorBrush(BlendColors(bg, colors[1], 0.3));
            PlaylistName.Foreground = new SolidColorBrush(text);
            DescriptionName.Foreground = new SolidColorBrush(text);
        }

        private bool HasEnoughContrast(Color a, Color b)
        {
            double brightnessA = (0.299 * a.R + 0.587 * a.G + 0.114 * a.B);
            double brightnessB = (0.299 * b.R + 0.587 * b.G + 0.114 * b.B);
            return Math.Abs(brightnessA - brightnessB) > 80;
        }

        private Color GetContrastColor(Color bg)
        {
            double brightness = (0.299 * bg.R + 0.587 * bg.G + 0.114 * bg.B);
            return brightness > 128 ? Colors.Black : Colors.White;
        }

        private Color BlendColors(Color a, Color b, double ratio)
        {
            return Color.FromRgb(
                (byte)(a.R + (b.R - a.R) * ratio),
                (byte)(a.G + (b.G - a.G) * ratio),
                (byte)(a.B + (b.B - a.B) * ratio)
            );
        }
    }
}