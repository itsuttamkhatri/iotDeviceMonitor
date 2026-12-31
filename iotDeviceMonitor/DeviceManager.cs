using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Globalization;
namespace IotDeviceMonitor;

public enum AddResult
{
    Added,
    InvalidIp,
    DuplicateId,
    SaveFailed
}

public class DeviceManager
{
    private List<Device> devices = new();
    private readonly IDeviceRepository repository;
    private readonly ILogger logger;

    public DeviceManager(IDeviceRepository repository, ILogger logger)
    {
        this.repository = repository;
        this.logger = logger;
    }

    public void LoadDevices()
    {
        try
        {
            devices = repository.Load();
            logger.Log($"Loaded {devices.Count} device(s).");
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
        {
            logger.Log($"Load failed: {ex.Message}");
            throw;
        }
    }

    public AddResult AddDevice(string id, string name, string ip, string type)
    {
        id = id.Trim();
        ip = ip.Trim();

        if (!IsValidIp(ip))
        {
            logger.Log($"Add rejected: invalid IP address '{ip}'.");
            return AddResult.InvalidIp;
        }

        if (SearchById(id) is not null)
        {
            logger.Log($"Add rejected: duplicate ID '{id}'.");
            return AddResult.DuplicateId;
        }

        Device device = DeviceFactory.Create(type, id, name, ip);
        devices.Add(device);

        try
        {
            SaveDevices();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            devices.Remove(device);
            logger.Log($"Save failed while adding {id}: {ex.Message}");
            return AddResult.SaveFailed;
        }

        logger.Log($"Device {device.DeviceId} added.");
        return AddResult.Added;
    }

    public IReadOnlyList<Device> GetAllDevices() => devices.AsReadOnly();

    // Linear search: the list is not kept in ID order.
    public Device? SearchById(string id)
    {
        foreach (Device device in devices)
        {
            if (device.DeviceId.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase))
                return device;
        }
        return null;
    }

    private void SaveDevices() => repository.Save(devices);

    // IPv4 only, written as four numbers from 0 to 255.
    internal static bool IsValidIp(string ip)
    {
        string[] parts = ip.Split('.');
        return parts.Length == 4 && parts.All(part =>
            byte.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out byte number)
            && part == number.ToString(CultureInfo.InvariantCulture));
    }
}