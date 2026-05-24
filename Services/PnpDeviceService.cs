using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using ResSwitch.Interop;
using ResSwitch.Models;

namespace ResSwitch.Services;

public sealed class PnpDeviceService
{
    public IReadOnlyList<PnpDeviceInfo> GetMonitorDevices()
    {
        var classGuid = NativeSetupApi.MonitorClassGuid;
        var deviceSet = NativeSetupApi.SetupDiGetClassDevs(ref classGuid, null, IntPtr.Zero, NativeSetupApi.DigcfProfile);
        if (deviceSet == new IntPtr(NativeSetupApi.InvalidHandleValue))
        {
            return [];
        }

        try
        {
            var devices = new List<PnpDeviceInfo>();
            for (uint index = 0; ; index++)
            {
                var info = NativeSetupApi.SpDevInfoData.Create();
                if (!NativeSetupApi.SetupDiEnumDeviceInfo(deviceSet, index, ref info))
                {
                    break;
                }

                var instanceId = GetDeviceInstanceId(info.DevInst);
                if (string.IsNullOrWhiteSpace(instanceId))
                {
                    continue;
                }

                var problemCode = GetProblemCode(info.DevInst);
                devices.Add(new PnpDeviceInfo
                {
                    InstanceId = instanceId,
                    Name = ReadDeviceProperty(deviceSet, ref info, NativeSetupApi.SpdrpFriendlyName)
                        ?? ReadDeviceProperty(deviceSet, ref info, NativeSetupApi.SpdrpDeviceDesc)
                        ?? "Monitor",
                    Location = ReadDeviceProperty(deviceSet, ref info, NativeSetupApi.SpdrpLocationInformation) ?? string.Empty,
                    IsEnabled = problemCode != NativeSetupApi.CmProbDisabled
                });
            }

            return devices;
        }
        finally
        {
            NativeSetupApi.SetupDiDestroyDeviceInfoList(deviceSet);
        }
    }

    public Task EnableMonitorAsync(string instanceId)
    {
        return RunDeviceCommandAsync("Enable-PnpDevice", "/enable-device", instanceId);
    }

    public Task DisableMonitorAsync(string instanceId)
    {
        return RunDeviceCommandAsync("Disable-PnpDevice", "/disable-device", instanceId);
    }

    private static async Task RunDeviceCommandAsync(string powershellCommand, string pnpUtilAction, string instanceId)
    {
        if (string.IsNullOrWhiteSpace(instanceId))
        {
            throw new InvalidOperationException("No monitor device instance ID was found.");
        }

        try
        {
            await RunElevatedPowerShellAsync(powershellCommand, instanceId);
        }
        catch
        {
            await RunElevatedPnpUtilAsync(pnpUtilAction, instanceId);
        }
    }

    private static async Task RunElevatedPowerShellAsync(string commandName, string instanceId)
    {
        var script = $"{commandName} -InstanceId '{EscapePowerShellSingleQuotedValue(instanceId)}' -Confirm:$false";
        var encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(script));

        using var process = Process.Start(new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = $"-NoProfile -ExecutionPolicy Bypass -EncodedCommand {encoded}",
            UseShellExecute = true,
            Verb = "runas",
            WindowStyle = ProcessWindowStyle.Normal
        });

        if (process is not null)
        {
            await process.WaitForExitAsync();
        }
    }

    private static async Task RunElevatedPnpUtilAsync(string action, string instanceId)
    {
        using var process = Process.Start(new ProcessStartInfo
        {
            FileName = "pnputil.exe",
            Arguments = $"{action} \"{instanceId}\"",
            UseShellExecute = true,
            Verb = "runas",
            WindowStyle = ProcessWindowStyle.Normal
        });

        if (process is not null)
        {
            await process.WaitForExitAsync();
        }
    }

    private static string EscapePowerShellSingleQuotedValue(string value)
    {
        return value.Replace("'", "''");
    }

    private static string GetDeviceInstanceId(uint devInst)
    {
        var buffer = new char[512];
        var result = NativeSetupApi.CM_Get_Device_ID(devInst, buffer, buffer.Length, 0);
        return result == 0 ? new string(buffer).TrimEnd('\0') : string.Empty;
    }

    private static uint GetProblemCode(uint devInst)
    {
        var result = NativeSetupApi.CM_Get_DevNode_Status(out _, out var problemNumber, devInst, 0);
        return result == 0 ? problemNumber : 0;
    }

    private static string? ReadDeviceProperty(IntPtr deviceSet, ref NativeSetupApi.SpDevInfoData info, int property)
    {
        var buffer = new byte[1024];
        var ok = NativeSetupApi.SetupDiGetDeviceRegistryProperty(
            deviceSet,
            ref info,
            property,
            out _,
            buffer,
            buffer.Length,
            out _);

        if (!ok)
        {
            return null;
        }

        return Encoding.Unicode.GetString(buffer).TrimEnd('\0');
    }
}
