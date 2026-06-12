# E-Commerce App — Final Test Project

## Project Description

This project is a simple e-commerce system developed with C# and NUnit.

The application simulates a complete shopping flow: product selection, adding to cart (with discount support), order creation (with minimum order amount and stock control), and payment processing.

The project **intentionally contains bugs**. These bugs are detected using different testing methods: unit testing, black box testing, gray box testing, and integration testing.

---

## Technologies Used

- C# / .NET 10.0
- NUnit
- Visual Studio 2022+

---

## Project Structure

```
ECommerceApp/
 ├── ECommerceApp/
 │    ├── Core/
 │    │    ├── Cart.cs
 │    │    ├── CartItem.cs
 │    │    ├── Order.cs
 │    │    ├── OrderService.cs
 │    │    ├── PaymentService.cs
 │    │    └── Product.cs
 │    ├── Program.cs
 │    └── README.md
 │
 └── Tests/
      ├── IntegrationTests/
      │    └── OrderIntegrationTests.cs
      └── UnitTests/
           ├── CartBlackBoxTests.cs
           ├── CartWhiteBoxTests.cs
           ├── OrderGrayBoxTests.cs
           ├── PaymentServiceTests.cs
           └── ProductBlackBoxTests.cs
```

---

## Application Flow

```
Product selection → Add to cart → (Apply discount) → Create order → Payment
```

| User Action         | Code Representation                          |
|---------------------|----------------------------------------------|
| Product selection   | `Product` class                              |
| Add to cart         | `Cart.AddProduct()`                          |
| Apply discount      | `Cart.ApplyDiscount()`                       |
| Create order        | `OrderService.CreateOrder()`                 |
| Make payment        | `OrderService.CompleteOrder()` + `PaymentService.Pay()` |

---

---

## STLC — Software Testing Life Cycle

### 1. Requirement Analysis

From the project specification, the system must:
- Allow users to add products to a cart
- Apply percentage discounts to the cart total
- Enforce a minimum order amount before creating an order
- Verify product stock availability before creating an order
- Process payment and mark orders as completed only on success
- Decrease product stock after a successful order

### 2. Test Plan

**Scope:** All core business logic classes — `Cart`, `Product`, `OrderService`, `PaymentService`

**Test types to use:**
- White Box Unit Tests (internal logic paths)
- Black Box Tests (input/output behavior)
- Gray Box Tests (partial internal knowledge)
- Integration Tests (end-to-end flow)

**Test design techniques:**
- Equivalence Partitioning (EP)
- Boundary Value Analysis (BVA)

**Success criteria:** All intentional bugs must be caught by failing tests.

### 3. Test Design

Tests are designed using two core techniques:

**Equivalence Partitioning (EP):** Inputs are divided into partitions where all values in the same partition are expected to produce the same result.

| Feature            | Invalid Partition   | Valid Partition       | Invalid Partition |
|--------------------|---------------------|-----------------------|-------------------|
| Product Price      | price < 0           | price >= 0            | —                 |
| Product Stock      | stock < 0           | stock >= 0            | —                 |
| Cart Stock Check   | stock < 0           | stock > 0             | stock = 0 (bug)   |
| Discount Rate      | rate < 0            | 0 <= rate <= 100      | rate > 100        |
| Order Total        | total < minimum     | total >= minimum      | —                 |
| Payment Amount     | amount <= 0         | amount > 0            | —                 |

**Boundary Value Analysis (BVA):** Tests target values exactly at, just below, and just above boundaries.

| Boundary                    | Below     | At        | Above     |
|-----------------------------|-----------|-----------|-----------|
| Stock = 0                   | stock=-1  | stock=0   | stock=1   |
| Discount rate = 0           | rate=-1   | rate=0    | rate=1    |
| Discount rate = 100         | rate=99   | rate=100  | rate=101  |
| Minimum order = 100         | total=50  | total=100 | total=150 |
| Payment amount = 0          | amount=-1 | amount=0  | amount=1  |

### 4. Test Execution

Tests are executed via Visual Studio Test Explorer or:
```bash
dotnet test
```

### 5. Test Result & Reporting

See the Test Results section below.

---

---

## Bug Terminology

### Error
An **Error** is a human mistake made during development.

**Example in this project:** The developer mistakenly wrote `product.Stock >= 0` instead of `product.Stock > 0` in `Cart.AddProduct()`. This is the human error (mistake in thinking).

### Fault (Defect / Bug)
A **Fault** (also called a Defect or Bug) is the incorrect line of code produced by the error — the concrete defect in the source code.

