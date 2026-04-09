# TicketManagement API Reference Documentation

ASP.NET Core 10 | PostgreSQL | JWT Auth
Version 1.0

## 1. Overview

TicketManagement is a REST API for train ticket management. It supports creating trains, wagons, routes, trips, and passenger reservations. The system provides seat-map management with a 2D grid layout, recurring trip scheduling, and role-based access control.

**Base URL**
`http://localhost:5082`

**Authentication**
The API uses JWT Bearer tokens. Obtain a token via `POST /api/auth/login`, then include it in the Authorization header:
`Authorization: Bearer <token>`

**Roles**

| Role | Permissions |
| --- | --- |
| Admin | Full access to all endpoints including user management, train/wagon CRUD, trip creation and deletion. |
| Cashier | Can view trips, reservations; can create and manage reservations. |
| Conductor | Can view trip reservations. |

---

## 2. Authentication

| Method | Endpoint | Description | Auth |
| --- | --- | --- | --- |
| POST | `/api/auth/login` | Log in and receive JWT token | Public |
| POST | `/api/auth/register` | Register a new user | Public |

### POST /api/auth/login
**Request body:**
| Field | Type | Required | Description |
| --- | --- | --- | --- |
| username | string | Yes | The user's username |
| password | string | Yes | The user's password |

**Response (200):**
```json
{ "token": "eyJhbGci..." }
```

### POST /api/auth/register
**Request body:**
| Field | Type | Required | Description |
| --- | --- | --- | --- |
| username | string | Yes | Min 3 characters |
| password | string | Yes | Min 6 characters |
| role | string | No | Admin \| Cashier \| Conductor (default: Cashier) |

---

## 3. Admin

All endpoints under `/api/admin` require the Admin role.

### 3.1 User Management
| Method | Endpoint | Description | Auth |
| --- | --- | --- | --- |
| GET | `/api/admin/users` | List all users | Admin |
| GET | `/api/admin/users/{id}` | Get user by ID | Admin |
| POST | `/api/admin/users` | Create a new user | Admin |
| PUT | `/api/admin/users/{id}` | Update user details | Admin |
| PATCH | `/api/admin/users/{id}/role` | Change user role | Admin |
| DELETE | `/api/admin/users/{id}` | Delete a user | Admin |

**POST /api/admin/users — Request Body**
| Field | Type | Required | Description |
| --- | --- | --- | --- |
| username | string | Yes | Min 3 characters, must be unique |
| password | string | Yes | Min 6 characters |
| role | string | Yes | Admin \| Cashier \| Conductor |

### 3.2 Wagon Management
Wagons are the building blocks. Template wagons (no TrainId) define seat layouts. Clone wagons are assigned to trains and can optionally inherit the template layout.

| Method | Endpoint | Description | Auth |
| --- | --- | --- | --- |
| GET | `/api/admin/wagons` | List wagons (filter: unassigned, trainId) | Admin |
| GET | `/api/admin/wagons/{id}` | Get a single wagon | Admin |
| POST | `/api/admin/wagons` | Create a wagon template | Admin |
| PUT | `/api/admin/wagons/{id}` | Update wagon layout | Admin |
| DELETE | `/api/admin/wagons/{id}` | Delete a wagon | Admin |

**POST /api/admin/wagons — Request Body**
| Field | Type | Required | Description |
| --- | --- | --- | --- |
| number | int | Yes | Wagon number (>0) |
| name | string | Yes | Descriptive name (e.g. 'First Class A') |
| gridColumns | int | Yes | Width of the seat grid (1–20) |
| gridRows | int | Yes | Height of the seat grid (1–50) |
| seatLayout | SeatCell[][] | Yes | 2D array of cells. Each cell: `{ type: 0\|1, rotation: 0\|90\|180\|270 }` |
| inheritFromTemplate | bool | No | Clone only: if true, layout syncs with template |

*SeatCell type values:*
* 0 = empty cell (no seat)
* 1 = seat

### 3.3 Train Management
| Method | Endpoint | Description | Auth |
| --- | --- | --- | --- |
| GET | `/api/admin/trains` | List all trains with wagons | Admin |
| GET | `/api/admin/trains/{id}` | Get a single train | Admin |
| POST | `/api/admin/trains` | Create a train | Admin |
| PUT | `/api/admin/trains/{id}` | Update train name/number | Admin |
| DELETE | `/api/admin/trains/{id}` | Delete train + all trips, templates, clones | Admin |
| POST | `/api/admin/trains/{id}/wagons` | Add wagon clones to train | Admin |
| DELETE | `/api/admin/trains/{trainId}/wagons/{wagonId}` | Unassign wagon from train | Admin |

