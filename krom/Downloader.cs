using System;
using System.Collections.Generic;
using System.Text;
using YoutubeExplode;
using YoutubeExplode.Common;
using YoutubeExplode.Search;
using YoutubeExplode.Videos.Streams;

namespace krom
{
    public class VideoItem
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string VideoId { get; set; }

    }
    public class VideoInfo
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public TimeSpan? Duration { get; set; }
    }

    internal class Downloader 
    {
        public YoutubeClient youtubeClient = new YoutubeClient();

        public async Task DownloadAudioAsync(string url, string filePath) // Mis en Task car le téléchargement est une opération asynchrone
        {
            try
            {
                // Get the information of the video
                var streamManifest = await this.youtubeClient.Videos.Streams.GetManifestAsync(url);
                // Get the higher bitrate audio stream for a better quality
                var audioStreamInfo = streamManifest.GetAudioOnlyStreams().GetWithHighestBitrate();
                // Download the video stream to the specified file path
                await this.youtubeClient.Videos.Streams.DownloadAsync(audioStreamInfo, filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading audio: {ex.Message}");
            }
        }


        public async Task <List<VideoInfo>> SearchVideoAsync(string query)
        {
            var videoList = new List<VideoInfo>();
            try
            {
                
                var videos = await this.youtubeClient.Search.GetVideosAsync(query).CollectAsync(10);
                foreach (var result in videos)
                {
                    videoList.Add(new VideoInfo
                    {
                        Id = result.Id,
                        Title = result.Title,
                        Duration = result.Duration
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Une erreur est survenue :< ", ex);
            }

            return videoList;
        }

        
        
    }
}
