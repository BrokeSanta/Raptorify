using NAudio.Wave;
using NAudio.Lame;
using NAudio.Vorbis;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ImageMagick;
using System.Security.Cryptography;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows;

namespace Raptorify
{
    public class AudioTrack
    {
        public string name { get; set; }
        public string path { get; set; }
        public string imagelarge { get; set; }
        [JsonProperty]
        public Guid songreference { get; private set; }
        [JsonIgnore]
        public bool isitavailable { get; set; } = true;
        public AudioTrack()
        {

        }
        public AudioTrack(string name, string path, string imageplace)
        {
            this.name = name;
            songreference = Guid.NewGuid();
            using (var img = new MagickImage(imageplace))
            {
                img.Resize(new MagickGeometry(512, 512) { IgnoreAspectRatio = true });
                Directory.CreateDirectory($"Music/{songreference}");
                string newpath = $"Music/{songreference}/{songreference}.mp3";
                if (!path.EndsWith(".mp3",StringComparison.OrdinalIgnoreCase))
                {
                    var bytes = ManagerSystem.ConvertToMp3Bytes(path);
                    File.WriteAllBytes(newpath, bytes);
                    this.path = newpath;
                }
                else
                {
                    File.Copy(path, newpath,true);
                    this.path = newpath;
                }
                imagelarge = $"Music/{songreference}/imagelarge.jpg";
                img.Write(imagelarge);
            }
        }
        public void SaveAsJson()
        {
            string json = JsonConvert.SerializeObject(this, Formatting.Indented);
            File.WriteAllText($"Music/{songreference}/data.json",json);
        }
    }
    public class RaptorPlaylist
    {
        public string name { get; set; }
        public string description { get; set; }
        public string imagelarge { get; set; }
        [JsonProperty]
        public List<Guid> songreferences { get; private set; }
        [JsonIgnore]
        public List<AudioTrack> songs { get; set; } = new();
        public RaptorPlaylist()
        {

        }
        public RaptorPlaylist(string name, string description,string imageplace, List<Guid> songreferences)
        {
            this.name = name;
            this.description = description;
            this.songreferences = songreferences;
            using (var img = new MagickImage(imageplace))
            {
                img.Resize(new MagickGeometry(512, 512) { IgnoreAspectRatio = true });
                Directory.CreateDirectory($"Playlists/{name}");
                imagelarge = $"Playlists/{name}/imagelarge.jpg";
                img.Write(imagelarge);
            }
        }
        public void SaveAsJson()
        {
            string json = JsonConvert.SerializeObject(this, Formatting.Indented);
            File.WriteAllText($"Playlists/{name}/data.json", json);
        }
        public void ReadyTheSongs(List<AudioTrack> songs)
        {
            List<AudioTrack> newlist = new();
            foreach (Guid reference in songreferences)
            {
                AudioTrack? song = songs.FirstOrDefault(item => reference == item.songreference);
                if (song != null && song.isitavailable == true)
                {
                    newlist.Add(song);
                }
            }
            this.songs = newlist;
        }

    }
    internal class ManagerSystem
    {
        public static byte[] ConvertToMp3Bytes(string input)
        {
            using (var memoryStream = new MemoryStream())
            {
                WaveStream reader;

                if (input.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase))
                {
                    reader = new VorbisWaveReader(input);
                }
                else if (input.EndsWith(".m4a", StringComparison.OrdinalIgnoreCase) ||  input.EndsWith(".aac", StringComparison.OrdinalIgnoreCase))
                {
                    reader = new MediaFoundationReader(input);
                }
                else
                {
                    reader = new AudioFileReader(input);
                }

                using (reader)
                using (var writer = new LameMP3FileWriter(memoryStream, reader.WaveFormat, 128))
                {
                    reader.CopyTo(writer);
                    return memoryStream.ToArray();
                }
            }
        }
        public static Type LoadFromJson<Type>(string path) where Type : class
        {
            string json = File.ReadAllText(path, Encoding.UTF8);
            return JsonConvert.DeserializeObject<Type>(json)!;
        }
        public static List<RaptorPlaylist> GetPlaylists()
        {
            List<RaptorPlaylist> tobereturned = new();
            Directory.CreateDirectory("Playlists");
            foreach (string playlistpath in Directory.GetDirectories("Playlists"))
            {
                RaptorPlaylist playlist;
                try
                {
                    playlist = LoadFromJson<RaptorPlaylist>($"{playlistpath}/data.json");
                }
                catch (Exception ex)
                {
                    Directory.Delete(playlistpath, true);
                    continue;
                }
                if (!File.Exists(playlist.imagelarge))
                {
                    var resourcestream = Application.GetResourceStream(AppImages.NoAlbumPlaylist);
                    using (var fs = new FileStream(playlist.imagelarge, FileMode.Create))
                        resourcestream.Stream.CopyTo(fs);
                }
                tobereturned.Add(playlist);
            }
            return tobereturned;
        }
        public static List<AudioTrack> GetMusic()
        {
            List<AudioTrack> tobereturned = new();
            Directory.CreateDirectory("Music");
            foreach (string songpath in Directory.GetDirectories("Music"))
            {
                AudioTrack song;
                try
                {
                    song = LoadFromJson<AudioTrack>($"{songpath}/data.json");
                }
                catch (Exception ex)
                {
                    Directory.Delete(songpath, true);
                    continue;
                }
                if (!File.Exists(song.imagelarge))
                {
                    var resourcestream = Application.GetResourceStream(AppImages.NoAlbumSong);
                    using (var fs = new FileStream(song.imagelarge, FileMode.Create))
                        resourcestream.Stream.CopyTo(fs);
                }
                if (!File.Exists(song.path))
                    song.isitavailable = false;
                tobereturned.Add(song);
            }
            return tobereturned;
        }
        public static RaptorPlaylist? CheckAndGetASpesificPlaylist(RaptorPlaylist list)
        {
            RaptorPlaylist playlist;
            try
            {
                playlist = LoadFromJson<RaptorPlaylist>($"Playlists/{list.name}/data.json");
            }
            catch (Exception ex)
            {
                return null;
            }
            if (!File.Exists(playlist.imagelarge))
            {
                var resourcestream = Application.GetResourceStream(AppImages.NoAlbumPlaylist);
                using (var fs = new FileStream(playlist.imagelarge, FileMode.Create))
                    resourcestream.Stream.CopyTo(fs);
            }
            return playlist;
        }
    }
    internal static class AppImages
    {
        public static readonly BitmapImage Play = new(new Uri("pack://application:,,,/Resources/playimage.png"));
        public static readonly BitmapImage Stop = new(new Uri("pack://application:,,,/Resources/playingimage.png"));
        public static readonly BitmapImage RemoveFromPlaylist = new(new Uri("pack://application:,,,/Resources/RemoveFromPlaylist.png"));
        public static readonly BitmapImage RepeatNonActive = new(new Uri("pack://application:,,,/Resources/repeatnonactive.png"));
        public static readonly BitmapImage RepeatActive = new(new Uri("pack://application:,,,/Resources/repeatactive.png"));
        public static readonly BitmapImage ShuffleNonActive = new(new Uri("pack://application:,,,/Resources/nonactiveshuffle.png"));
        public static readonly BitmapImage ShuffleActive = new(new Uri("pack://application:,,,/Resources/activeshuffle.png"));
        public static readonly BitmapImage AddMusicIcon = new(new Uri("pack://application:,,,/Resources/add_music_icon.jpg"));
        public static readonly BitmapImage AddPlaylistIcon = new(new Uri("pack://application:,,,/Resources/AddPlaylistIcon.jpg"));
        public static readonly Uri NoAlbumPlaylist = new("pack://application:,,,/Resources/no_album.jpg");
        public static readonly Uri NoAlbumSong = new("pack://application:,,,/Resources/fallback_song.jpg");
        public static readonly Uri Icon = new("pack://application:,,,/Resources/zencigot.ico");
    }
}
