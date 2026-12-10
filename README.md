# Smart Delivery Management System — Assignment 02



### Question 1
**a) Difference between a class and a struct:** A class is a reference type, while a struct is a value type. A class can inherit from another class; a struct cannot inherit from a user-defined class.

**b) Why are classes more suitable for large applications?** Classes support inheritance and shared behavior, help represent relationships between objects, and reduce repeated code. This can make a larger application easier to extend and maintain.

### Question 2
Given `ExpressShipment : Shipment`:
- **a) Parent class:** `Shipment`.
- **b) Child class:** `ExpressShipment`.
- **c) Inherited members:** The public/protected accessible members declared in `Shipment` (for example, `TrackingCode`, `Description`, `Weight`, `DeliveryFee`, `Destination`, constructors are not inherited).
- **d) Benefit of inheritance:** Shared data and behavior are written once in the base class instead of being duplicated, making updates and maintenance easier.
