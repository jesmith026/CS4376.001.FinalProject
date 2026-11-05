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
     - A new **Charge** instance named **"c"** has been created
     - Second nested list item



- Association was formed between **Librarian** and **"l"** based on **"processes return"**
