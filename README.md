[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/BfRaPdoe)

# Project Structure

## BITE.Api
Contains controllers (currently just RestaurauntController.cs) and main Program.cs
ad. RestaurantController: We're currently passing a RestaurantDao to the user. We only did this to check if our code works. We still need to implement DTOs to pass instead.

## BITE.Core
Contains all domain classes (entities), interfaces, and enums used by the app

## BITE.Infrastructure
Contains classes of the data access layer.
- Ado: contains Data Access Objects
- Common: contains classes needed by the whole data access layer
- InMemory (leftover): contains the first implementation of our SimpleRestaurant.

## BITE.IntegrationTests
Contains IntegrationTests.
We decided against writing tests for AdoTemplate, since the functionality is used by all AdoXYZDao classes anyways.

## BITE.UnitTests
Contains UnitTests

### Domain Classes

![ER-Diagram](er-diagram.drawio.png)

#### AddressSnapshot
- needed for orders: stays the same, even when an Address is changed

#### Address
At the moment Address has an ID, AddressSnapshot doesn't. We need to add Snapshot to Order somehow, though. 
So, do we need a foreign key from AddressSnapshot to Order. Address does have a RestaurantId. But, if we want to use Address as superclass for DeliveryAddress and RestaurantAddress, we need to come up with some kind of mechanism.
Idea:
-Superclass Address -> implement sublasses: RestaurantAddress and DeliveryAddress
-implement one Snapshot each
open question: does AddressSnapshot need Coordinates?

#### Category
MenuItems receive one or more Categories. These can be used to group/filter MenuItems.
Examples: vegetarian, vegan, starter, main dish, dessert

#### Coordinates
Adress objects hold a Coordinates object that contains values for lattitude and longitude.
These values are validated.
We have yet to figure out how coordinates will be used to calculate distance.

#### Customer
We try to keep storage of personal data as minimal as possible.
For now we leave this as is. Will probably change later.

#### DeliveryTerms
A Restaurant has a List<DeliveryTerms> (sorted asc by MaxDistanceInKm).
When Client enters a DeliveryAddress, we iterate over the list and check if distance from RestaurantAddress to DeliveryAddress is higher than current element's MaxDistanceInKm. If so -> next element. If the distance is higher than the highest MaxDistanceInKm -> the Restaurant doesn't deliver to that DeliveryAddress
This means that the client needs to enter the DeliveryAddress in order for us to be able to only show available Restaurants

DeliveryTerms.DeliveryCost: cost for delivery for that distance category (<= MaxDistanceInKm) -> final cost will be calculated in the app for each order.
DeliveryTerms.MinimumValue: the min. value of an order for this distance category


#### Ingredient
Ingredients can be added to MenuItems.
They hold a reference to a specific MenuItem, so one Ingredient can only belong to one MenuItem.
The Name is required.

#### Menu
A Restaurant has a List<Menu>.
RestaurantAdmins can create different Menus and add menuItems to them.
This way, a RestaurantAdmin can choose which Menu is available when. -> mechanism for this is not yet implemented
RestaurantAdmins could also place a reduction on all items on one Menu -> mechanism for this is not yet implemented
Menu's have a title (i.e. "breakfast menu")
A menu has a List<MenuItem>.

#### MenuItem
A MenuItem can be used by one or more Menus.
If we want one MenuItem to be usable by multiple menus, we probably need a List<Menu> instead of MenuId.

MenuItems have a Name, an optional Description and a Price.
MenuItems also have a List<Ingredient> and a List<Category>.

#### OpeningTime
Restaurants have a List<OpeningTime>.
OpeningTime can be attributed to a certain day of the week via DayOfWeek.
There can be more than one OpeningTime attributed to the same DayOfWeek to account for breaks during the day.
Later in the UI this might be a mechanism where the RestaurantAdmin can add new OpeningTime elements via a "plus"-button.

If there is no OpeningTime element for a given DayOfWeek, we display something like "Ruhetag"

OpeningTime.Open: When the Restaurant opens
OpeningTime.Close: When the Restaurant closes
^^^^^these need to be validated, so that Close can't be before Open

OpeningTime.Date: If this value is set, that means that all other OpeningTime objects for this date will be ignored.
--> will be used for special opening times (i.e. holidays, winter break, vacation, etc.)

#### User
We're not yet sure how to manage users.
What we have so far is our first draft.