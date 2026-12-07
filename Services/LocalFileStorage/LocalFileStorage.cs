namespace AddisEats.Api.MiniProject.Capston.Services.FileStorage;

public class LocalFileStorage : IFileStorage
{
    private readonly string _rootPath;

    public LocalFileStorage(IWebHostEnvironment environment)
    {
        _rootPath = Path.GetFullPath(Path.Combine(environment.ContentRootPath, "..", "upload"));
        //d/IBT/Asp.NET/MiniProject/upload ያደርገዋል ምክንያቱም environment ኦብጀክት api run ሚያደርግበትን ኢንቫይሮመንት path ይመልስልናል ከዛ ላይ ደግሞ 
        // የተጠቀምነው .ContentRootPath  ስለዚ absolute root path ይመልስልናል ልክ ከዛ ቡሃላ  ".." ስንጨምርበት አንድ ወደዋላ ይመለሳል ከዛ ቡሃላ
        //  upload folder ይሰጠዋል ስለዚ C:/Desktop/Project/APIServie/ root ፎልደሩ ወደ   C:/Desktop/Project/upload አድርጎ _rootPath ላይ ያስቀምጠዋል በ string መልኩ

        Directory.CreateDirectory(_rootPath);
        // ከዛ ፎልደሩ ከሌለ መጥቶ create ያደርገዋል
    }
    public async Task<string> SaveAsync(Stream content, string storedName, CancellationToken ct)
    {
       var filePath = GetSafePath(storedName);
        // rootpah እና የተሰጠንን ስም አንድ ላይ ያጣምረውል 
        // "C:/Desktop/Project/upload/" + "test.jpg" => C:/Desktop/Project/upload/test.jpg

        // FileStream ሚባለው class 6 ነገሮችን ይቀበላል 
        // 1 file ያለበት ቦታ 
        // 2 ሞዱ  CreateNew ፍይሉ ከሌለ create ያደርግልናል reuse overwirte
        // 3 save ነው ወይስ Read ነው ሚያደርገው ወይም
        // 4 ሼር ነው ወይስ 
        // 5 በየምን ያክል ነው bufferSize ሚደረገው 1mb or 1kb or what 
        // 6 useAsync ይሁን ወይ አዎ ምክንያቱም ኔቶውርክ ላይ ይቆያል async ነው

        await using var fileStream = new FileStream(
            filePath,
        FileMode.CreateNew,
        FileAccess.Write,
        FileShare.None,
        bufferSize: 81920,
        useAsync: true
        );


        // ከዛ  በ parameter የተቀበለውን stream CopyToAsync አንድ በአንድ ቀስ እያለ save ያደርገዋል
        await content.CopyToAsync(fileStream, ct);


        // ከዛ return ስሙን used for storage. እንመልሳለን 
        return storedName;
    }

    //! ----------------- የ OpenAsync implimentation እንስራ  ----------

    public Task<Stream?> OpenAsync(
    string storedName,
    CancellationToken ct)
    {
        var filePath = GetSafePath(storedName);

        if (!File.Exists(filePath))
        {
            return Task.FromResult<Stream?>(null);

        }
        // ከላይ ክሬት እንዳደረግነው አሁን ፐርሚሽኑን ከ  write ወደ Read እና ደግሞ share Read ነው ምናደርገው ምክንያቱም 1 ፋይል 
        // በተመሳሳይ ሰዓት ብዙ opration እንዲጠቀም ያደርግልናል
        Stream stream = new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 81920,
            useAsync: true
        );

        return Task.FromResult<Stream?>(stream);

    }

    //! ----------------- የ DeleteAsync implimentation እንስራ  ----------

    public Task DeleteAsync(
    string storedName,
    CancellationToken ct)
    {
        var filePath = GetSafePath(storedName);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        return Task.CompletedTask;
    }

    //! ----------------- የ GetSafePath implimentation እንስራ  ----------
    // ምክንያቱም ክላይንቱ "../../test.jpg" ብሎ ሊልክልን ይችላል ይሄ ማለት ቡሃላ ላይ Path.Combine ስንጠቀም 
    // እንደ path sስለሚቆጥረው  vurnubility  ይፈጥራል

    private string GetSafePath(string storedName)
{
    var filePath = Path.GetFullPath(
        Path.Combine(_rootPath, storedName));

    var rootWithSeparator = _rootPath.EndsWith(
        Path.DirectorySeparatorChar)
        ? _rootPath
        : _rootPath + Path.DirectorySeparatorChar;

    if (!filePath.StartsWith(
        rootWithSeparator,
        StringComparison.OrdinalIgnoreCase))
    {
        throw new UnauthorizedAccessException(
            "Invalid file path.");
    }

    return filePath;
}

}