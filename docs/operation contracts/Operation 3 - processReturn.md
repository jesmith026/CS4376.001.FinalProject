## Operation 3: processReturn

### Operation
- processReturn(copyID, librarianID, currentCondition)
- copyID: String
- librarianID: String
- currentCondition: String


### Cross References
- Use Cases: Loan and Librarian
- An item is returned



### Preconditions
- **PhysicalCopy** with **id = copyID** exists and is associated to **Loan** that is active
- **Librarian** with **id = librarianID** exists




### Postconditions
- The **Loan** instance named **"l"** that was active and was associated with the copy is retrieved 
- **l.returnDate** was set to the current date
- **l.status** is updated to equal to **completed**
- **PhysicalCopy.condition** is equal to **currentCondition**


- **If** the return date is past the due date:
     - A new **Charge** instance named **"c"** was created with **type = 'Late Fine'** and a calculated **amount**
     - Association was formed between **"l"** and **"c"**
 
- **If** a **Reservation** exists for **LibraryTitle**:
     - A new **Hold** instance named **"h"** was created
     - **PhysicalCopy.availabilityStatus** was updated to equal to **'OnHold'**
     - Association was formed between **PhysicalCopy** and **"h"** based on **"put on"**
     - Association was formed between the next **Reservation** and **"h"** based on **"necessitates"**

- **Else**:
     - **PhysicalCopy.availabilityStatus** was updated to equal to **'Available'**


- Association was formed between **Librarian** and **"l"** based on **"processes return"**
