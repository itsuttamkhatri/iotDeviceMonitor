using System;
using IotDeviceMonitor;

var repository = new JsonDeviceRepository("devices.json");
var manager = new DeviceManager(repository, FileLogger.Instance);

FileLogger.Instance.Log("Application started.");
new ConsoleMenu(manager).Run();
FileLogger.Instance.Log("Application closed.");