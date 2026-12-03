# [KAN-7] [Identity] Shows "invalid_token" when entering an incorrect code

**Environment:** Google Chrome

## Preconditions
User is on the "Confirm access" screen on `demo.reqres.in`.

## Steps to Reproduce
1. Open `demo.reqres.in` (on the "Confirm access" form).
2. Enter incorrect numbers (e.g., `3453`) into the **"Access code"** field.
3. Click the **"Confirm access"** button.

## Actual Result
Shows the message `"invalid_token"`. Nothing changes on the page (the user stays on the form, and the `verify` request returns status `400` in DevTools).

## Expected Result
Shows a clear warning message about an incorrect code.

## Attachment
![Invalid token error](invalid_token.png)