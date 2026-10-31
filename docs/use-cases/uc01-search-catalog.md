# Use Case 1: Search Catalog
## Use-Case Information
**Scope:** Library Management System
**Level:** User Goal
**Primary Actor:** Member
**Supporting Actor:** Librarian
### Stakeholders and Interests
- **Member:** Wants to locate library resources, browse available titles, and determine whether a desired resource is available for borrowing or reservation.
- **Librarian:** Wants to locate library resources and review catalog information while assisting members or performing library operations.
- **Library:** Wants users to have accurate, current catalog information while preventing unauthorized access or modification of library records.
### Preconditions
- The user is authenticated.
- The user has permission to access the library catalog.
### Success Guarantee
- The system presents library titles matching the user's search criteria.
- The user can view catalog information and current availability for selected titles.
- Search criteria are preserved while the user navigates between results and title details.
- No catalog, circulation, loan, or reservation records are modified.
### Minimal Guarantee
- Search failures do not modify system records.
- The system preserves the user's search criteria when a search operation fails.
- The system provides an appropriate message when a search cannot be completed.
## Main Success Scenario
1. The user initiates a catalog browsing session.
2. The system retrieves and presents the active library catalog, ordered alphabetically by title.
3. The user specifies a search term and any desired resource type or availability filters.
4. The system searches title, creator, and identifier information for matches to the search term.
5. The system applies the selected filters to the matching titles.
6. The system determines the total and generally available physical copy counts for each matching title.
7. The system presents the matching library titles in alphabetical order, including each title's name, creator, resource type, total copy count, and available copy count.
8. The user selects a title to examine.
9. The system presents the selected title's details, including its title, creator, resource type, identifier, total copy count, available copy count, and reservation availability.
10. The user returns to the search results.
11. The system restores the previous search term, filters, and results page, refreshing availability information when necessary.
12. The user repeats Steps 3 through 11 as needed to perform additional searches or examine other titles.
13. The user ends the catalog browsing session.
## Extensions
### 2a. Catalog Is Empty
1. The system determines that no active library titles exist.
2. The system informs the user that the catalog is empty.
3. The system continues to provide search functionality.
4. The user may modify the search criteria or end the session.
### 3a. User Browses Without a Search Term
1. The user leaves the search term empty.
2. The system treats the request as a catalog browsing operation.
3. The system retrieves all active library titles that satisfy any selected filters.
4. The use case continues at Step 6.
### 3b. User Changes Search Criteria
1. The user modifies the search term, resource type filter, or availability filter.
2. The system performs a new search using the updated criteria.
3. The system displays the updated matching results.
4. The use case continues at Step 8.
### 4a. Search Produces No Matching Titles
1. The system determines that no active library titles satisfy the search criteria.
2. The system informs the user that no matching titles were found.
3. The system preserves the entered search term and selected filters.
4. The user may modify the criteria and perform another search.
5. The use case resumes at Step 3 or ends if the user leaves the catalog.
### 7a. Search Results Span Multiple Pages
1. The system divides the matching titles into multiple results pages.
2. The system presents the first page of results.
3. The user requests another results page.
4. The system presents the requested page while preserving the search term and filters.
5. The user may continue navigating between results pages.
6. The use case continues at Step 8.
### 8a. User Does Not Select a Title
1. The user continues browsing the search results without selecting an individual title.
2. The user may change the search criteria or navigate between results pages.
3. The use case resumes at Step 3 or ends if the user leaves the catalog.
### 9a. Selected Title Is No Longer Available in the Catalog
1. The system determines that the selected title has been removed or retired since the search results were generated.
2. The system informs the user that the title is no longer available in the active catalog.
3. The system returns the user to the search results.
4. The system refreshes the results to exclude the removed title.
5. The use case resumes at Step 7.
### 9b. Title Availability Changes
1. The system determines that the physical copy availability of the selected title has changed.
2. The system retrieves the current circulation information.
3. The system presents the updated total and available copy counts.
4. The system updates the title's reservation availability accordingly.
5. The use case continues at Step 10.
### 11a. User Selects Another Title
1. The user selects another title from the existing results.
2. The system retrieves and presents the selected title's current information.
3. The use case resumes at Step 9.
### 2b. Catalog Search or Retrieval Fails
1. The system cannot complete a catalog search or information retrieval operation.
2. The system displays a message explaining that the requested operation could not be completed.
3. The system preserves the user's search term and selected filters.
4. No catalog, loan, reservation, or circulation records are modified.
5. The user may retry the operation or end the catalog session.
## Special Requirements
### Search Functionality
- The catalog provides a single general search field.
- The search examines title, creator, and identifier fields simultaneously.
- Searches support partial text matching.
- Searches are case-insensitive.
- Users may apply optional resource type and availability filters.
- Search terms are not required.
- An empty search term retrieves all active library titles satisfying any selected filters.
- Search results exclude removed or retired titles.
### Search Results
- Each matching library title appears only once, regardless of its number of physical copies.
- Results display the title, creator, resource type, total physical copies, and available physical copies.
- Results are ordered alphabetically by title in ascending order.
- Alphabetical sorting is case-insensitive.
- The same ordering applies to catalog browsing and filtered searches.
- Results support pagination when necessary.
- The system does not automatically broaden unsuccessful searches or suggest alternative search terms.
### Availability Information
- Available copy counts represent copies currently available for general borrowing.
- Borrowed copies do not count as available.
- Copies held for members do not count as generally available.
- Damaged copies that are unsuitable for circulation do not count as available.
- Other copies unavailable for circulation do not count as available.
- Availability information reflects the current circulation status of physical copies.
- A title may be available for reservation when no copies are available for general borrowing.
### Title Details
- Users may select a library title to view additional information.
- Title details include the title, creator, resource type, and identifier.
- Title details include total and available physical copy counts.
- Title details indicate whether a reservation may be requested.
- Individual physical copy identifiers, condition information, and administrative controls are handled through separate librarian use cases.
### Search Session Behavior
- Users may perform multiple searches within one catalog browsing session.
- Users may examine multiple library titles within the same session.
- The system preserves search terms, selected filters, and the current results page when returning from title details.
- Users may modify search criteria without ending the session.
- Availability information is refreshed when necessary to reflect circulation changes.
- The session ends when the user leaves the catalog.
### Access Control
- Only authenticated users may access the library catalog.
### Transaction Consistency
- Catalog searching and browsing are read-only operations.
- Search operations do not create or modify titles, physical copies, loans, reservations, or financial records.
- Failed searches do not alter system records.
- Search results must not be treated as authoritative for subsequent borrowing or reservation transactions.
- Borrowing and reservation operations must independently validate current availability.
### User Feedback
- The system informs users when no titles match their search criteria.
- The system informs users when the catalog is empty.
- The system displays a specific message when a search or information retrieval operation fails.
- Search criteria remain available after unsuccessful searches.
- The system does not automatically retry failed search operations.
## Technology and Data Variations List
### 3a. Search Criteria
- The user may provide a search term, optional filters, both, or neither.
- Resource type filters may distinguish Books, Audiobooks, and DVDs.
- Availability filters may distinguish titles with generally available copies from titles without generally available copies.
### 4a. Search Matching
- Search matching is case-insensitive.
- Partial text matches are supported across title, creator, and identifier fields.
### 7a. Result Presentation
- Matching titles may be presented across multiple pages.
- Each result represents a library title rather than an individual physical copy.
### 8a. Title Selection
- The user may select a title from any results page to examine its details.
## Frequency of Occurrence
- Expected to occur frequently during normal library operations.
- Members and librarians may perform multiple searches during a single session.
## Miscellaneous
- Search Catalog includes browsing, searching, filtering, pagination, and viewing title details.
- Search Catalog does not create reservations or loans.
- Reserving a title is handled through UC-04: Reserve Item.
- Physical checkout is handled through the Borrow Item use case.
- Catalog and physical copy modifications are handled through separate librarian use cases.