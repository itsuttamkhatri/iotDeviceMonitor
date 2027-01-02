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

    public bool UpdateDevice(string id, string name, string ip)
    {
        Device? device = SearchById(id);
        if (device is null || string.IsNullOrWhiteSpace(name) || !IsValidIp(ip.Trim()))
        {
            logger.Log($"Update rejected for ID '{id}'.");
            return false;
        }

        (string oldName, string oldIp) = (device.Name, device.IpAddress);
        device.Name = name.Trim();
        device.IpAddress = ip.Trim();

        try
        {
            SaveDevices();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            device.Name = oldName;
            device.IpAddress = oldIp;
            logger.Log($"Save failed while updating {device.DeviceId}: {ex.Message}");
            return false;
        }

        logger.Log($"Device {device.DeviceId} updated.");
        return true;
    }

    public bool UpdateStatus(string id, DeviceStatus status)
    {
        Device? device = SearchById(id);
        if (device is null)
        {
            logger.Log($"Status change rejected: ID '{id}' not found.");
            return false;
        }

        DeviceStatus oldStatus = device.Status;
        device.UpdateStatus(status);

        try
        {
            SaveDevices();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            device.UpdateStatus(oldStatus);
            logger.Log($"Save failed while changing status of {device.DeviceId}: {ex.Message}");
            return false;
        }

        logger.Log($"Device {device.DeviceId} status changed to {status}.");
        return true;
    }
}