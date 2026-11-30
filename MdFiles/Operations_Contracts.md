# Operation Contracts – Vekto

The contracts are written following Larman. They are tied to **system operations** and are based on the **DCD** (`User`, `Admin`, `Shift`, `ShiftSwapRequest`, `ShiftRelease`), The postconditions are declarative and written in the past tense. They only use Larman's three categories: **instance created/deleted**, **attribute modified** and **association formed/broken**. Only concepts, attributes and associations that exist in the domain model are used.

In the contracts, `u` is the user who performs the operation.

---

## OK1: requestSwap

**Operation:** `requestSwap(shift : Shift, employee : User)`

**Cross references:** UC2

**Preconditions:**
- `u` is associated with `shift` (assigned to).
- `employee` is not the same as `u`.

**Postconditions:**
- An instance `request` of `ShiftSwapRequest` was created.
- `request` was associated with `shift`.
- `request` was associated with `u` as the requester.
- `request` was associated with `employee` as the employee.
- `request.requestedDate` was set to the current time.
- `request.status` was set to `SENT`.

---

## OK2: releaseShift

**Operation:** `releaseShift(shift : Shift, reason : String)`

**Cross references:** UC4

**Preconditions:**
- `u` is associated with `shift` (assigned to).

**Postconditions:**
- An instance `release` of `ShiftRelease` was created.
- `release.reason` was set to `reason`.
- `release.releasedDate` was set to the current time.
- `release.status` was set to `RELEASED`.
- `release` was associated with `shift` (concerns).
- `release` was associated with `u` (performed by).
- The association between `shift` and `u` (assigned to) was broken.
- `shift.status` was set to `AVAILABLE`.

---

## OK3: takeShift

**Operation:** `takeShift(shift : Shift)`

**Cross references:** UC7

**Preconditions:**
- `shift.status` is `AVAILABLE`.

**Postconditions:**
- `shift` was associated with `u` (assigned to).
- `shift.status` was set to `ASSIGNED`.
- If a `ShiftRelease` `release` existed for `shift` with status `RELEASED`, `release.status` was set to `TAKEN_OVER`.

---

## OK4: assignUserToShift

**Operation:** `assignUserToShift(user : User, shift : Shift)`

**Cross references:** UC3

**Preconditions:**
- `u` is an `Admin`.
- `shift.status` is `AVAILABLE`.

**Postconditions:**
- `shift` was associated with `user` (assigned to).
- `shift.status` was set to `ASSIGNED`.
- If a `ShiftRelease` `release` existed for `shift` with status `RELEASED`, `release.status` was set to `TAKEN_OVER`.

---

## OK5: createUser

**Operation:** `createUser(firstName : String, lastName : String, username : String, password : String, role : String)`

**Cross references:** UC8, UC12

**Preconditions:**
- `u` is an `Admin`.
- No `User` with the same `username` already exists.

**Postconditions:**
- An instance `user` of `User` was created.
- `user.firstName`, `user.lastName`, `user.username`, `user.password` and `user.role` were set to the corresponding parameters.
- If `role` is admin, `user` was created as an instance of `Admin`.

---

## OK6: editUser

**Operation:** `editUser(user : User, firstName : String, lastName : String, username : String, password : String, role : String)`

**Cross references:** UC11

**Preconditions:**
- `u` is an `Admin`.
- If `username` was changed, no other `User` with that `username` already exists.

**Postconditions:**
- `user.firstName`, `user.lastName`, `user.username`, `user.password` and `user.role` were set to the corresponding parameters.

---

## OK7: deleteUser

**Operation:** `deleteUser(user : User)`

**Cross references:** UC9

**Preconditions:**
- `u` is an `Admin`.

**Postconditions:**
- The associations between `user` and the `Shift` instances that `user` was assigned to were broken.
- `status` was set to `AVAILABLE` on the `Shift` instances that `user` was assigned to.
- All `ShiftRelease` and `ShiftSwapRequest` instances associated with `user` were deleted.
- The instance `user` was deleted.

---

## No contract

- **logIn and logOut (UC5, UC6):** The domain model has no concept or attribute for a user being logged in. A postcondition like "user was logged in" does not change anything in the domain model and therefore cannot be written as a Larman postcondition. See caveats.
- **UC10:** Is access to admin functions, not a state change.
- **Read operations** (view shift schedule, view available shifts): do not change state.

## Caveats

- **Multiplicity User–Shift:** The domain model has `1` on the `User` side of "assigned to", so a `Shift` must always have exactly one `User`. This conflicts with OK2 and OK7, where a shift becomes available, and with a new shift being created without a user. The contracts assume `0..1`. Correct the multiplicity in the domain model.
- **Login:** If you want a contract for `logIn`, the domain model needs a concept for it, e.g. a `Session` that is created at login and deleted at logout. Otherwise, leave `logIn` and `logOut` without a contract.
- **Username:** You have said that login is done with initials + password. The domain model has `username` and not `initials`. I have used `username` and assumed it is the initials. If `username` must be unique, that is a precondition in OK5 and OK6.
- **Requester and employee (OK1):** The domain model has only one unnamed association between `ShiftSwapRequest` and `User`. It cannot distinguish between requester and employee. Give it two associations with role names.
- **Multiplicity on ShiftSwapRequest:** `0..*` on both the `User` and `Shift` sides means that a request can belong to many shifts and many users. The contract assumes exactly one `Shift`, one requester and one employee.
- **Status values:** The domain model only shows the attribute `status`, not the values. I have assumed `SENT` (request), `RELEASED` and `TAKEN_OVER` (release), and `AVAILABLE` and `ASSIGNED` (shift). Change them to fit yours.
- **Admin and role:** `User.role` and the subclass `Admin` say the same thing twice. Pick one approach, and then adjust "`u` is an `Admin`" and OK5 accordingly. `Admin.adminRights` is not set in OK5 because the value is unknown.
- **OK7:** Deleting the associated `ShiftRelease` and `ShiftSwapRequest` instances is a design choice. `ShiftRelease` must have exactly one `User` and one `Shift`, so they cannot be left without them.
- **Operation names:** The operation names must match your SSDs.
