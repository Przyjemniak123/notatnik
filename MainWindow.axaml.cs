using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public sealed class Note
{
    public Guid Id { get; set; } = Guid.NewGuid();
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
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public MainWindow()
    {
        InitializeComponent();

        var appDataDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Notatnik");
        Directory.CreateDirectory(appDataDirectory);
        _notesFilePath = Path.Combine(appDataDirectory, "notes.json");

        NotesList.ItemsSource = _notes;
        LoadNotes();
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

            var json = File.ReadAllText(_notesFilePath);
            var notes = JsonSerializer.Deserialize<List<Note>>(json, _jsonOptions);
            if (notes is null)
            {
                return;
            }

            _notes.Clear();
            foreach (var note in notes)
            {
                _notes.Insert(0, note);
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
            await using var stream = File.Create(_notesFilePath);
            await JsonSerializer.SerializeAsync(
                stream,
                new List<Note>(_notes),
                _jsonOptions);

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