namespace AddisEats.Api.MiniProject.Capston.Services.FileStorage;

public interface IFileStorage
{
    // file save lemadreg time ywesdal so we use Task it's refere future opration ወደፊት ሚሰራ ስራ አለ ማለት ነው 
    // ስለዚ Task ተብሎ represents an operation that may finish in the future.
    // stream ደግሞ እያንዳንዱ bit እንዲያልፍ ያደርገዋል ልክ እንደ ቧንቧ ጎማ ሁሉም ውሀ አንድ በአንድ በጎማው በኩል ያልፋል
    // cancilation ደግሞ upload እየተደረገ  user መጥቶ ቢያቋርጠው፤ እኛም ካላቋረጥነው upload አይቋረጥም ስለዚ unessasary work ነው ሚሆነው
    Task<string> SaveAsync(Stream content, string storedName, CancellationToken ct);

    // A Stream gives us a way to read or write those bytes progressively. 
    // ለምሳሌ የሆነ መፅሀፍ ለማንበብ page by page እየገለፅን ወይም ለመፃፍ page by page ልክ እንደዛ ይሄም Stream ይጠቀማል፤
    // የፋይሉን ስም እና ካንስል ማድረጊያ ሲኛል ይቀበል እና ስንጠራው ይከፍትልናል ግን ሁሉንም ባንድ ላይ ሳይሆን bit by bit ምክንያቱም 
    // Stream ነው የተጠቀምነው return ሚያደርገው
    Task<Stream?> OpenAsync(string storedName, CancellationToken ct);

    // ይሄም ተመሳሳይ ነው ስም እና ካንስሌሽን ተጠቅሞ የተሰጠውን ፋይል መደለት መቻል አለበት ግን እንዴት እንደሚደልት or impliment ምንም አይጨነቅም እና አያገባውም ብቻ 
    // ስም እና ካንስሌሽን ቶክን ሲላክ ግዴታ መደለት አለበት like contract implimentation
    Task DeleteAsync(string storedName, CancellationToken ct);

}