using YoutubeExplode;

namespace krom
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void DownloadBtn(object sender, EventArgs e)
        {
            // instancier la classe Downloader
            var downloaderClient = new Downloader();

            // instancier la classe YoutubeClient
            var youtubeClient = new YoutubeClient();

            // Pour plus tard Downloader <- EntryUI <- user_input 
            //var youtubeUrl = "https://youtu.be/TpmoOmUWMQA?si=ce4Va8718UuvPHpd"; // Example YouTube URL
            try
            {
                var video = await youtubeClient.Videos.GetAsync(this.UrlEntry.Text);
                var title = video.Title;
                var author = video.Author.ChannelTitle;

                if (File.Exists(Path.Combine(FileSystem.AppDataDirectory, video.Title + ".mp3")))
                {
                    await DisplayAlertAsync("Erreur :", "Ce fichier existe déjà, téléchargement impossible", "OK");
                }
                else
                {
                    await DisplayAlertAsync("Début du téléchargement", $"Title: {title}\nAuthor: {author}", "OK");
                    // Chemin compatible Windows + Android (fichier audio.mp4)
                    string filePath = Path.Combine(FileSystem.AppDataDirectory, video.Title + ".mp3");

                    await downloaderClient.DownloadAudioAsync(this.UrlEntry.Text, filePath);

                    await DisplayAlertAsync("Téléchargement terminé", $"Audio téléchargé dans: {filePath}", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"Impossible d'obtenir les informations nécessaires, vérifier le lien: {ex.Message}", "OK");
            }
        }
    }
}
