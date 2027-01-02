using System;
using System.Collections.Generic;
using System.Text;

namespace IotDeviceMonitor;

public class ConsoleMenu
{
    private readonly DeviceManager manager;

    public ConsoleMenu(DeviceManager manager) => this.manager = manager;

    public void Run()
    {
        try
        {
            manager.LoadDevices();
        }
        catch (InvalidDataException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Cannot read the data file: {ex.Message}");
            return;
        }

        while (true)
        {
            Console.WriteLine("\n=== IoT Device Monitor ===");
            Console.WriteLine("1. Add device");
            Console.WriteLine("2. View devices");
            Console.WriteLine("3. Update device details");
            Console.WriteLine("4. Change device status");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": AddDevice(); break;
                case "2": Show(manager.GetAllDevices()); break;
                case "3": UpdateDevice(); break;
                case "4": ChangeStatus(); break;
                case "0":
                case null: return;
                default: Console.WriteLine("Invalid option."); break;
            }
        }
    }

    private void AddDevice()
    {
        Console.Write("Device ID: ");
        string id = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Name: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        Console.Write("IP address: ");
        string ip = Console.ReadLine()?.Trim() ?? "";

        if (id == "" || name == "" || ip == "")
        {
            Console.WriteLine("All fields are required.");
            return;
        }

        string[] types = { "Router", "CctvCamera", "SmartSensor", "Printer" };
        Console.WriteLine("Type: 1. Router  2. CCTV camera  3. Smart sensor  4. Printer");
        Console.Write("Choose a type: ");

        int choice;
        try
        {
            choice = Convert.ToInt32(Console.ReadLine());
        }
        catch (Exception ex) when (ex is FormatException or OverflowException)
        {
            Console.WriteLine("Please enter a number.");
            return;
        }

        if (choice < 1 || choice > 4)
        {
            Console.WriteLine("Invalid type. Device not added.");
            return;
        }

        Console.WriteLine(manager.AddDevice(id, name, ip, types[choice - 1]) switch
        {
            AddResult.Added => "Device added.",
            AddResult.InvalidIp => "That IP address is not valid.",
            AddResult.DuplicateId => "A device with that ID already exists.",
            _ => "The device could not be saved."
        });
    }

    private void UpdateDevice()
    {
        Console.Write("Device ID: ");
        string id = Console.ReadLine()?.Trim() ?? "";

        Console.Write("New name: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        Console.Write("New IP address: ");
        string ip = Console.ReadLine()?.Trim() ?? "";

        if (id == "" || name == "" || ip == "")
        {
            Console.WriteLine("All fields are required.");
            return;
        }

        Console.WriteLine(manager.UpdateDevice(id, name, ip)
            ? "Device updated."
            : "Update failed. Check the ID and IP address.");
    }

    private void ChangeStatus()
    {
        Console.Write("Device ID: ");
        string id = Console.ReadLine()?.Trim() ?? "";

        Console.WriteLine("Status: 1. Online  2. Offline  3. Maintenance");
        Console.Write("Choose a status: ");

        DeviceStatus? status = Console.ReadLine()?.Trim() switch
        {
            "1" => DeviceStatus.Online,
            "2" => DeviceStatus.Offline,
            "3" => DeviceStatus.Maintenance,
            _ => null
        };

        if (status is null)
        {
            Console.WriteLine("Invalid status.");
            return;
        }

        Console.WriteLine(manager.UpdateStatus(id, status.Value)
            ? "Status changed."
            : "Status change failed. Check the ID.");
    }
    private static void Show(IReadOnlyList<Device> devices)
    {
        if (devices.Count == 0)
            Console.WriteLine("No devices found.");

        foreach (Device device in devices)
            Console.WriteLine(device);
    }
}