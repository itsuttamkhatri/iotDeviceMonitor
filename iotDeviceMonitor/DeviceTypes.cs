using System;
using System.Collections.Generic;
using System.Text;

namespace IotDeviceMonitor;

public class Router : Device
{
    public Router(string deviceId, string name, string ipAddress)
        : base(deviceId, name, ipAddress) { }

    public override string GetDeviceType() => "Router";
}

public class CctvCamera : Device
{
    public CctvCamera(string deviceId, string name, string ipAddress)
        : base(deviceId, name, ipAddress) { }

    public override string GetDeviceType() => "CctvCamera";
}

public class SmartSensor : Device
{
    public SmartSensor(string deviceId, string name, string ipAddress)
        : base(deviceId, name, ipAddress) { }

    public override string GetDeviceType() => "SmartSensor";
}

public class Printer : Device
{
    public Printer(string deviceId, string name, string ipAddress)
        : base(deviceId, name, ipAddress) { }

    public override string GetDeviceType() => "Printer";
}