## Operation 2: checkoutItem

### Operation
- checkoutItem(memberID, copyID, librarianID)
- memberID: String
- copyID: String
- librarianID: String


### Cross References
- Use Cases: Member, Loan, Librarian
- An item is checked out



### Preconditions
- **Member** with **id = memberID** exists and **status** is equal to **active**
- **PhysicalCopy** with **id = copyID** exists and **availabilityStatus** is equal to **Available**
- **Librarian** with **id = librarianID** exists




### Postconditions
- A new **Loan** instance named **"l"** was created
- **l.id** was initialized
- **l.checkoutDate** was set to the current date
- **l.dueDate** was set based on library policy and the type of item that was checked out
- **l.dailyFineRate** was set to the policy rate
- **l.status** is equal to **active**
- **PhysicalCopy.availabilityStatus** is equal to **Checked Out**
- Association was formed between **Member** and **"l"** based on **"accepts"**
- Association was formed between **Librarian** and **"l"** based on **"checks out"**
- Association was formed between **PhysicalCopy** and **"l"** based on **"loan history"**
