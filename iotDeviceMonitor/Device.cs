using System;
using System.Collections.Generic;
using System.Text;

namespace IotDeviceMonitor;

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