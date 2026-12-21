using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace Burnout3.PlaylistStudio.Core;

public sealed partial class PlaylistService
{
    // The Takedawn 0.3.1 scanner caches names, then opens the path anew at each
    // decoder start. A fixed set of names spans even the longest allowed playlist.
    internal const int RadioSlots=500;
    private const string Station="Playlist Studio";
    private string Sets => SafeFiles.Within(DataDirectory,Path.Combine(DataDirectory,"RadioSets"));
    internal string RadioPath => Path.Combine(Sets,Station);
    private static string Slot(int i)=>$"{i+1:000}.mp3";
    private string RadioTarget(Album album)=>SafeFiles.Within(DataDirectory,Path.Combine(Sets,
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(album)))));
    private const string RadioReceipt=".studio-radio.json";
    private Album? ReadSet(string folder)
    {
        if(!Directory.Exists(folder))return null;
        var receipt=SafeFiles.Within(DataDirectory,Path.Combine(folder,RadioReceipt));
        if(!File.Exists(receipt)||new FileInfo(receipt).Length>4_000_000)return null;
        var album=JsonSerializer.Deserialize<Album>(File.ReadAllBytes(receipt));
        return album is { Songs.Length:>0 and <=RadioSlots } && folder==RadioTarget(album) ? album:null;
    }
    private Album? Tuned()
    {
        if(!Directory.Exists(Sets))return null;
        var target=new DirectoryInfo(RadioPath).LinkTarget;
        if(target==null || Path.GetDirectoryName(target)!=Sets || !Regex.IsMatch(Path.GetFileName(target),"^[0-9A-F]{64}$"))return null;
        return ReadSet(target);
    }
    private bool RadioConfigured(string? config)
    {
        if(config==null||!File.Exists(config))return false;
        var audio=Regex.Match(File.ReadAllText(config),@"(?ms)^\s*\[audio\]\s*(?:#[^\r\n]*)?[\r\n]+(?<body>.*?)(?=^\s*\[|\z)").Groups["body"].Value;
        string Value(string key)=>Regex.Match(audio,"(?m)^\\s*"+key+"\\s*=\\s*\"([^\"]*)\"").Groups[1].Value;
        return Value("custom_music_dir").Replace('/','\\').Equals(RadioPath,StringComparison.OrdinalIgnoreCase)
            && Value("custom_music_soundtrack")==Station && Regex.IsMatch(audio,@"(?m)^\s*custom_music_at_start\s*=\s*true\s*$");
    }
    public Guid? CurrentRadioPlaylist(string? config)=>RadioConfigured(config)?Tuned()?.Id:null;
    private void AddRadioTracks(Dictionary<string,TrackNotification> map)
    {
        var album=Tuned();
        if(album==null)return;
        string dir=RadioTarget(album);
        for(int i=0;i<RadioSlots;i++)
        {
            var s=album.Songs[i%album.Songs.Length];
            var path=Path.Combine(dir,Slot(i));
            map[path]=new(s.Title,s.Artist,path,0,DateTime.UtcNow);
        }
    }
    private bool VerifyRadio(Album album,CancellationToken ct)
    {
        var dir=RadioTarget(album);
        if(Directory.EnumerateDirectories(dir).Any() || Directory.EnumerateFiles(dir).Count()!=RadioSlots+1)return false;
        var ids=new Dictionary<Guid,ulong>();
        for(int i=0;i<RadioSlots;i++)
        {
            ct.ThrowIfCancellationRequested();
            var s=album.Songs[i%album.Songs.Length];
            var path=SafeFiles.Within(DataDirectory,Path.Combine(dir,Slot(i)));
            if(!File.Exists(path))return false;
            var fileId=RadioLink.Identity(path);
            if(ids.TryGetValue(s.Id,out var prior)){if(prior!=fileId)return false;}
            else
            {
                if(SafeFiles.Hash(path)!=s.Hash)return false;
                ids.Add(s.Id,fileId);
            }
        }
        return true;
    }
    public Task<string> SwitchRadioAsync(Guid id,string config,bool duringGame,CancellationToken token=default)
        =>Task.Run(()=>SwitchRadio(id,config,duringGame,token),token);
    private string SwitchRadio(Guid id,string config,bool duringGame,CancellationToken ct)
    {
        Worker.Wait(ct);
        try
        {
            using var lease=new FileStream(Path.Combine(DataDirectory,".worker.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
            var album=State(d=>ReadyAlbum(Find(d,id)))??throw new InvalidOperationException("Prepare todas as faixas antes de trocar a playlist.");
            if(!OperatingSystem.IsWindows() || !new DriveInfo(Path.GetPathRoot(DataDirectory)!).DriveFormat.Equals("NTFS",StringComparison.OrdinalIgnoreCase))
                throw new IOException("A troca direta requer a biblioteca em um disco NTFS local.");
            Directory.CreateDirectory(Sets);
            var old=Tuned();
            if(duringGame && (!RadioConfigured(config)||old==null))
                throw new InvalidOperationException("A rádio não foi carregada nesta sessão. Inicie pelo atalho Takedawn + Playlist Studio com uma playlist pronta.");
            var target=RadioTarget(album);
            if(!Directory.Exists(target))
            {
                var stage=SafeFiles.Within(DataDirectory,Path.Combine(Sets,"build-"+Guid.NewGuid().ToString("N")));
                Directory.CreateDirectory(stage);
                int made=0;
                try
                {
                    for(;made<RadioSlots;made++)
                    {
                        ct.ThrowIfCancellationRequested();
                        var song=album.Songs[made%album.Songs.Length];
                        var source=AudioPath(id,song.Id);
                        if(made<album.Songs.Length && SafeFiles.Hash(source)!=song.Hash)
                            throw new IOException("MP3 modificado. A seleção anterior foi mantida.");
                        if(!LinkAudio(Path.Combine(stage,Slot(made)),source,IntPtr.Zero))
                            throw new IOException("Não foi possível vincular o áudio à rádio.",new System.ComponentModel.Win32Exception(System.Runtime.InteropServices.Marshal.GetLastWin32Error()));
                    }
                    SafeFiles.Write(Path.Combine(stage,RadioReceipt),JsonSerializer.SerializeToUtf8Bytes(album),false);
                    Directory.Move(stage,target);
                }
                finally
                {
                    if(Directory.Exists(stage))
                    {
                        for(int i=0;i<made;i++)File.Delete(Path.Combine(stage,Slot(i)));
                        File.Delete(Path.Combine(stage,RadioReceipt));
                        Directory.Delete(stage);
                    }
                }
            }
            else if(ReadSet(target)==null||!VerifyRadio(album,ct))throw new IOException("Pasta da rádio alterada. Arquivos preservados.");
            ct.ThrowIfCancellationRequested();
            State(d=>
            {
                if(ReadyAlbum(Find(d,id))?.Folder!=album.Folder)throw new IOException("Playlist alterada durante a preparação.");
                if(GameRunning()!=duringGame || (duringGame&&!RadioConfigured(config)))throw new IOException("A sessão mudou durante a troca. Selecione novamente.");
                var prior=old==null?null:RadioTarget(old);
                RadioLink.Point(RadioPath,target,prior);
                if(!duringGame && !RadioConfigured(config))
                {
                    try{ConfigureTakedawn(config,RadioPath,new Version(0,3,1),Station,true);}
                    catch{if(prior!=null)RadioLink.Point(RadioPath,prior,target);throw;}
                }
                return true;
            });
            if(!duringGame)PruneRadio();
            return album.Name;
        }
        finally{Worker.Release();}
    }
    private void PruneRadio()
    {
        if(!Directory.Exists(Sets)||GameRunning())return;
        var current=new DirectoryInfo(RadioPath).LinkTarget;
        foreach(var path in Directory.EnumerateDirectories(Sets))
        {
            if(path==current || !Regex.IsMatch(Path.GetFileName(path),"^[0-9A-F]{64}$"))continue;
            try
            {
                var album=ReadSet(path);
                if(album==null || !VerifyRadio(album,CancellationToken.None))continue;
                State(d=>
                {
                    if(GameRunning()||LiveSources(d).Any(p=>p.StartsWith(path+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)))return false;
                    for(int i=0;i<RadioSlots;i++)File.Delete(Path.Combine(path,Slot(i)));
                    File.Delete(Path.Combine(path,RadioReceipt));Directory.Delete(path);
                    return true;
                });
            }
            catch(Exception e)when(e is IOException or UnauthorizedAccessException or JsonException){ /* Leave unverified or busy exports alone. */ }
        }
    }
}
