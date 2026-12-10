# Smart Delivery Management System — Assignment 02

C# Console Application for **OOP 02 – Smart Delivery Management System**.




- `DeliveryAddress` remains a `struct`.
- `Shipment` is a base `class` with validated properties, overloaded constructors, `EstimatedCost`, `UpdateDeliveryFee()`, and `PrintShipment()`.
- `StandardShipment`, `ExpressShipment`, and `InternationalShipment` inherit from `Shipment`.
- Derived constructors use constructor chaining (`: base(...)`).
- `ExpressShipment` validates `ExtraFee` and overrides `EstimatedCost`.
- `InternationalShipment` validates `DestinationCountry` and `CustomsFee`, and overrides `EstimatedCost`.
- `DeliveryCenter` is a class with a private array that stores up to 20 shipments.
- `DeliveryCenter` has indexers by numeric index and tracking code, plus `AddShipment()`, `RemoveShipment()`, and `PrintAllShipments()`.
- `Main` creates one shipment of each type, adds and prints them, searches by tracking code, removes one, and prints the remaining shipments.

## Important note about Assignment 01
The Assignment 01 source code was not included with the files available for this project. Therefore, the validation rules and indexer behavior here are implemented as reasonable standalone choices based on the Assignment 02 brief. If your original Assignment 01 used specific validation rules or indexer signatures, compare and carry those exact rules forward as the brief requests.

## Theoretical questions

### Question 1
**a) Difference between a class and a struct:** A class is a reference type, while a struct is a value type. A class can inherit from another class; a struct cannot inherit from a user-defined class.

**b) Why are classes more suitable for large applications?** Classes support inheritance and shared behavior, help represent relationships between objects, and reduce repeated code. This can make a larger application easier to extend and maintain.

### Question 2
Given `ExpressShipment : Shipment`:
- **a) Parent class:** `Shipment`.
- **b) Child class:** `ExpressShipment`.
- **c) Inherited members:** The public/protected accessible members declared in `Shipment` (for example, `TrackingCode`, `Description`, `Weight`, `DeliveryFee`, `Destination`, constructors are not inherited).
- **d) Benefit of inheritance:** Shared data and behavior are written once in the base class instead of being duplicated, making updates and maintenance easier.
