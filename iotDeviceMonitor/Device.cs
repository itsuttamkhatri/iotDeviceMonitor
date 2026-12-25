using System;
using System.Collections.Generic;
using System.Text;

namespace IotDeviceMonitor;

//Device status
public enum DeviceStatus
{
    Online,
    Offline,
    Maintenance
}

// This is base class for every kind of device.
public abstract class Device
{
    public string DeviceId { get; }
    public string Name { get; internal set; }
    public string IpAddress { get; internal set; }
    public DeviceStatus Status { get; private set; } = DeviceStatus.Offline;

    protected Device(string deviceId, string name, string ipAddress)
    {
        if (string.IsNullOrWhiteSpace(deviceId))
            throw new ArgumentException("Device ID is required.", nameof(deviceId));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Device name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP address is required.", nameof(ipAddress));

        DeviceId = deviceId.Trim();
        Name = name.Trim();
        IpAddress = ipAddress.Trim();
    }

    public void UpdateStatus(DeviceStatus status) => Status = status;

    public abstract string GetDeviceType();

    public override string ToString() =>
        $"{DeviceId} | {GetDeviceType()} | {Name} | {IpAddress} | {Status}";
}

// This is used to decide which subclass should create.
public static class DeviceFactory
{
    public static Device Create(string type, string id, string name, string ip) =>
        type?.Trim().ToLowerInvariant() switch
        {
            "router" => new Router(id, name, ip),
            "cctvcamera" => new CctvCamera(id, name, ip),
            "smartsensor" => new SmartSensor(id, name, ip),
            "printer" => new Printer(id, name, ip),
            _ => throw new ArgumentException($"Unknown device type: {type}", nameof(type))
        };
}
