# [KAN-5] [Products] The "Remove" button doesn't remove an added product from the cart

* **Type:** Bug
* **Severity:** Major
* **Priority:** High
* **Environment:** Google Chrome

### Preconditions
User has an account (`error_user`) and opens `https://www.saucedemo.com`.

### Steps to Reproduce
1. Log in as `error_user`.
2. Click the `"Add to cart"` button on the `"Sauce Labs Bike Light"` product card.
3. Click the `"Remove"` button on the same product card.

### Actual Result
* The product is not removed from the cart: the button stays `"Remove"` and the cart badge counter does not decrease.
* *(Note: Also reproduces on `"Sauce Labs Backpack"` and `"Sauce Labs Onesie"`; other product cards cannot be added to the cart at all).*

### Expected Result
* The product is removed from the cart, the button changes back to `"Add to cart"`, and the cart badge counter decreases by 1.

### Attachments
![Remove button bug](./bugRemoveBtn.png)