### 3.4 Station Management
| Method | Endpoint | Description | Auth |
| --- | --- | --- | --- |
| GET | `/api/admin/stations` | List all stations | Admin |
| POST | `/api/admin/stations` | Create a station | Admin |

**POST /api/admin/stations — Request Body**
| Field | Type | Required | Description |
| --- | --- | --- | --- |
| name | string | Yes | Station name |
| location | string | No | Optional city/address |

### 3.5 Route Templates
Route templates define a reusable combination of train, stops (with minute offsets from departure), and ticket types. Templates can then be used to rapidly generate trips.

| Method | Endpoint | Description | Auth |
| --- | --- | --- | --- |
| GET | `/api/admin/templates` | List all route templates | Admin |
| GET | `/api/admin/templates/{id}` | Get a single template | Admin |
| POST | `/api/admin/templates` | Create a route template | Admin |
| DELETE | `/api/admin/templates/{id}` | Delete a template | Admin |

**POST /api/admin/templates — Request Body**
| Field | Type | Required | Description |
| --- | --- | --- | --- |
| name | string | Yes | Template name |
| trainId | int | Yes | Associated train ID |
| stops | Stop[] | No | Array of stop definitions |
| tickets | Ticket[] | No | Array of ticket type definitions |

**Stop Object**
| Field | Type | Required | Description |
| --- | --- | --- | --- |
| stationId | int | Yes | Station ID |
| arrivalOffsetMinutes | int | Yes | Minutes after departure (0 for origin) |
| departureOffsetMinutes | int | Yes | Minutes after departure |
| order | int | Yes | Stop order index (0-based) |

### 3.6 Trip Management
| Method | Endpoint | Description | Auth |
| --- | --- | --- | --- |
| POST | `/api/admin/trips` | Create trip with explicit stops/times | Admin |
| POST | `/api/admin/trips/from-template` | Create trip(s) from route template | Admin |
| DELETE | `/api/admin/trips/{id}` | Cancel trip (no reservations allowed) | Admin |

**Recurrence**
Both trip creation endpoints support optional recurrence. When recurrence is set, child trips are automatically generated up to RecurrenceEndDate.

| Field | Type | Required | Description |
| --- | --- | --- | --- |
| recurrenceType | enum | No | None (default) \| EveryXDays \| DaysOfWeek |
| recurrenceIntervalDays | int | No | Required when EveryXDays; e.g. 7 = weekly |
| recurrenceDays | DayOfWeek[] | No | Required when DaysOfWeek; e.g. [1,3,5] = Mon/Wed/Fri |
| recurrenceEndDate | DateTime | No | Required for any recurrence type |

---

## 4. Trips (Public)
| Method | Endpoint | Description | Auth |
| --- | --- | --- | --- |
| GET | `/api/trips` | Search trips (filter by origin, destination, date) | Public |
| GET | `/api/trips/{id}` | Get trip details with seat map | Public |
| GET | `/api/trips/{id}/seats` | Get full seat availability grid | Public |

**GET /api/trips — Query Parameters**
| Parameter | Type | Required | Description |
| --- | --- | --- | --- |
| originId | int | No | Filter by origin station ID |
| destinationId | int | No | Filter by destination station ID |
| date | DateTime | No | Filter by date (UTC) |

*Note: When both originId and destinationId are provided, only trips where origin appears before destination (by stop order) are returned.*

**GET /api/trips/{id}/seats — Response**
Returns a wagon array, each containing a Grid with row/column cells indicating:
* IsSeat — whether the cell is a seat
* IsReserved — true if paid or reserved within last 15 minutes
* Rotation — visual rotation hint (0, 90, 180, 270)

---

## 5. Reservations
| Method | Endpoint | Description | Auth |
| --- | --- | --- | --- |
| POST | `/api/reservations` | Create a single reservation | Public |
| POST | `/api/reservations/batch` | Create multiple reservations (one code) | Public |
| GET | `/api/reservations/{id}` | Get reservation by database ID | Public |
| GET | `/api/reservations/code/{code}` | Get reservation group by code | Public |
| GET | `/api/reservations/trip/{tripId}` | List all reservations for a trip | Admin/Cashier/Conductor |
| POST | `/api/reservations/{code}/pay` | Mark reservation as paid | Public |
| DELETE | `/api/reservations/{id}` | Cancel/delete reservation | Admin |

