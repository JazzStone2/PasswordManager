using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using CyberVault.Models;
using CyberVault.Services;
using System.Windows.Threading;
namespace CyberVault.Views
{

    public partial class VaultWindow : Window
    {
        
        private List<PasswordEntry> entries;
        private void StartLoadingAnimation()
        {
            LoadingBar.Value = 0;

            LoadingStatus.Text =
                "INITIALIZING SECURITY MODULE";

            DispatcherTimer timer = new();

            timer.Interval =
                TimeSpan.FromMilliseconds(40);

            timer.Tick += (s, e) =>
            {
                LoadingBar.Value += 1;

                if (LoadingBar.Value > 25)
                {
                    LoadingStatus.Text =
                        "VERIFYING ENCRYPTION KEYS";
                }

                if (LoadingBar.Value > 50)
                {
                    LoadingStatus.Text =
                        "DECRYPTING VAULT";
                }

                if (LoadingBar.Value > 75)
                {
                    LoadingStatus.Text =
                        "LOADING CREDENTIAL DATABASE";
                }

                if (LoadingBar.Value >= 100)
                {
                    timer.Stop();

                    LoadingPanel.Visibility =
                        Visibility.Collapsed;

                    Log("Vault Decrypted");
                }
            };

            timer.Start();
        }
        public VaultWindow()
        {
            InitializeComponent();
            StartLoadingAnimation();

            entries = VaultService.LoadEntries();

            VaultGrid.ItemsSource = entries;

            UpdateStats();

            Log("Vault Loaded");
        }

        private void UpdateStats()
        {
            if (EntryCountText != null)
            {
                EntryCountText.Text =
                    entries.Count.ToString();
            }
        }


        private void Log(string message)
        {
            if (ActivityLog != null)
            {
                ActivityLog.Items.Insert(
                    0,
                    $"{DateTime.Now:T}  {message}");
            }
        }
        private void ShowButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (VaultGrid.SelectedItem is PasswordEntry entry)
            {
                MessageBox.Show(
                    entry.Password,
                    "Stored Password");
            }
        }


        private void AddButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            PasswordEntry entry =
                new PasswordEntry
                {
                    Website = WebsiteBox.Text,
                    Username = UsernameBox.Text,
                    Password = PasswordBox.Text
                };

            entries.Add(entry);

            VaultGrid.ItemsSource = null;
            VaultGrid.ItemsSource = entries;

            VaultService.SaveEntries(entries);

            WebsiteBox.Clear();
            UsernameBox.Clear();
            PasswordBox.Clear();

            UpdateStats();

            Log("Password Added");
        }

        private void DeleteButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (VaultGrid.SelectedItem is PasswordEntry entry)
            {
                entries.Remove(entry);

                VaultGrid.ItemsSource = null;
                VaultGrid.ItemsSource = entries;

                VaultService.SaveEntries(entries);

                UpdateStats();

                Log("Password Deleted");
            }
        }

        private void EditButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (VaultGrid.SelectedItem is PasswordEntry entry)
            {
                entry.Website =
                    WebsiteBox.Text;

                entry.Username =
                    UsernameBox.Text;

                entry.Password =
                    PasswordBox.Text;

                VaultGrid.Items.Refresh();

                VaultService.SaveEntries(entries);

                Log("Password Updated");
            }
        }

        private void GenerateButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            PasswordBox.Text =
                GeneratePassword();

            Log("Password Generated");
        }

        private string GeneratePassword()
        {
            const string chars =
                "ABCDEFGHIJKLMNOPQRSTUVWXYZ" +
                "abcdefghijklmnopqrstuvwxyz" +
                "0123456789" +
                "!@#$%^&*";

            byte[] data = new byte[20];

            RandomNumberGenerator.Fill(data);

            StringBuilder sb = new();

            foreach (byte b in data)
            {
                sb.Append(chars[b % chars.Length]);
            }

            return sb.ToString();
        }

        private void SearchBox_TextChanged(
            object sender,
            System.Windows.Controls.TextChangedEventArgs e)
        {
            string search =
                SearchBox.Text.ToLower();

            if (string.IsNullOrWhiteSpace(search))
            {
                VaultGrid.ItemsSource = entries;
                return;
            }

            VaultGrid.ItemsSource =
                entries.Where(x =>
                    x.Website.ToLower().Contains(search)
                    ||
                    x.Username.ToLower().Contains(search))
                .ToList();
        }

        private void VaultGrid_SelectionChanged(
            object sender,
            System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (VaultGrid.SelectedItem is PasswordEntry entry)
            {
                WebsiteBox.Text =
                    entry.Website;

                UsernameBox.Text =
                    entry.Username;

                PasswordBox.Text =
                    entry.Password;
            }
        }
    }
}