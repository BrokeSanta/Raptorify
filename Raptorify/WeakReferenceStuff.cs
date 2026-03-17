using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Raptorify
{
    public class SongDeletedMessage : ValueChangedMessage<RaptorPlaylist>
    {
        public SongDeletedMessage(RaptorPlaylist playlist) : base(playlist) { }
    }
    public class SongPlayingMessage : ValueChangedMessage<AudioTrack>
    {
        public SongPlayingMessage(AudioTrack track) : base(track) { }
    }
    public class PlaylistClickedMessage : ValueChangedMessage<RaptorPlaylist>
    {
        public PlaylistClickedMessage(RaptorPlaylist playlist) : base(playlist) { }
    }
    public class LeftPanelAddingMessaging : ValueChangedMessage<int>
    {
        public LeftPanelAddingMessaging(int number) : base(number) { }
    }
    public class CreatePlaylistStepTwoMessage : ValueChangedMessage<RaptorPlaylist>
    {
        public CreatePlaylistStepTwoMessage(RaptorPlaylist playlist) : base(playlist) { }
    }
}
