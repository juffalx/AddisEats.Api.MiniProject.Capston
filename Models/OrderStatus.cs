namespace AddisEats.Api.MiniProject.Capston.Models;

public enum OrderStatus
{
    // ሊኖሩት ሚችሉት ነገሮች እነዚ ናቸው ፤ ኦርደር ሲደረገ መጀመሪያ  Placed ይሆናል ከዛ status ሲቀየር አብሮ ይቀየራል
     Placed,
    Accepted,
    Preparing,
    OutForDelivery,
    Delivered,
    Cancelled
}