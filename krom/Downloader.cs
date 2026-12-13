using System;
using System.Collections.Generic;
using System.Text;
using YoutubeExplode;
using YoutubeExplode.Search;
using YoutubeExplode.Videos.Streams;

namespace krom
{
    internal class Downloader 
    {
        string title, author, video;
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

        public async Task SearchVideoAsync(string query)
        {
            try
            {
                await foreach(var result in this.youtubeClient.Search.GetVideosAsync(query))
                {
                    var id = result.Id;
                    var title = result.Title;
                    var duration = result.Duration;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Une erreur est survenue :< ", ex);
            }
         }


    }
}