**Example in this project:**
```csharp
// Fault: line 16 in Cart.cs
if (product.Stock >= 0)   // should be: > 0
```

### Failure
A **Failure** is the observable incorrect behavior when the faulty code is executed — what the tester actually sees.

**Example in this project:** When `AddProduct` is called with a product whose stock is 0, the product is still added to the cart. The test `AddProduct_ShouldNotAddProduct_WhenStockIsZero` fails with:
```
Expected: 0
But was:  1
```

### Summary

| Term    | What it is                         | Example                                              |
|---------|------------------------------------|------------------------------------------------------|
| Error   | Human mistake                      | Developer forgets to divide discount rate by 100     |
| Fault   | Defective code line                | `total = total - (total * _discountRate)` (missing /100) |
| Failure | Incorrect behavior at runtime      | 20% discount on 1000 returns -19000 instead of 800   |
| Defect  | Synonym for Fault — logged as a bug | Bug #4 in the bug list below                         |

---

---

## Test Strategies

### Agile Testing
Agile testing integrates testing into every sprint. Tests are written alongside code (or before, in TDD). In this project, tests were written immediately after each feature was implemented, allowing bugs to be caught before the feature was considered complete.

**Applied here:** Every new feature (discount, minimum order, stock control) has tests written in the same development cycle.

### Risk-Based Testing
Risk-based testing prioritizes test effort based on the likelihood and impact of failures. High-risk areas get the most coverage.

**Applied here:**
- `OrderService.CreateOrder()` is the highest-risk method — it coordinates stock check, minimum order validation, and amount calculation — so it has the most tests (5 gray box + 3 integration).
- `PaymentService.Pay()` is simpler and lower risk — it has 3 focused tests.

### Regression Testing
Regression testing ensures that existing functionality still works after new features are added.

**Applied here:** The original 14 tests from the midterm project were preserved unchanged. When the discount and minimum order features were added, all original tests were re-run to confirm no regressions were introduced.

---

---

## Intentional Bugs

| Bug # | Description                                                   | Location                      |
|-------|---------------------------------------------------------------|-------------------------------|
| 1     | Zero-stock product can be added to cart (`>= 0` instead of `> 0`) | `Cart.cs` — `AddProduct()`   |
| 2     | Discount validation missing — accepts negative rates or rates > 100 | `Cart.cs` — `ApplyDiscount()` |
| 3     | Cart total ignores item quantity                               | `Cart.cs` — `GetTotalPrice()` |
| 4     | Discount formula missing `/100` — multiplies by rate directly | `Cart.cs` — `GetTotalPrice()` |
| 5     | Empty cart is not explicitly checked before creating order    | `OrderService.cs` — `CreateOrder()` |
| 6     | Stock check uses `< 0` instead of `<= 0` — zero-stock orders allowed | `OrderService.cs` — `CreateOrder()` |
| 7     | Minimum order check uses `<=` instead of `<` — orders AT the minimum are rejected | `OrderService.cs` — `CreateOrder()` |
| 8     | Payment result ignored — order always marked complete         | `OrderService.cs` — `CompleteOrder()` |
| 9     | Product stock not decreased after successful order            | `OrderService.cs` / `Cart.cs` |
| 10    | Product constructor allows negative price and negative stock  | `Product.cs`                  |

---

---

## Test Cases

