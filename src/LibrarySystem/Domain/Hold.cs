using LibrarySystem.Enumerations;

namespace LibrarySystem.Domain;

/// <summary>DCD: Hold {expirationDate, status}. Links a Reservation to the copy set aside for it.</summary>
public class Hold
{
    public Hold(Reservation reservation, PhysicalCopy copy, DateTime expirationDate)
    {
        Reservation = reservation;
        Copy = copy;
        ExpirationDate = expirationDate.Date;
        Status = HoldStatus.Active;
        copy.RecordHold(this);
    }

    public Reservation Reservation { get; }
    public PhysicalCopy Copy { get; }
    public DateTime ExpirationDate { get; }
    public HoldStatus Status { get; private set; }

    public bool IsExpired(DateTime asOfDate) => asOfDate.Date > ExpirationDate;

    public void Fulfill() => Status = HoldStatus.Fulfilled;

    public void Expire() => Status = HoldStatus.Expired;
}
