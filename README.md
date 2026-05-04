# VK Store (ASP.NET MVC)

This is a modern e-commerce sample built with ASP.NET Core MVC.

## App location

`C:\Users\ELCOT\Desktop\BeginnerECommerce`

## How to run

1. Open PowerShell.
2. Run:

```powershell
$env:Path += ";C:\Program Files\dotnet"
cd "C:\Users\ELCOT\Desktop\BeginnerECommerce"
dotnet run
```

3. Open the localhost URL shown in terminal (for example: `https://localhost:xxxx`).

## MySQL setup (optional but recommended)

Update `appsettings.json`:

```json
"ConnectionStrings": {
  "MySql": "server=localhost;port=3306;database=vkstoredb;user=root;password=your_mysql_password"
}
```

- If valid MySQL connection is provided, app uses MySQL.
- If not provided, app auto-falls back to in-memory DB.

## Razorpay setup

Update in `appsettings.json`:

```json
"PaymentSettings": {
  "RazorpayKeyId": "rzp_test_your_key_id",
  "RazorpayKeySecret": "your_key_secret"
}
```

Then in checkout, choose `Razorpay` and click **Pay with Razorpay**.

## Store flow

1. Home page -> click **Start Shopping**
2. Products page -> open details or add product to cart
3. Cart page -> remove items / clear cart / go checkout
4. Checkout page -> fill form and place order
5. Confirmation page -> see order number

## Features

- Product catalog with many products and category filters
- Session-based cart, quantity update, coupon discounts
- AI-style product suggestions in cart
- Multiple payment methods: COD, UPI, Card, Razorpay
- Orders history with payment status and totals