| #  | Test Name                                                        | File                        | Type        | EP / BVA        | Expected Result                              |
|----|------------------------------------------------------------------|-----------------------------|-------------|-----------------|----------------------------------------------|
| 1  | GetTotalPrice_ShouldReturnCorrectTotal_ForMultipleQuantity       | CartBlackBoxTests.cs        | Black Box   | EP (valid)      | 3 × 100 = 300                                |
| 2  | RemoveProduct_ShouldRemoveProduct_FromCart                       | CartBlackBoxTests.cs        | Black Box   | EP (valid)      | Cart contains 0 items after removal          |
| 3  | IsEmpty_ShouldReturnTrue_WhenCartHasNoItems                      | CartBlackBoxTests.cs        | Black Box   | EP (valid)      | New cart is empty                            |
| 4  | ApplyDiscount_ShouldReducePrice_WhenValidDiscountApplied         | CartBlackBoxTests.cs        | Black Box   | EP (valid)      | 1000 with 20% discount = 800                 |
| 5  | ApplyDiscount_ShouldNotChangePrice_WhenDiscountRateIsZero        | CartBlackBoxTests.cs        | Black Box   | BVA (boundary)  | Price unchanged at 0% discount               |
| 6  | AddProduct_ShouldAddProduct_WhenStockIsEnough                    | CartWhiteBoxTests.cs        | White Box   | EP (valid)      | Cart has 1 item                              |
| 7  | AddProduct_ShouldNotAddProduct_WhenStockIsZero                   | CartWhiteBoxTests.cs        | White Box   | BVA (boundary)  | Cart has 0 items                             |
| 8  | AddProduct_ShouldIncreaseQuantity_WhenSameProductAddedAgain      | CartWhiteBoxTests.cs        | White Box   | EP (valid)      | Quantity = 3 after adding 1 then 2           |
| 9  | GetTotalPrice_ShouldReturnZero_WhenCartIsEmpty                   | CartWhiteBoxTests.cs        | White Box   | EP (valid)      | Total = 0 for empty cart                     |
| 10 | ApplyDiscount_ShouldNotAcceptInvalidRate_WhenRateExceedsHundred  | CartWhiteBoxTests.cs        | White Box   | EP (invalid)    | Total price must be >= 0                     |
| 11 | CreateOrder_ShouldCreateOrder_WhenCartHasItems                   | OrderGrayBoxTests.cs        | Gray Box    | EP (valid)      | Order is not null, total = 1500              |
| 12 | CreateOrder_ShouldNotCreateOrder_WhenCartIsEmpty                 | OrderGrayBoxTests.cs        | Gray Box    | EP (invalid)    | Order is null                                |
| 13 | CreateOrder_ShouldNotCreateOrder_WhenTotalIsBelowMinimum         | OrderGrayBoxTests.cs        | Gray Box    | BVA (below)     | Order is null for total = 50, min = 100      |
| 14 | CreateOrder_ShouldCreateOrder_WhenTotalEqualsMinimum             | OrderGrayBoxTests.cs        | Gray Box    | BVA (at)        | Order is not null for total = min = 100      |
| 15 | CreateOrder_ShouldNotCreateOrder_WhenProductStockIsZero          | OrderGrayBoxTests.cs        | Gray Box    | BVA (boundary)  | Order is null when stock = 0                 |
| 16 | Pay_ShouldReturnFalse_WhenAmountIsZero                           | PaymentServiceTests.cs      | White Box Unit | BVA (boundary)  | Returns false for amount = 0                 |
| 17 | Pay_ShouldReturnFalse_WhenAmountIsNegative                       | PaymentServiceTests.cs      | White Box Unit | EP (invalid)    | Returns false for negative amount            |
| 18 | Pay_ShouldReturnTrue_WhenAmountIsPositiveAndPaymentSucceeds      | PaymentServiceTests.cs      | White Box Unit | EP (valid)      | Returns true for valid amount + success flag |
| 19 | Product_ShouldBeCreated_WithValidValues                          | ProductBlackBoxTests.cs     | Black Box   | EP (valid)      | Name, Price, Stock all match constructor args|
| 20 | Product_ShouldNotAllow_NegativePrice                             | ProductBlackBoxTests.cs     | Black Box   | EP (invalid)    | Price must be >= 0                           |
| 21 | Product_ShouldNotAllow_NegativeStock                             | ProductBlackBoxTests.cs     | Black Box   | EP (invalid)    | Stock must be >= 0                           |
| 22 | FullShoppingProcess_ShouldComplete_WhenPaymentIsSuccessful       | OrderIntegrationTests.cs    | Integration | EP (valid)      | Order completed = true                       |
| 23 | FullShoppingProcess_ShouldNotComplete_WhenPaymentFails           | OrderIntegrationTests.cs    | Integration | EP (invalid)    | Order completed = false                      |
| 24 | FullShoppingProcess_ShouldDecreaseStock_AfterOrder               | OrderIntegrationTests.cs    | Integration | EP (valid)      | Stock decreases by ordered quantity          |
| 25 | FullShoppingProcess_ShouldNotCreateOrder_WhenTotalIsBelowMinimum | OrderIntegrationTests.cs    | Integration | BVA (below)     | Order is null for total = 50, min = 100      |
| 26 | FullShoppingProcess_ShouldCreateOrder_WhenTotalIsAboveMinimum    | OrderIntegrationTests.cs    | Integration | BVA (above)     | Order is not null for total = 150, min = 100 |
| 27 | FullShoppingProcess_ShouldApplyDiscountAndCalculateCorrectTotal  | OrderIntegrationTests.cs    | Integration | EP (valid)      | Order total = 400 after 20% discount on 500  |

---

---

## Test Results

**Total:** 27
**Passed:** 16
**Failed:** 11

---

## Failed Tests and Reasons

