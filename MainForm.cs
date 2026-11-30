using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System;
using System.IO;
using System.Windows.Forms;

namespace AstraX
{
    public class MainForm : Form
    {
        private readonly WebView2 browser = new();
        private readonly TextBox addressBar = new();
        private readonly Button backButton = new();
        private readonly Button forwardButton = new();
        private readonly Button reloadButton = new();

        public MainForm()
        {
            Text = "AstraX";
            Width = 1200;
            Height = 750;
            StartPosition = FormStartPosition.CenterScreen;

            string iconPath = Path.Combine(AppContext.BaseDirectory, "AstraX.ico");
            if (File.Exists(iconPath))
                Icon = new System.Drawing.Icon(iconPath);

            BuildUI();

            Shown += async (_, _) => await StartBrowser();
        }

        private void BuildUI()
        {
            var top = new Panel
            {
                Dock = DockStyle.Top,
                Height = 45
            };

            backButton.Text = "←";
            backButton.Width = 45;
            backButton.Dock = DockStyle.Left;
            backButton.Click += (_, _) =>
            {
                if (browser.CanGoBack)
                    browser.GoBack();
            };

            forwardButton.Text = "→";
            forwardButton.Width = 45;
            forwardButton.Dock = DockStyle.Left;
            forwardButton.Click += (_, _) =>
            {
                if (browser.CanGoForward)
                    browser.GoForward();
            };

            reloadButton.Text = "⟳";
            reloadButton.Width = 45;
            reloadButton.Dock = DockStyle.Left;
            reloadButton.Click += (_, _) => browser.Reload();

            addressBar.Dock = DockStyle.Fill;
            addressBar.Font = new System.Drawing.Font("Segoe UI", 11);
            addressBar.KeyDown += AddressBar_KeyDown;

            top.Controls.Add(addressBar);
            top.Controls.Add(reloadButton);
            top.Controls.Add(forwardButton);
            top.Controls.Add(backButton);

            browser.Dock = DockStyle.Fill;

            Controls.Add(browser);
            Controls.Add(top);
        }

        private async System.Threading.Tasks.Task StartBrowser()
        {
            try
            {
                string dataFolder = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "AstraX",
                    "BrowserData"
                );

                Directory.CreateDirectory(dataFolder);

                var environment =
                    await CoreWebView2Environment.CreateAsync(
                        null,
                        dataFolder
                    );

                await browser.EnsureCoreWebView2Async(environment);

                browser.CoreWebView2.NewWindowRequested += (_, e) =>
                {
                    e.Handled = true;
                    browser.CoreWebView2.Navigate(e.Uri);
                };

                browser.CoreWebView2.DownloadStarting += (_, e) =>
                {
                    string downloads = Path.Combine(
                        Environment.GetFolderPath(
                            Environment.SpecialFolder.UserProfile),
                        "Downloads");

                    Directory.CreateDirectory(downloads);

                    string fileName = Path.GetFileName(e.ResultFilePath);
                    e.ResultFilePath = Path.Combine(downloads, fileName);
                };

                Navigate("https://www.google.com");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "AstraX could not start.\n\n" +
                    ex.Message,
                    "AstraX Startup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AddressBar_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Navigate(addressBar.Text);
                e.SuppressKeyPress = true;
            }
        }

        private void Navigate(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return;

            string url = text.Trim();

            if (!url.StartsWith("http://") &&
                !url.StartsWith("https://"))
            {
                if (url.Contains("."))
                    url = "https://" + url;
                else
                    url = "https://www.google.com/search?q=" +
                          Uri.EscapeDataString(url);
            }

            browser.CoreWebView2.Navigate(url);
            addressBar.Text = url;
        }
    }
}
