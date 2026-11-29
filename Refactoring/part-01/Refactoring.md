# Part 01 — answers

---

## ShippingCostCalculator

- What was the problem? when i add new shipping i should go to add in switch case (violate OCP)
- What did you change? make all classess depends on interafaces

---

## OrderProcessor

- What was the problem? high level module depends on low level module
- What did you change? make both depends on abstraction

---

## Notifications

- What was the problem? every new combination of notifications should make new class
- What did you change? make only one class for every channel takes object as parameters

---

## Proof

- New carrier file(s): DSVShippingCostStrategy
- New notification channel file(s): Logger
- Existing classes left unchanged? (yes/no): yes
