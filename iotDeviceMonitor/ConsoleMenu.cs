using System;
using System.Collections.Generic;
using System.Text;

namespace IotDeviceMonitor;

public class ConsoleMenu
{

    public void Run()
    {

        try
        {
            Console.WriteLine();
            Console.WriteLine("=== IoT Device Monitor ===");
            Console.WriteLine("1. Add device");
            Console.WriteLine("2. View devices");
            Console.WriteLine("3. Update device details");
            Console.WriteLine("4. Change device status");
            Console.WriteLine("5. Search devices");
            Console.WriteLine("6. Sort devices");
            Console.WriteLine("7. Health report");
            Console.WriteLine("0. Exit");
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("Input stream closed.");
        }
    }
}