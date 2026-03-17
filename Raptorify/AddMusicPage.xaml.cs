using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Raptorify
{
    public partial class AddMusicPage : UserControl
    {
        private string _selectedImagePath;
        private string _selectedAudioPath;

        private static readonly string[] ValidImageExtensions = { ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".webp", ".tiff", ".jfif" };
        private static readonly string[] ValidAudioExtensions = { ".mp3", ".wav", ".ogg", ".m4a", ".aac", ".wma", ".aiff" };

        private static readonly SolidColorBrush NormalBorder = new SolidColorBrush(Color.FromRgb(90, 90, 94));
        private static readonly SolidColorBrush HighlightBorder = new SolidColorBrush(Color.FromRgb(0, 120, 212));
        private static readonly SolidColorBrush ErrorBorder = new SolidColorBrush(Color.FromRgb(255, 68, 68));
        private static readonly SolidColorBrush WhiteBrush = new SolidColorBrush(Colors.White);

        public AddMusicPage()
        {
            InitializeComponent();
        }

        // ===== IMAGE DRAG & DROP =====

        private void ImageDrop_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                ImageDropZone.BorderBrush = HighlightBorder;
                e.Effects = DragDropEffects.Copy;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        private void ImageDrop_DragLeave(object sender, DragEventArgs e)
        {
            ImageDropZone.BorderBrush = NormalBorder;
        }

        private void ImageDrop_Drop(object sender, DragEventArgs e)
        {
            ImageDropZone.BorderBrush = NormalBorder;

            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;

            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0)
            {
                LoadImage(files[0]);
            }
        }

        // ===== AUDIO DRAG & DROP =====

        private void AudioDrop_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                AudioDropZone.BorderBrush = HighlightBorder;
                e.Effects = DragDropEffects.Copy;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        private void AudioDrop_DragLeave(object sender, DragEventArgs e)
        {
            AudioDropZone.BorderBrush = NormalBorder;
        }

        private void AudioDrop_Drop(object sender, DragEventArgs e)
        {
            AudioDropZone.BorderBrush = NormalBorder;

            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;

            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0)
            {
                LoadAudio(files[0]);
            }
        }

        // ===== BROWSE BUTTONS =====

        private void BrowseImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select an Image",
                Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.webp|All Files|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                LoadImage(dialog.FileName);
            }
        }

        private void BrowseAudio_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select an Audio File",
                Filter = "Audio Files|*.mp3;*.wav;*.ogg;*.aac;*.wma|All Files|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                LoadAudio(dialog.FileName);
            }
        }

        // ===== LOAD & VALIDATE =====

        private void LoadImage(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLower();

            if (!ValidImageExtensions.Contains(ext))
            {
                ShowError("Invalid file. Please select a valid image (.png, .jpg, .bmp, .gif, .webp, .tiff, .jfif).");
                ImageDropZone.BorderBrush = ErrorBorder;
                return;
            }

            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(filePath);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();

                ((ImageBrush)ImagePreview.Fill).ImageSource = bitmap;
                ImagePlaceholder.Visibility = Visibility.Collapsed;
                _selectedImagePath = filePath;
                ClearError();
            }
            catch
            {
                ShowError("The selected file could not be loaded as an image.");
                ImageDropZone.BorderBrush = ErrorBorder;
                _selectedImagePath = null;
            }
        }

        private void LoadAudio(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLower();

            if (!ValidAudioExtensions.Contains(ext))
            {
                ShowError("Invalid file. Please select a valid audio file (.mp3, .wav, .ogg, .aac, .wma, .aiff).");
                AudioDropZone.BorderBrush = ErrorBorder;
                return;
            }

            _selectedAudioPath = filePath;
            AudioFileLabel.Text = Path.GetFileName(filePath);
            AudioFileLabel.Foreground = WhiteBrush;
            ClearError();
        }

        // ===== SUBMIT =====

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            string songName = SongNameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(songName))
            {
                ShowError("Please enter a song name.");
                return;
            }

            if (string.IsNullOrEmpty(_selectedAudioPath))
            {
                ShowError("Please select an audio file.");
                return;
            }
            string songNameLocal = SongNameTextBox.Text.Trim();
            string imagePath = _selectedImagePath ?? CopyResourceToTemp(AppImages.NoAlbumSong);
            string audioPath = _selectedAudioPath;
            ResetPage();
            AudioTrack newsong = new AudioTrack(songNameLocal,audioPath,imagePath);
            newsong.SaveAsJson();
            // TODO: Handle the submitted data
            // songName, _selectedImagePath, _selectedAudioPath
            MessageBox.Show($"Song '{songName}' added successfully!", "Success",
                MessageBoxButton.OK, MessageBoxImage.Information);

        }
        private void ResetPage()
        {
            SongNameTextBox.Text = "";
            ((ImageBrush)ImagePreview.Fill).ImageSource = null;
            ImagePlaceholder.Visibility = Visibility.Visible;
            AudioFileLabel.Text = "Drop audio file here or click Browse";
            AudioFileLabel.Foreground = new SolidColorBrush(Color.FromRgb(136, 136, 136));
            _selectedImagePath = null;
            _selectedAudioPath = null;
            ClearError();
        }
        // ===== HELPERS =====

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
        }

        private void ClearError()
        {
            ErrorMessage.Text = "";
            ImageDropZone.BorderBrush = NormalBorder;
            AudioDropZone.BorderBrush = NormalBorder;
        }
        private string CopyResourceToTemp(Uri resourceUri)
        {
            string tempPath = Path.Combine(Path.GetTempPath(), "fallback_song.jpg");
            var resourceStream = Application.GetResourceStream(resourceUri);
            using (var fs = new FileStream(tempPath, FileMode.Create))
                resourceStream.Stream.CopyTo(fs);
            return tempPath;
        }
    }
}