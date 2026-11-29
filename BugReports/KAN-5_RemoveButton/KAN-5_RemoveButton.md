# [KAN-5] Products page: The "Remove" button doesn't remove the product from the cart when clicked

- **Project:** QA Testing (Swag Labs)
- **Type:** Bug
- **Priority:** High
- **Status:** To Do
- **Environment:** Google Chrome

## Preconditions
User has an account (`error_user`) and opens Swag Labs (`https://www.saucedemo.com/`).

## Steps to Reproduce (STR)
1. Log in as `error_user`.
2. Click the **"Add to cart"** button on any product card (e.g., *"Sauce Labs Bike Light"*).
3. Click the **"Remove"** button on the same product card.

## Actual Result
The product isn't removed from the cart. The button stays **"Remove"**, the cart counter doesn't decrease, and the error `Uncaught Error: Failed to remove item from cart.` appears in Console.

## Expected Result
The product is removed from the cart, the button changes back to **"Add to cart"**, and the cart counter decreases by 1.

## Attachment
![Bug Screenshot](bugRemoveBtn.png)