using System.Runtime.InteropServices;

namespace ResSwitch.Interop;

internal static class NativeSetupApi
{
    public static readonly Guid MonitorClassGuid = new("4d36e96e-e325-11ce-bfc1-08002be10318");

    public const int DigcfProfile = 0x00000008;
    public const int InvalidHandleValue = -1;

    public const int SpdrpDeviceDesc = 0x00000000;
    public const int SpdrpHardwareId = 0x00000001;
    public const int SpdrpFriendlyName = 0x0000000C;
    public const int SpdrpLocationInformation = 0x0000000D;

    public const uint RegMultiSz = 0x00000007;

    public const int CmProbDisabled = 0x00000016;

    [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern IntPtr SetupDiGetClassDevs(
        ref Guid classGuid,
        string? enumerator,
        IntPtr hwndParent,
        int flags);

    [DllImport("setupapi.dll", SetLastError = true)]
    public static extern bool SetupDiEnumDeviceInfo(
        IntPtr deviceInfoSet,
        uint memberIndex,
        ref SpDevInfoData deviceInfoData);

    [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern bool SetupDiGetDeviceRegistryProperty(
        IntPtr deviceInfoSet,
        ref SpDevInfoData deviceInfoData,
        int property,
        out uint propertyRegDataType,
        byte[] propertyBuffer,
        int propertyBufferSize,
        out int requiredSize);

    [DllImport("setupapi.dll", SetLastError = true)]
    public static extern bool SetupDiDestroyDeviceInfoList(IntPtr deviceInfoSet);

    [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
    public static extern int CM_Get_Device_ID(
        uint dnDevInst,
        char[] buffer,
        int bufferLen,
        int flags);

    [DllImport("cfgmgr32.dll")]
    public static extern int CM_Get_DevNode_Status(
        out uint status,
        out uint problemNumber,
        uint devInst,
        int flags);

    [StructLayout(LayoutKind.Sequential)]
    public struct SpDevInfoData
    {
        public int cbSize;
        public Guid ClassGuid;
        public uint DevInst;
        public IntPtr Reserved;

        public static SpDevInfoData Create()
        {
            return new SpDevInfoData
            {
                cbSize = Marshal.SizeOf<SpDevInfoData>()
            };
        }
    }
}
