using System;
using System.Collections.Generic;
using System.IO;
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
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Win32;

namespace Raptorify
{
    /// <summary>
    /// Interaction logic for AddPlaylistPageOne.xaml
    /// </summary>
    public partial class AddPlaylistPageOne : UserControl
    {
        private string _selectedImagePath;

        private static readonly string[] ValidImageExtensions = { ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".webp", ".tiff", ".jfif" };

        private static readonly SolidColorBrush NormalBorder = new SolidColorBrush(Color.FromRgb(90, 90, 94));
        private static readonly SolidColorBrush HighlightBorder = new SolidColorBrush(Color.FromRgb(0, 120, 212));
        private static readonly SolidColorBrush ErrorBorder = new SolidColorBrush(Color.FromRgb(255, 68, 68));
        private static readonly SolidColorBrush WhiteBrush = new SolidColorBrush(Colors.White);
        public AddPlaylistPageOne()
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

        // ===== BROWSE BUTTON =====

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

        // ===== LOAD & VALIDATE =====

        private void LoadImage(string filePath)
        {
            string ext = System.IO.Path.GetExtension(filePath).ToLower();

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

        // ===== SUBMIT =====

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            string playlistName = PlaylistNameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(playlistName))
            {
                ShowError("Please enter a playlist name.");
                return;
            }

            char[] invalid = System.IO.Path.GetInvalidFileNameChars();
            string safeName = new string(playlistName.Where(c => !invalid.Contains(c)).ToArray()).Trim();

            if (string.IsNullOrWhiteSpace(safeName))
            {
                ShowError("Playlist name must contain at least one valid character.");
                return;
            }

            if (Directory.Exists($"Playlists/{safeName}"))
            {
                ShowError("A playlist with that name already exists.");
                return;
            }

            string description = DescriptionTextBox.Text.Trim();
            string imagePath = _selectedImagePath ?? CopyResourceToTemp(AppImages.NoAlbumPlaylist);

            RaptorPlaylist newplaylist = new RaptorPlaylist(safeName, description, imagePath, new List<Guid>());
            newplaylist.SaveAsJson();
            WeakReferenceMessenger.Default.Send(new AddMusicToPlaylistMessage(newplaylist));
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
        }

        private string CopyResourceToTemp(Uri resourceUri)
        {
            string tempPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "fallback_playlist.jpg");
            var resourceStream = Application.GetResourceStream(resourceUri);
            using (var fs = new FileStream(tempPath, FileMode.Create))
                resourceStream.Stream.CopyTo(fs);
            return tempPath;
        }
    }
}

