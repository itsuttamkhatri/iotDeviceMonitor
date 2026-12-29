using System;
using System.Collections.Generic;
using System.Text;

using System.Text.Json;
using System.Text.Json.Serialization;

namespace IotDeviceMonitor;

public interface IDeviceRepository
{
    List<Device> Load();
    void Save(IReadOnlyList<Device> devices);
}

public class JsonDeviceRepository : IDeviceRepository
{
    private readonly string filePath;

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    // Plain data shape stored in the file. The abstract Device class cannot be
    private record DeviceRecord(string Type, string Id, string Name, string IpAddress, DeviceStatus Status);

    public JsonDeviceRepository(string filePath) => this.filePath = filePath;

    public List<Device> Load()
    {
        // First run: there is no file yet, so start with an empty list.
        if (!File.Exists(filePath))
            return new List<Device>();

        try
        {
            var records = JsonSerializer.Deserialize<List<DeviceRecord>>(File.ReadAllText(filePath), Options)
                          ?? throw new JsonException("The file does not contain a device list.");

            var devices = new List<Device>();
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var record in records)
            {
                if (record is null)
                    throw new JsonException("The file contains an empty record.");

                Device device = ToDevice(record);

                if (!ids.Add(device.DeviceId))
                    throw new JsonException($"Duplicate device ID: {device.DeviceId}");
                if (!DeviceManager.IsValidIp(device.IpAddress))
                    throw new JsonException($"Invalid IP address for device {device.DeviceId}.");

                devices.Add(device);
            }

            return devices;
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException)
        {
            // Keep a copy of the bad file before anything can overwrite it.
            string backup = $"{filePath}.{DateTime.Now:yyyyMMddHHmmss}.bak";
            File.Copy(filePath, backup, overwrite: true);
            throw new InvalidDataException($"The data file is damaged. A copy was saved as {backup}.", ex);
        }
    }

    public void Save(IReadOnlyList<Device> devices)
    {
        var records = devices.Select(d =>
            new DeviceRecord(d.GetDeviceType(), d.DeviceId, d.Name, d.IpAddress, d.Status));
        string json = JsonSerializer.Serialize(records, Options);

        // its write to a temporary file first so a failed save cannot ruin the old data.
        string tempPath = filePath + ".tmp";
        File.WriteAllText(tempPath, json);
        File.Move(tempPath, filePath, overwrite: true);
    }

    private static Device ToDevice(DeviceRecord r)
    {
        Device device = DeviceFactory.Create(r.Type, r.Id, r.Name, r.IpAddress);
        device.UpdateStatus(r.Status);
        return device;
    }
}
