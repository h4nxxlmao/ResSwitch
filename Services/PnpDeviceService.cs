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
                    Name = ReadDeviceTextProperty(deviceSet, ref info, NativeSetupApi.SpdrpFriendlyName)
                        ?? ReadDeviceTextProperty(deviceSet, ref info, NativeSetupApi.SpdrpDeviceDesc)
                        ?? "Monitor",
                    Location = ReadDeviceTextProperty(deviceSet, ref info, NativeSetupApi.SpdrpLocationInformation) ?? string.Empty,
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
            await RunElevatedPnpUtilAsync(pnpUtilAction, instanceId);
        }
        catch
        {
            await RunElevatedPowerShellAsync(powershellCommand, instanceId);
        }
    }

    private static async Task RunElevatedPowerShellAsync(string commandName, string instanceId)
    {
        var script = """
            try {
                $ErrorActionPreference = 'Stop'
                __COMMAND__ -InstanceId '__INSTANCE_ID__' -Confirm:$false
                exit 0
            } catch {
                Write-Error $_
                exit 1
            }
            """
            .Replace("__COMMAND__", commandName, StringComparison.Ordinal)
            .Replace("__INSTANCE_ID__", EscapePowerShellSingleQuotedValue(instanceId), StringComparison.Ordinal);
        var encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(script));

        await RunElevatedProcessAsync(new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = $"-NoProfile -ExecutionPolicy Bypass -EncodedCommand {encoded}",
            UseShellExecute = true,
            Verb = "runas",
            WindowStyle = ProcessWindowStyle.Normal
        });
    }

    private static async Task RunElevatedPnpUtilAsync(string action, string instanceId)
    {
        await RunElevatedProcessAsync(new ProcessStartInfo
        {
            FileName = "pnputil.exe",
            Arguments = $"{action} \"{EscapeCommandLineQuotedValue(instanceId)}\"",
            UseShellExecute = true,
            Verb = "runas",
            WindowStyle = ProcessWindowStyle.Normal
        });
    }

    private static async Task RunElevatedProcessAsync(ProcessStartInfo startInfo)
    {
        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException($"Could not start {startInfo.FileName}.");

        await process.WaitForExitAsync();
        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"{startInfo.FileName} exited with code {process.ExitCode}.");
        }
    }

    private static string EscapePowerShellSingleQuotedValue(string value)
    {
        return value.Replace("'", "''");
    }

    private static string EscapeCommandLineQuotedValue(string value)
    {
        return value.Replace("\"", "\\\"", StringComparison.Ordinal);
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

    private static string? ReadDeviceTextProperty(IntPtr deviceSet, ref NativeSetupApi.SpDevInfoData info, int property)
    {
        var buffer = new byte[1024];
        var ok = NativeSetupApi.SetupDiGetDeviceRegistryProperty(
            deviceSet,
            ref info,
            property,
            out var propertyType,
            buffer,
            buffer.Length,
            out var requiredSize);

        if (!ok)
        {
            return null;
        }

        var byteCount = requiredSize > 0 && requiredSize <= buffer.Length
            ? requiredSize
            : buffer.Length;
        if (byteCount <= 0)
        {
            return null;
        }

        if (byteCount % 2 != 0)
        {
            byteCount--;
        }

        var value = Encoding.Unicode.GetString(buffer, 0, byteCount);
        var decoded = propertyType == NativeSetupApi.RegMultiSz
            ? string.Join(", ", value.Split('\0', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            : value.Split('\0', 2)[0];

        return CleanDeviceText(decoded);
    }

    private static string? CleanDeviceText(string value)
    {
        var cleaned = new string(value
            .Select(ch => char.IsControl(ch) ? ' ' : ch)
            .ToArray())
            .Trim();

        var resourceSeparator = cleaned.LastIndexOf(';');
        if (resourceSeparator >= 0 && resourceSeparator < cleaned.Length - 1)
        {
            cleaned = cleaned[(resourceSeparator + 1)..].Trim();
        }

        return string.IsNullOrWhiteSpace(cleaned) ? null : cleaned;
    }
}
