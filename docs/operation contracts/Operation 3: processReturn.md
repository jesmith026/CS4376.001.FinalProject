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
- **l.status** is equal to **active**
- **PhysicalCopy.availabilityStatus** is equal to **Checked Out**
- Association was formed between **Member** and **"l"** based on **"accepts"**
- Association was formed between **Librarian** and **"l"** based on **"checks out"**
- Association was formed between **PhysicalCopy** and **"l"** based on **"loan history"**