| #  | Failed Test                                                      | Bug # | Root Cause                                                              |
|----|------------------------------------------------------------------|-------|-------------------------------------------------------------------------|
| 1  | GetTotalPrice_ShouldReturnCorrectTotal_ForMultipleQuantity       | 3     | Quantity multiplier missing in price loop                               |
| 4  | ApplyDiscount_ShouldReducePrice_WhenValidDiscountApplied         | 4     | Discount formula: `total * rate` used instead of `total * rate / 100`  |
| 7  | AddProduct_ShouldNotAddProduct_WhenStockIsZero                   | 1     | Stock check `>= 0` allows zero-stock products                           |
| 10 | ApplyDiscount_ShouldNotAcceptInvalidRate_WhenRateExceedsHundred  | 2     | No validation in `ApplyDiscount`, rate=150 makes total go negative      |
| 14 | CreateOrder_ShouldCreateOrder_WhenTotalEqualsMinimum             | 7     | `total <= _minimumOrderAmount` rejects orders exactly at the minimum    |
| 15 | CreateOrder_ShouldNotCreateOrder_WhenProductStockIsZero          | 6     | Stock check uses `< 0` so zero-stock products are not caught            |
| 20 | Product_ShouldNotAllow_NegativePrice                             | 10    | Product constructor has no price validation                             |
| 21 | Product_ShouldNotAllow_NegativeStock                             | 10    | Product constructor has no stock validation                             |
| 23 | FullShoppingProcess_ShouldNotComplete_WhenPaymentFails           | 8     | `CompleteOrder` ignores the payment result and sets `IsCompleted = true`|
| 24 | FullShoppingProcess_ShouldDecreaseStock_AfterOrder               | 9     | No stock decrement logic exists in the system                           |
| 27 | FullShoppingProcess_ShouldApplyDiscountAndCalculateCorrectTotal  | 4     | Buggy discount produces negative total; minimum check then returns null |

---

## Passed Tests

| #  | Passed Test                                                         | Reason                                            |
|----|---------------------------------------------------------------------|---------------------------------------------------|
| 2  | RemoveProduct_ShouldRemoveProduct_FromCart                          | RemoveProduct logic is correct                    |
| 3  | IsEmpty_ShouldReturnTrue_WhenCartHasNoItems                         | IsEmpty correctly checks list count               |
| 5  | ApplyDiscount_ShouldNotChangePrice_WhenDiscountRateIsZero            | Rate=0 skips the discount block (`if > 0`)        |
| 6  | AddProduct_ShouldAddProduct_WhenStockIsEnough                       | Stock > 0 passes the (buggy but sufficient) check |
| 8  | AddProduct_ShouldIncreaseQuantity_WhenSameProductAddedAgain         | Existing item merge logic is correct              |
| 9  | GetTotalPrice_ShouldReturnZero_WhenCartIsEmpty                      | Empty loop returns 0                              |
| 11 | CreateOrder_ShouldCreateOrder_WhenCartHasItems                      | Total 1500 > minimum 100, stock 3 > 0             |
| 12 | CreateOrder_ShouldNotCreateOrder_WhenCartIsEmpty                    | Minimum check catches total=0 (masked bug)        |
| 13 | CreateOrder_ShouldNotCreateOrder_WhenTotalIsBelowMinimum            | 50 <= 100 → null (coincidentally correct)         |
| 16 | Pay_ShouldReturnFalse_WhenAmountIsZero                              | PaymentService correctly rejects 0 amount         |
| 17 | Pay_ShouldReturnFalse_WhenAmountIsNegative                          | PaymentService correctly rejects negative amount  |
| 18 | Pay_ShouldReturnTrue_WhenAmountIsPositiveAndPaymentSucceeds         | Valid amount + success flag returns true           |
| 19 | Product_ShouldBeCreated_WithValidValues                             | Constructor assigns values correctly              |
| 22 | FullShoppingProcess_ShouldComplete_WhenPaymentIsSuccessful          | Payment success + buggy always-true complete = pass|
| 25 | FullShoppingProcess_ShouldNotCreateOrder_WhenTotalIsBelowMinimum    | 50 <= 100 → null                                  |
| 26 | FullShoppingProcess_ShouldCreateOrder_WhenTotalIsAboveMinimum       | 150 > 100 → order created                         |

---

---

## Conclusion

This project demonstrates how different software testing techniques — Black Box, White Box, Gray Box, and Integration testing — combined with EP and BVA design techniques, systematically detect bugs across all layers of a simple e-commerce system.

11 out of 27 tests fail, each tracing back to a specific intentional bug. The failed tests prove that structured testing can uncover both obvious and subtle defects, including boundary conditions (`<=` vs `<`) and compounding bugs (discount formula error cascades into minimum order rejection).
