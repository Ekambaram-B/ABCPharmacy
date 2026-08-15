using System.Text.Json;
using ABCPharmacy.Models;

namespace ABCPharmacy.Data;

public sealed class JsonPharmacyStore
{
    private readonly string _path;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly JsonSerializerOptions _json;

    public JsonPharmacyStore(IWebHostEnvironment env, JsonSerializerOptions json)
    {
        _json = json;
        var dir = Path.Combine(env.ContentRootPath, "Data");
        Directory.CreateDirectory(dir);
        _path = Path.Combine(dir, "pharmacy.json");
        if (!File.Exists(_path))
            File.WriteAllText(_path, """{"medicines":[],"sales":[]}""");
    }

    public async Task<PharmacyState> ReadAsync(CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            return await LoadUnlockedAsync(ct);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<T> UpdateAsync<T>(Func<PharmacyState, T> mutate, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            var state = await LoadUnlockedAsync(ct);
            var result = mutate(state);
            await SaveUnlockedAsync(state, ct);
            return result;
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<PharmacyState> LoadUnlockedAsync(CancellationToken ct)
    {
        await using var stream = File.Open(_path, FileMode.Open, FileAccess.Read, FileShare.Read);
        return await JsonSerializer.DeserializeAsync<PharmacyState>(stream, _json, ct) ?? new PharmacyState();
    }

    private async Task SaveUnlockedAsync(PharmacyState state, CancellationToken ct)
    {
        var temp = _path + ".tmp";
        await using (var stream = File.Create(temp))
        {
            await JsonSerializer.SerializeAsync(stream, state, _json, ct);
        }

        File.Move(temp, _path, overwrite: true);
    }
}
