using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FakeFileCreator
{
    public partial class MainForm : Form
    {
        private Random rand = new Random();
        private List<string> cachedWords = new List<string>();
        private static string EnglishWordListURL = @"https://raw.githubusercontent.com/dwyl/english-words/master/words_alpha.txt";
        private string tempWordFile;

        public MainForm()
        {
            InitializeComponent();
            tempWordFile = Path.Combine(Path.GetTempPath(), "words.txt");
            Load += MainForm_Load;
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await DownloadAndCacheWordListAsync();
        }

        private async Task DownloadAndCacheWordListAsync()
        {
            progressBar.Invoke((Action)(() =>
            {
                progressBar.Value = 0;
                progressBar.Maximum = 100;
            }));

            if (!File.Exists(tempWordFile))
            {
                using (var client = new WebClient())
                {
                    client.DownloadProgressChanged += (s, e) =>
                    {
                        progressBar.Invoke((Action)(() =>
                        {
                            progressBar.Value = e.ProgressPercentage;
                        }));
                    };

                    await client.DownloadFileTaskAsync(EnglishWordListURL, tempWordFile);
                }
            }

            while (true)
            {
                try
                {
                    using (FileStream fs = File.Open(tempWordFile, FileMode.Open, FileAccess.Read, FileShare.Read))
                    using (StreamReader sr = new StreamReader(fs))
                    {
                        cachedWords = sr.ReadToEnd().Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                                       .Where(l => l.Length > 2 && l.Length < 14)
                                       .ToList();
                    }
                    break;
                }
                catch (IOException)
                {
                    await Task.Delay(100);
                }
            }

            progressBar.Invoke((Action)(() => progressBar.Value = 0));
        }

        private int GetFileCount()
        {
            if (string.IsNullOrWhiteSpace(filestogenerateTextbox.Text))
            {
                MessageBox.Show("Enter a number of files to generate");
                return -1;
            }

            if (int.TryParse(filestogenerateTextbox.Text, out int v))
                return v;

            MessageBox.Show("Invalid number");
            return -1;
        }

        private string GenerateRandomFilename(List<string> extensions)
        {
            int wordsLong = rand.Next(2, 5);
            string[] w = new string[wordsLong];
            for (int i = 0; i < wordsLong; i++)
                w[i] = cachedWords[rand.Next(cachedWords.Count)];

            return string.Join("_", w) + extensions[rand.Next(extensions.Count)];
        }

        private string GenerateRandomFolderName()
        {
            int wordsLong = rand.Next(1, 3);
            string[] w = new string[wordsLong];
            for (int i = 0; i < wordsLong; i++)
                w[i] = cachedWords[rand.Next(cachedWords.Count)];

            return string.Join(" ", w);
        }

        private void GenerateBinaryFile(string path, int size)
        {
            byte[] data = new byte[size];
            rand.NextBytes(data);
            File.WriteAllBytes(path, data);
        }

        private async Task GenerateFilesAsync(string rootFolder, List<string> extensions, int count)
        {
            if (cachedWords.Count == 0)
                await DownloadAndCacheWordListAsync();

            Directory.CreateDirectory(rootFolder);

            progressBar.Invoke((Action)(() =>
            {
                progressBar.Value = 0;
                progressBar.Maximum = count;
            }));

            filesprocessedlabel.Invoke((Action)(() =>
            {
                filesprocessedlabel.Text = $"0 / {count}";
            }));

            int maxThreads = Math.Max(Environment.ProcessorCount - 2, 1);
            var completedCount = 0;

            List<string> folders = new List<string> { rootFolder };

            int folderCount = Math.Max(1, count / 10);
            for (int i = 0; i < folderCount; i++)
            {
                string parent = folders[rand.Next(folders.Count)];
                string folderPath = Path.Combine(parent, GenerateRandomFolderName());
                Directory.CreateDirectory(folderPath);
                folders.Add(folderPath);
            }

            await Task.Run(() =>
            {
                ParallelOptions options = new ParallelOptions { MaxDegreeOfParallelism = maxThreads };

                while (completedCount < count)
                {
                    Parallel.For(0, count - completedCount, options, _ =>
                    {
                        string folder = folders[rand.Next(folders.Count)];

                        string filename = GenerateRandomFilename(extensions);
                        string path = Path.Combine(folder, filename);

                        bool created = false;
                        lock (rand)
                        {
                            if (!File.Exists(path))
                            {
                                GenerateBinaryFile(path, rand.Next(50000, 8000000));
                                created = true;
                            }
                        }

                        if (created)
                        {
                            int progress = System.Threading.Interlocked.Increment(ref completedCount);
                            progressBar.Invoke((Action)(() => progressBar.Value = progress));
                            filesprocessedlabel.Invoke((Action)(() =>
                                filesprocessedlabel.Text = $"{progress} / {count}"
                            ));
                        }
                    });
                }
            });
        }

        private async void btnDocuments_Click(object sender, EventArgs e)
        {
            int count = GetFileCount();
            if (count <= 0) return;

            var ext = new List<string> { ".txt", ".docx", ".pdf", ".xls", ".xlsx", ".ppt", ".pptx", ".odt", ".rtf" };
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FakeDocs");

            await GenerateFilesAsync(folder, ext, count);
            MessageBox.Show($"Created {count} fake documents");
        }

        private async void btnPictures_Click(object sender, EventArgs e)
        {
            int count = GetFileCount();
            if (count <= 0) return;

            var ext = new List<string> { ".png", ".jpg", ".jpeg" };
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "FakePics");

            await GenerateFilesAsync(folder, ext, count);
            MessageBox.Show($"Created {count} fake pictures");
        }

        private async void btnVideos_Click(object sender, EventArgs e)
        {
            int count = GetFileCount();
            if (count <= 0) return;

            var ext = new List<string> { ".mp4", ".mov", ".avi", ".mkv" };
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "FakeVideos");

            await GenerateFilesAsync(folder, ext, count);
            MessageBox.Show($"Created {count} fake videos");
        }

        private async void btnMusic_Click(object sender, EventArgs e)
        {
            int count = GetFileCount();
            if (count <= 0) return;

            var ext = new List<string> { ".mp3", ".wav", ".flac" };
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), "FakeMusic");

            await GenerateFilesAsync(folder, ext, count);
            MessageBox.Show($"Created {count} fake music files");
        }

        private void filestogenerateTextbox_TextChanged(object sender, EventArgs e)
        {
            string t = filestogenerateTextbox.Text;
            string filtered = new string(t.Where(char.IsDigit).ToArray());
            if (t != filtered)
            {
                int pos = filestogenerateTextbox.SelectionStart;
                filestogenerateTextbox.Text = filtered;
                filestogenerateTextbox.SelectionStart = Math.Min(pos, filtered.Length);
            }
        }

        private async void populate_drive_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Select a drive/folder to fill (C: is blocked)";
                if (fbd.ShowDialog() != DialogResult.OK) return;

                string rootPath = fbd.SelectedPath;
                if (Path.GetPathRoot(rootPath).ToUpper() == @"C:\")
                {
                    MessageBox.Show("Populating C: drive is blocked for safety. Choose another drive.");
                    return;
                }

                var driveInfo = new DriveInfo(rootPath);
                long totalSize = driveInfo.TotalSize;
                long targetFreeSpace = (long)(totalSize * 0.1);
                long currentFreeSpace = driveInfo.AvailableFreeSpace;

                if (MessageBox.Show($"Are you sure you want to fill {rootPath}? This will fill until ~90% of the drive is used!", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                List<(string type, List<string> extensions)> fileTypes = new List<(string, List<string>)>
        {
            ("Documents", new List<string> { ".txt", ".docx", ".pdf", ".xls", ".xlsx", ".ppt", ".pptx", ".odt", ".rtf" }),
            ("Pictures", new List<string> { ".png", ".jpg", ".jpeg" }),
            ("Videos", new List<string> { ".mp4", ".mov", ".avi", ".mkv" }),
            ("Music", new List<string> { ".mp3", ".wav", ".flac" })
        };

                await DownloadAndCacheWordListAsync();

                int maxThreads = Math.Max(Environment.ProcessorCount * 2, 4);
                var folders = new List<string> { rootPath };

                await Task.Run(() =>
                {
                    ParallelOptions options = new ParallelOptions { MaxDegreeOfParallelism = maxThreads };

                    while (currentFreeSpace > targetFreeSpace)
                    {
                        Parallel.For(0, maxThreads, options, _ =>
                        {
                            lock (rand)
                            {
                                var type = fileTypes[rand.Next(fileTypes.Count)];
                                string folder = folders[rand.Next(folders.Count)];
                                if (rand.NextDouble() < 0.25)
                                {
                                    folder = Path.Combine(folders[rand.Next(folders.Count)], GenerateRandomFolderName());
                                    Directory.CreateDirectory(folder);
                                    folders.Add(folder);
                                }

                                int size = rand.Next(1_000_000, 8_000_000);
                                GenerateBinaryFile(Path.Combine(folder, GenerateRandomFilename(type.extensions)), size);
                            }
                        });

                        currentFreeSpace = new DriveInfo(rootPath).AvailableFreeSpace;
                        long usedSpace = totalSize - currentFreeSpace;

                        int progressValue = (int)((usedSpace * 100L) / totalSize);

                        progressBar.Invoke((Action)(() =>
                        {
                            progressBar.Value = Math.Min(100, progressValue);
                        }));

                        filesprocessedlabel.Invoke((Action)(() =>
                        {
                            filesprocessedlabel.Text = $"{FormatBytes(usedSpace)} / {FormatBytes(totalSize)}";
                        }));
                    }
                });

                MessageBox.Show("Drive filling completed.");
            }
        }

        private string FormatBytes(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }
}
