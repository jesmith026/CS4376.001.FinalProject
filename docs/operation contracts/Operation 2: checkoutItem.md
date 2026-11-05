## Operation 2: checkoutItem

### Operation
- checkoutItem(memberID, copyID, librarianID)
- memberID: String
- copyID: String
- librarianID: String


### Cross References
- Use Cases: Member, PhysicalCopy, Librarian
- Member places Reservation



### Preconditions
- **Member** with **id = memberID** exists and **status** is equal to **active**
- **LibraryTitle** with **id = titleID** exists




### Postconditions
- A new **Reservation** instance named **"r"** was created
- **r.reservationID** was initialized
- **r.reservationDateTime** was set to the current date and time
- **r.reservationStatus** was set to **Pending**
- **r.queuePosition** is assigned based on the existing reserevations for this title
- Association was formed between **Member** and **"r"** based on **"places"**
- Association was formed between **LibraryTitle** and **"r"** based on **"for"**
