using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public sealed class Note
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

    public string Preview =>
        string.IsNullOrWhiteSpace(Content)
            ? "Brak treści"
            : Content.Replace('\r', ' ').Replace('\n', ' ');

    public string CreatedAtText => CreatedAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm");
}

public partial class MainWindow : Window
{
    private readonly ObservableCollection<Note> _notes = new();
    private readonly string _notesFilePath;
    private static readonly Regex EntryHeaderRegex = new(
        @"^## (?<date>\d{4}-\d{2}-\d{2} \d{2}:\d{2}) — (?<title>.*)$",
        RegexOptions.Compiled);

    public MainWindow()
    {
        InitializeComponent();

        _notesFilePath = Path.Combine(FindProjectDirectory(), "notatki.md");

        NotesList.ItemsSource = _notes;
        LoadNotes();
    }

    private static string FindProjectDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "notatnik.csproj")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        return Directory.GetCurrentDirectory();
    }

    private void LoadNotes()
    {
        try
        {
            if (!File.Exists(_notesFilePath))
            {
                StatusText.Text = "Brak zapisanych notatek";
                return;
            }

            _notes.Clear();
            foreach (var note in ParseNotes(File.ReadAllText(_notesFilePath, Encoding.UTF8)))
            {
                _notes.Add(note);
            }

            StatusText.Text = $"Zapisano {_notes.Count} notatek";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Nie udało się wczytać notatek: {ex.Message}";
        }
    }

    private async void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        var title = TitleTextBox.Text?.Trim() ?? string.Empty;
        var content = ContentTextBox.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(title))
        {
            StatusText.Text = "Wpisz tytuł notatki";
            TitleTextBox.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            StatusText.Text = "Wpisz treść notatki";
            ContentTextBox.Focus();
            return;
        }

        var note = new Note
        {
            Title = title,
            Content = content,
            CreatedAt = DateTimeOffset.Now
        };

        _notes.Insert(0, note);

        try
        {
            var existingText = File.Exists(_notesFilePath)
                ? File.ReadAllText(_notesFilePath, Encoding.UTF8).TrimEnd()
                : string.Empty;
            var newEntry = FormatNote(note);
            var fileText = string.IsNullOrEmpty(existingText)
                ? newEntry
                : newEntry + Environment.NewLine + Environment.NewLine + existingText;

            await File.WriteAllTextAsync(
                _notesFilePath,
                fileText,
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

            TitleTextBox.Clear();
            ContentTextBox.Clear();
            NotesList.SelectedItem = null;
            StatusText.Text = "Notatka została zapisana";
            TitleTextBox.Focus();
        }
        catch (Exception ex)
        {
            _notes.Remove(note);
            StatusText.Text = $"Nie udało się zapisać notatki: {ex.Message}";
        }
    }

    private static string FormatNote(Note note)
    {
        var timestamp = note.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
        return $"## {timestamp} — {note.Title}{Environment.NewLine}{note.Content}";
    }

    private static IEnumerable<Note> ParseNotes(string markdown)
    {
        var lines = Regex.Split(markdown.Replace("\r\n", "\n").Replace('\r', '\n'), "\n");
        for (var i = 0; i < lines.Length;)
        {
            var headerMatch = EntryHeaderRegex.Match(lines[i]);
            if (!headerMatch.Success)
            {
                i++;
                continue;
            }

            var contentLines = new List<string>();
            i++;
            while (i < lines.Length)
            {
                if (EntryHeaderRegex.IsMatch(lines[i]))
                {
                    break;
                }

                contentLines.Add(lines[i]);
                i++;
            }

            if (DateTimeOffset.TryParseExact(
                    headerMatch.Groups["date"].Value,
                    "yyyy-MM-dd HH:mm",
                    null,
                    System.Globalization.DateTimeStyles.AssumeLocal,
                    out var createdAt))
            {
                var content = string.Join("\n", contentLines)
                    .TrimEnd();
                yield return new Note
                {
                    Title = headerMatch.Groups["title"].Value,
                    Content = content,
                    CreatedAt = createdAt
                };
            }
        }
    }

    private void NotesList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (NotesList.SelectedItem is not Note note)
        {
            return;
        }

        TitleTextBox.Text = note.Title;
        ContentTextBox.Text = note.Content;
        StatusText.Text = $"Wybrano notatkę z {note.CreatedAtText}";
    }
}