**POST /api/reservations — Request Body**
| Field | Type | Required | Description |
| --- | --- | --- | --- |
| tripId | int | Yes | The trip to book |
| passengerName | string | Yes | Full name |
| passengerEmail | string | Yes | Contact email |
| passengerPhone | string | No | Optional phone number |
| price | decimal | Yes | Price to charge |
| isPaid | bool | Yes | Whether payment has been collected |
| wagonNumber | int | No | Specific wagon number (optional seat assignment) |
| seatRow | int | No | Row in the 2D grid (1-based) |
| seatColumn | int | No | Column in the 2D grid (1-based) |

**POST /api/reservations/batch — Request Body**
Creates multiple seats under a single reservation code. All items must have valid, unoccupied seats.

| Field | Type | Required | Description |
| --- | --- | --- | --- |
| tripId | int | Yes | The trip to book |
| mainPassengerName | string | Yes | Primary contact name |
| mainPassengerEmail | string | Yes | Primary contact email |
| mainPassengerPhone | string | No | Primary contact phone |
| items | Item[] | Yes | Array of seat/ticket selections |

**Item Object**
| Field | Type | Required | Description |
| --- | --- | --- | --- |
| ticketId | int | Yes | Ticket type ID from the trip |
| wagonNumber | int | No | Wagon number |
| seatRow | int | No | Seat row (1-based) |
| seatColumn | int | No | Seat column (1-based) |

**Seat Reservation Logic**
A seat is considered occupied when:
* The reservation is marked as IsPaid = true, OR
* The reservation was created within the last 15 minutes (hold period)

Unpaid reservations older than 15 minutes are treated as expired and the seat becomes available again.

---

## 6. Stations (Public)
| Method | Endpoint | Description | Auth |
| --- | --- | --- | --- |
| GET | `/api/stations` | List all stations (alphabetical) | Public |

Response fields: id, name, location (nullable).

---

## 7. Data Models

### Wagon
Wagons are either templates (TrainId = null) or clones (assigned to a train). Clones can inherit their layout from the source template.

| Field | Type | Notes | Description |
| --- | --- | --- | --- |
| id | int | - | Database ID |
| trainId | int? | - | Null = unassigned template |
| number | int | Required | Position number in the train (1, 2, 3...) |
| name | string | Required | Display name |
| gridColumns | int | Required | Width of seat grid |
| gridRows | int | Required | Height of seat grid |
| seatLayout | string (JSON) | Required | Serialized SeatCell[][] — stored as jsonb |
| templateId | int? | - | Source template wagon ID |
| inheritFromTemplate | bool | - | Whether to sync layout from template |
| seatCount | int | Computed | Count of cells with Type=1 |

### Trip
| Field | Type | Notes | Description |
| --- | --- | --- | --- |
| id | int | - | Database ID |
| trainId | int | Required | Associated train |
| tripDate | DateTime (UTC) | Required | Date of the trip |
| recurrenceType | enum | - | None \| EveryXDays \| DaysOfWeek |
| recurrenceIntervalDays | int? | - | Used with EveryXDays |
| recurrenceDays | string? | - | CSV of DayOfWeek values |
| recurrenceEndDate | DateTime? | - | End of recurrence window |
| parentTripId | int? | - | Set on generated child trips |
| routeTemplateId | int? | - | Template used to create this trip |

### Reservation
| Field | Type | Notes | Description |
| --- | --- | --- | --- |
| id | int | - | Database ID |
| tripId | int | Required | Associated trip |
| passengerName | string | Required | Full name |
| passengerEmail | string | Required | Email |
| passengerPhone | string? | - | Optional phone |
| price | decimal | Required | Amount charged |
| ticketName | string | - | Ticket category (Adult, Child, etc.) |
| reservationCode | string | - | 8-char uppercase code (grouped bookings share this) |
| reservedAt | DateTime | - | UTC timestamp of booking |
| isPaid | bool | Required | Payment status |
| wagonNumber | int? | - | Optional wagon assignment |
| seatRow | int? | - | 1-based row in the grid |
| seatColumn | int? | - | 1-based column in the grid |

---

## 8. Error Handling

| HTTP Status | Meaning |
| --- | --- |
| 200 / 201 | Success. 201 returned on creation with a Location header. |
| 400 | Bad request. Includes validation errors, duplicate names, seat conflicts, or invalid grid layouts. |
| 401 | Unauthorized. JWT token missing or invalid. |
| 403 | Forbidden. Token valid but role insufficient. |
| 404 | Not found. Requested entity does not exist. |
| 500 | Internal server error. Generic error response: `{ "error": "An unexpected error occurred." }` |

### Default Admin Credentials
On first run, the database is seeded with a default admin user:

| Field | Value |
| --- | --- |
| Username | `admin` |
| Password | `admin123` |
