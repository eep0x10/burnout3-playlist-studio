using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Burnout3.PlaylistStudio.Core;

public sealed partial class PlaylistService
{
    // One immutable folder per revision. The decoder may still be reading a previous revision.
    private sealed record Song(Guid Id, string Hash, string Title, string Artist);
    private sealed record Album(Guid Id, string Name, Song[] Songs)
    {
        internal string Folder
        {
            get
            {
                var name = Regex.Replace(Name.Normalize(NormalizationForm.FormD), @"\p{Mn}", "");
                name = Regex.Replace(name, @"[^a-zA-Z0-9 _-]", "").Trim();
                if (name.Length == 0) name = "Playlist";
                var revision = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(this)));
                return name[..Math.Min(20,name.Length)] + "_" + revision[..10];
            }
        }
        internal string FileName(int index) => $"{index+1:000}_{Songs[index].Id:N}.mp3";
    }
    private string GameRoot => SafeFiles.Within(DataDirectory,Path.Combine(DataDirectory,"Trax"));
    private const string Receipt = ".trax.json";
    [DllImport("kernel32.dll", CharSet=CharSet.Unicode, EntryPoint="CreateHardLinkW", ExactSpelling=true)]
    private static extern bool LinkAudio(string name,string source,IntPtr reserved);

    private Album? ReadyAlbum(Playlist p)
    {
        if(p.Tracks.Count == 0 || p.Tracks.Any(t=>t.Status!=TrackStatus.Downloaded || t.MetadataDirty))return null;
        var songs = new List<Song>();
        foreach(var t in p.Tracks)
        {
            string path=AudioPath(p.Id,t.Id);
            if(!File.Exists(path))return null;
            if(!t.ManagedHashes.TryGetValue(Path.GetFileName(path),out var hash))hash=SafeFiles.Hash(path);
            songs.Add(new(t.Id,hash,t.Title,t.Artist));
        }
        return new(p.Id,p.Name,songs.ToArray());
    }
    public string GetGameFolderName(Guid playlistId)
    {
        var album=State(d=>ReadyAlbum(Find(d,playlistId)));
        return album!=null && File.Exists(Path.Combine(GameRoot,album.Folder,Receipt)) ? album.Folder : "";
    }
    private IEnumerable<(string Path,Album Info)> Published()
    {
        if(!Directory.Exists(GameRoot))yield break;
        foreach(var dir in Directory.EnumerateDirectories(GameRoot))
        {
            var receipt=SafeFiles.Within(DataDirectory,Path.Combine(dir,Receipt));
            if(!File.Exists(receipt))continue;
            Album? album;
            try
            {
                if(new FileInfo(receipt).Length>4_000_000)continue;
                album=JsonSerializer.Deserialize<Album>(File.ReadAllBytes(receipt));
            }
            catch(Exception ex) when(ex is IOException or JsonException or UnauthorizedAccessException){continue;}
            if(album is { Name:not null, Songs.Length:>0 and <=500 } &&
                album.Songs.All(s=>s is { Hash.Length:64, Title:not null, Artist:not null }) &&
                album.Folder==Path.GetFileName(dir))yield return(dir,album);
        }
    }
    private void AddGameTracks(Dictionary<string,TrackNotification> map)
    {
        foreach(var (dir,album) in Published())
            for(int i=0;i<album.Songs.Length;i++)
            {
                var song=album.Songs[i];
                string path=Path.Combine(dir,album.FileName(i));
                map[path]=new(song.Title,song.Artist,path,0,DateTime.UtcNow);
            }
    }
    public Task<string> PublishGameLibraryAsync(CancellationToken cancellationToken=default) =>
        Task.Run(()=>PublishGameLibrary(cancellationToken),cancellationToken);

    private string PublishGameLibrary(CancellationToken ct)
    {
        Worker.Wait(ct);
        try
        {
            using var lease=new FileStream(Path.Combine(DataDirectory,".worker.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
            var albums=State(d=>d.Playlists.Select(ReadyAlbum).OfType<Album>().ToArray());
            if(albums.Sum(a=>a.Songs.Length+2)>20000)throw new IOException("A biblioteca ultrapassa o limite de leitura do Takedawn.");
            var root=GameRoot;
            Directory.CreateDirectory(root);
            var before=Published().ToArray();
            // While running, old revisions remain visible until the decoder releases them.
            var folders=Directory.GetDirectories(root);
            if(folders.Length!=before.Length || Directory.EnumerateFiles(root).Any())
                throw new IOException("Há uma pasta sem recibo válido ou arquivo desconhecido em "+root+". Mova o item para fora de Trax e tente novamente.");
            if(GameRunning())
            {
                var extra=before.Where(x=>!albums.Any(a=>a.Folder==x.Info.Folder)).ToArray();
                if(albums.Length+extra.Length>100 || albums.Sum(a=>a.Songs.Length+2)+extra.Sum(x=>x.Info.Songs.Length+2)>20000)
                    throw new IOException("Limite de faixas ou playlists em uso. Reabra pelo atalho para liberar versões antigas.");
            }
            foreach(var album in albums)
            {
                ct.ThrowIfCancellationRequested();
                string dest=SafeFiles.Within(DataDirectory,Path.Combine(root,album.Folder));
                if(Directory.Exists(dest))
                {
                    if(!before.Any(x=>x.Path==dest) || Directory.EnumerateDirectories(dest).Any() ||
                        Directory.EnumerateFiles(dest).Count()!=album.Songs.Length+1)
                        throw new IOException("Pasta Trax alterada externamente. Arquivos preservados: "+dest);
                    for(int i=0;i<album.Songs.Length;i++)
                    {
                        var path=SafeFiles.Within(DataDirectory,Path.Combine(dest,album.FileName(i)));
                        ct.ThrowIfCancellationRequested();
                        if(!File.Exists(path) || SafeFiles.Hash(path)!=album.Songs[i].Hash)
                            throw new IOException("Faixa Trax ausente ou alterada: "+path);
                    }
                    continue;
                }
                string stage=SafeFiles.Within(DataDirectory,Path.Combine(DataDirectory,"staging","trax-"+Guid.NewGuid().ToString("N")));
                Directory.CreateDirectory(stage);
                try
                {
                    for(int i=0;i<album.Songs.Length;i++)
                    {
                        ct.ThrowIfCancellationRequested();
                        var song=album.Songs[i];
                        string audio=AudioPath(album.Id,song.Id), target=Path.Combine(stage,album.FileName(i));
                        if(!OperatingSystem.IsWindows() || !LinkAudio(target,audio,IntPtr.Zero))File.Copy(audio,target);
                        if(SafeFiles.Hash(target)!=song.Hash)throw new IOException("MP3 divergente do catálogo: "+song.Title);
                    }
                    SafeFiles.Write(Path.Combine(stage,Receipt),JsonSerializer.SerializeToUtf8Bytes(album),false);
                    ct.ThrowIfCancellationRequested();
                    Directory.Move(stage,dest);
                }
                finally
                {
                    if(Directory.Exists(stage))
                    {
                        for(int i=0;i<album.Songs.Length;i++)File.Delete(Path.Combine(stage,album.FileName(i)));
                        File.Delete(Path.Combine(stage,Receipt));
                        Directory.Delete(stage);
                    }
                }
            }
            return root;
        }
        finally{Worker.Release();}
    }
    // A native TRAX selection takes precedence on next boot, only within our own export.
    public Guid? SelectedGamePlaylist(string? config)
    {
        var library=GetLibrary();
        var fallback=library.Playlists.FirstOrDefault(p=>p.Id==library.ActivePlaylistId && p.Tracks.Count>0)?.Id;
        if(config==null || !File.Exists(config))return fallback;
        if(CurrentRadioPlaylist(config) is Guid live && library.Playlists.Any(p=>p.Id==live && p.Tracks.Count>0))return live;
        var text=File.ReadAllText(config);
        string Read(string key)=>Regex.Match(text,"(?m)^\\s*"+key+"\\s*=\\s*\"([^\"]*)\"").Groups[1].Value.Replace('/','\\');
        string root=Read("custom_music_dir");
        var chosen=Published().FirstOrDefault(x=>x.Path.Equals(root,StringComparison.OrdinalIgnoreCase)
            || (GameRoot.Equals(root,StringComparison.OrdinalIgnoreCase) && x.Info.Folder==Read("custom_music_soundtrack")));
        if(chosen.Info!=null && State(d=>d.Playlists.Any(p=>p.Id==chosen.Info.Id && p.Tracks.Count>0)))return chosen.Info.Id;
        return fallback;
    }
    public bool VerifyGameSelection(string config)
    {
        if(RadioConfigured(config))return Tuned() is Album a && VerifyRadio(a,CancellationToken.None);
        var active=State(d=>d.Active);
        if(active==null || SelectedGamePlaylist(config)!=active.PlaylistId)return false;
        var text=File.ReadAllText(config);
        if(!text.Contains(GameRoot.Replace('\\','/'),StringComparison.OrdinalIgnoreCase))return ActiveFilesReady(active);
        var folder=GetGameFolderName(active.PlaylistId);
        var entry=Published().FirstOrDefault(x=>x.Info.Folder==folder);
        if(entry.Info==null || Directory.EnumerateDirectories(entry.Path).Any() ||
           Directory.EnumerateFiles(entry.Path).Count()!=entry.Info.Songs.Length+1)return false;
        return entry.Info.Songs.Select((song,i)=>SafeFiles.Hash(SafeFiles.Within(DataDirectory,
            Path.Combine(entry.Path,entry.Info.FileName(i))))==song.Hash).All(v=>v);
    }
    public async Task<string> PrepareGameLibraryAsync(Guid id,string? config,Version version,CancellationToken ct=default)
    {
        EnsureTakedawnClosed();
        string root=await PublishGameLibraryAsync(ct).ConfigureAwait(false);
        string folder=GetGameFolderName(id);
        if(folder.Length==0)throw new IOException("A playlist ainda não está pronta. A configuração anterior foi mantida.");
        ct.ThrowIfCancellationRequested();
        await Worker.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            using var lease=new FileStream(Path.Combine(DataDirectory,".worker.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
            if(GetGameFolderName(id)!=folder)throw new IOException("Playlist mudou durante a preparação. Tente novamente.");
            ConfigureTakedawn(config,root,version,folder,true);
            PruneGameLibrary();
            return root;
        }
        finally{Worker.Release();}
    }
    // Caller holds Worker and .worker.lock. Never remove a file from a live decoder.
    private void PruneGameLibrary(bool removedOnly=false)
    {
        if(GameRunning() || !Directory.Exists(GameRoot))return;
        var keep=State(d=>d.Playlists.Select(ReadyAlbum).OfType<Album>().Select(a=>a.Folder).ToHashSet());
        var members=State(d=>d.Playlists.ToDictionary(p=>p.Id,p=>p.Tracks.Select(t=>t.Id).ToHashSet()));
        var sources=State(LiveSources);
        foreach(var (dir,album) in Published().Where(x=>!keep.Contains(x.Info.Folder)).ToArray())
        {
            if(GameRunning())break;
            if(removedOnly && members.TryGetValue(album.Id,out var ids) && album.Songs.All(s=>ids.Contains(s.Id)))continue;
            var files=Enumerable.Range(0,album.Songs.Length).Select(i=>SafeFiles.Within(DataDirectory,Path.Combine(dir,album.FileName(i)))).ToArray();
            if(files.Any(sources.Contains)||Directory.EnumerateDirectories(dir).Any()||Directory.EnumerateFiles(dir).Count()!=files.Length+1 ||
                !files.Select((f,i)=>File.Exists(f)&&SafeFiles.Hash(f)==album.Songs[i].Hash).All(v=>v))continue;
            State(d=>
            {
                if(files.Any(LiveSources(d).Contains))return false;
                for(int i=0;i<files.Length;i++)VerifiedFileDeletion.Delete(files[i],album.Songs[i].Hash,GameRunning);
                if(Directory.EnumerateFiles(dir).Count()==1){File.Delete(Path.Combine(dir,Receipt));Directory.Delete(dir);}
                return true;
            });
        }
    }
}
