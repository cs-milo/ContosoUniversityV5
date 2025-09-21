# Contoso University

This is my ASP.NET Core MVC project following the Contoso University tutorial.  
It demonstrates CRUD operations, forms with validation, sorting, filtering, paging, grouping, and PRG with TempData.

## How to Run
1. Open the project in Visual Studio 2022.
2. Run the following commands in Package Manager Console:
   - Add-Migration InitialCreate
   - Update-Database
3. Press F5 to start the application.
4. Navigate to /Students for the main feature pages.

## Features
- Create, Edit, Details, and Delete student records.
- Validation with data annotations and client-side error messages.
- Sorting by last name and enrollment date.
- Filtering by search box.
- Paging with simple navigation.
- Grouping students by enrollment date.
- PRG with TempData to show success messages.

## Test Plan
- Created new students and confirmed they saved to the database.
- Edited existing students and verified changes persisted.
- Left required fields blank and confirmed error messages displayed.
- Tried invalid dates and confirmed validation blocked saving.
- Checked that saving redirected back to Index with a TempData success message.
- Verified sorting by last name and by enrollment date.
- Used the search box to filter results.
- Navigated between pages to confirm paging works.
- Viewed the GroupByEnrollmentDate page and confirmed multiple groups appear (2005, 2010, 2011, 2012, 2013).
- Checked that labels are linked to inputs and layout works on both desktop and small screens.

## Notes
- This project uses EF Core with SQL Server LocalDB.
- Seed data includes multiple enrollment dates to demonstrate grouping.

Used Chat GPT to assist with the generation of this ReadMe file.