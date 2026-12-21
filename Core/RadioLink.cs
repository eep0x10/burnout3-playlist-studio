using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace Burnout3.PlaylistStudio.Core;

// Retarget only a Studio-owned NTFS junction. Existing decoders keep their open
// file, while the next open of the same numbered path follows the new target.
internal static class RadioLink
{
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    private static extern SafeFileHandle CreateFileW(string name,uint access,uint share,IntPtr sa,
        uint disposition,uint flags,IntPtr template);
    [DllImport("kernel32.dll",SetLastError=true)]
    private static extern bool DeviceIoControl(SafeFileHandle handle,uint code,byte[] data,
        int size,IntPtr output,int outputLength,out uint returned,IntPtr asyncContext);

    [StructLayout(LayoutKind.Explicit,Size=52)]
    private struct FileInfoNative
    {
        [FieldOffset(44)] public uint IndexHigh;
        [FieldOffset(48)] public uint IndexLow;
    }
    [DllImport("kernel32.dll",SetLastError=true)]
    private static extern bool GetFileInformationByHandle(SafeFileHandle file,out FileInfoNative info);
    internal static ulong Identity(string path)
    {
        using var file=File.OpenHandle(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
        if(!GetFileInformationByHandle(file,out var info))throw new IOException("Identidade de arquivo indisponível.");
        return ((ulong)info.IndexHigh<<32)|info.IndexLow;
    }
    internal static void Point(string link,string destination,string? expected)
    {
        if(!OperatingSystem.IsWindows() || !Path.IsPathFullyQualified(destination) ||
           destination.StartsWith(@"\\") || !Directory.Exists(destination))
            throw new IOException("A troca direta exige uma pasta local do Windows.");
        var old=new DirectoryInfo(link).LinkTarget;
        if(!string.Equals(old,expected,StringComparison.OrdinalIgnoreCase))
            throw new IOException("O destino da rádio mudou externamente.");
        if(old==null)
        {
            if(Directory.Exists(link) && Directory.EnumerateFileSystemEntries(link).Any())
                throw new IOException("Pasta da rádio já ocupada.");
            Directory.CreateDirectory(link);
        }
        if(old==destination)return;
        byte[] nt=Encoding.Unicode.GetBytes(@"\??\"+destination);
        byte[] display=Encoding.Unicode.GetBytes(destination);
        byte[] buffer=new byte[20+nt.Length+display.Length];
        if(buffer.Length>16384)throw new PathTooLongException();
        BitConverter.TryWriteBytes(buffer.AsSpan(),0xA0000003u);
        BitConverter.TryWriteBytes(buffer.AsSpan(4),(ushort)(buffer.Length-8));
        BitConverter.TryWriteBytes(buffer.AsSpan(10),(ushort)nt.Length);
        BitConverter.TryWriteBytes(buffer.AsSpan(12),(ushort)(nt.Length+2));
        BitConverter.TryWriteBytes(buffer.AsSpan(14),(ushort)display.Length);
        nt.CopyTo(buffer,16);
        display.CopyTo(buffer,18+nt.Length);
        using var handle=CreateFileW(link,0x40000000,7,IntPtr.Zero,3,0x02200000,IntPtr.Zero);
        if(handle.IsInvalid || !DeviceIoControl(handle,0x900A4,buffer,buffer.Length,IntPtr.Zero,0,out _,IntPtr.Zero))
            throw new IOException("O Windows recusou a troca da rádio. Verifique o suporte a junções NTFS.",new Win32Exception(Marshal.GetLastWin32Error()));
    }
}
