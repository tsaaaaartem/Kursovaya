using System.IO;
using System.Text.Json;

namespace Kursovaya;

public class RecordManager
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _filePath;
    private readonly List<AttemptRecord> _attempts;

    public IReadOnlyList<AttemptRecord> Attempts => _attempts;

    public AttemptRecord? BestAttempt =>
        _attempts.Count == 0
            ? null
            : _attempts.OrderByDescending(a => a.Score)
                       .ThenByDescending(a => a.Height)
                       .First();

    public RecordManager(string filePath)
    {
        _filePath = filePath;
        _attempts = Load();
    }

    public AttemptRecord? AddAttempt(int score, double height)
    {
        if (score <= 0 || height <= 0)
        {
            return null;
        }

        var record = new AttemptRecord(score, height, DateTime.Now);
        _attempts.Add(record);
        Save();
        return record;
    }

    public IReadOnlyList<AttemptRecord> GetTopRecords(int count = 10)
    {
        return _attempts
            .OrderByDescending(a => a.Score)
            .ThenByDescending(a => a.Height)
            .ThenByDescending(a => a.Date)
            .Take(count)
            .ToList();
    }

    public IReadOnlyList<AttemptRecord> GetDisplayMarkers(double minHeightGap = 35.0)
    {
        var sorted = _attempts
            .Where(a => a.Score > 0 && a.Height > 0)
            .OrderByDescending(a => a.Height)
            .ToList();

        var result = new List<AttemptRecord>();
        double lastIncludedHeight = double.MaxValue;

        for (int i = 0; i < sorted.Count; i++)
        {
            AttemptRecord attempt = sorted[i];
            if (lastIncludedHeight - attempt.Height >= minHeightGap)
            {
                result.Add(attempt);
                lastIncludedHeight = attempt.Height;
            }
        }

        return result;
    }

    private List<AttemptRecord> Load()
    {
        if (string.IsNullOrWhiteSpace(_filePath) || !File.Exists(_filePath))
        {
            return new List<AttemptRecord>();
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<AttemptRecord>>(json, JsonOptions)
                   ?? new List<AttemptRecord>();
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return new List<AttemptRecord>();
        }
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(_filePath))
        {
            return;
        }

        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(_attempts, JsonOptions);
        File.WriteAllText(_filePath, json);
    }
}