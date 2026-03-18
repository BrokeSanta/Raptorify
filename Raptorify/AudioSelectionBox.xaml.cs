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
    /// Interaction logic for AudioSelectionBox.xaml
    /// </summary>
    public partial class AudioSelectionBox : UserControl
    {
        private AudioTrack _song;
        public AudioSelectionBox()
        {
            InitializeComponent();
        }
        public AudioTrack song
        {
            get => _song;
            set
            {
                _song = value;
                ((ImageBrush)SongImage.Fill).ImageSource = new BitmapImage(new Uri(System.IO.Path.GetFullPath(_song.imagelarge)));
                SongName.Text = _song.name;
            }
        }
    }
}
