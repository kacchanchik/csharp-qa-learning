# [KAN-6] [Products] Sort dropdown does not sort products when selecting any option

* **Type:** Bug
* **Severity:** Major
* **Priority:** Medium
* **Environment:** Google Chrome

### Preconditions
User has an account (`error_user`) and opens `https://www.saucedemo.com`.

### Steps to Reproduce
1. Log in as `error_user`.
2. Click the Sort dropdown (`Name (A to Z)`) in the top right corner of the Products page.
3. Select any other sorting option (e.g., `Price (low to high)`).

### Actual Result
* A browser alert pops up with the message: `"Sorting is broken! This error has been reported to Backtrace."`.
* After closing the alert (`OK`), the product order on the page does not change.
* In DevTools (`Network`), the background `json` request fails with status `504` / `(canceled)`.

### Expected Result
* No error alert appears.
* Products on the page are sorted according to the selected option (`Price (low to high)`).

### Attachments
![Sort dropdown error](./bugSortDropdown.png)