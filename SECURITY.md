### 1. What can I reach without a token?

The following endpoints are intentionally public:

- `RestaurantsController.GetOne`
- `RestaurantsController.BySearch`
- `RestaurantsController.GetById`
- `AuthController.Register`
- `AuthController.Login`

All other endpoints require authentication unless explicitly marked anonymous.

### 2. What can I reach with the wrong token?

A user authenticated with the Courier role cannot access endpoints restricted to Restaurant users. The API returns 403 Forbidden because the user's identity is valid, but the required permission is missing.

### 3. What if I change the ID?

If Customer B changes the request URL to access Customer A's order, the API must reject the request. It must verify that the authenticated customer owns the requested order before returning it. This prevents Broken Object Level Authorization (BOLA).

### 4. What if I send extra fields?

The API must not allow clients to control sensitive fields such as `totalEtb` and `customerId`. The server calculates the order amount and identifies the customer from the authenticated user's claims. Request DTOs should expose only permitted client inputs to prevent mass assignment.

### 5. What if I send far too much?

The API should protect itself using pagination limits, a 2 MB request body limit, and rate limiting. These controls prevent clients from requesting excessive data, sending oversized payloads, or overwhelming the server with too many requests.

### 6. What does the error tell me?

The API should return safe, generic error messages without exposing sensitive information. It must not reveal database table names, stack traces, internal implementation details, personal information, unique identifiers, or secrets. Login errors should not reveal whether an account exists.

### Exercise 2 — Register role injection

**Test:** Sent `"Role": "Restaurant"` in the registration request body.

**Result:** The API returned `201 Created`, but the response contained `"role": "Customer"`.

**Conclusion:** The API ignored the client-supplied role and assigned the default `Customer` role. The client cannot choose its own privileged role through registration.

**Implementation:** The `User.Role` property defaults to `UserRole.Customer`. The registration method does not assign the role from the client request.

Exercise 3 — Order field injection

Test 1: Sent "totalEtb": 1 in the order request body.

Result: The API successfully created the order and returned "totalAmount": 300.

Conclusion: The submitted amount did not control the order total. The server calculated the amount using the menu item's price and the requested quantity.

Test 2: Sent "customerId": 999 in the order request body.

Result: The API successfully created the order. The response did not contain customerId.

Conclusion: The CreateOrderRequest DTO does not expose a CustomerId property. However, the response alone does not prove how customer ownership is assigned internally.

Additional security finding: Inspection of OrderService.Add() revealed that CustomerPhone is assigned directly from req.CustomerPhone. The OrderOwnerHandler also checks ownership using phone numbers. This means the current implementation does not securely derive customer identity from the authenticated user.

Required improvement: Assign customer identity using the authenticated user's ID from the validated JWT, and retrieve the customer's p

### Exercise 7 — Move JWT signing key to User Secrets

**Problem:** The JWT signing key was stored in `appsettings.Development.json`, which is part of the project repository.

**Implementation:**

- Used .NET User Secrets to store the key outside the project directory.
- Stored it under the configuration key `Jwt:SecretKey`.
- Removed `SecretKey` from `appsettings.Development.json`.
- Kept the existing `JwtOptions` configuration binding unchanged.

**Verification:**

- Confirmed the signing key exists in User Secrets.
- Confirmed the application starts successfully.
- Confirmed `appsettings.json` and `appsettings.Development.json` contain no JWT signing key.

**Security note:** User Secrets are for development only. Production should use environment variables or a managed secrets vault.

### 7. What can I reach over the hub?

- Hub payloads carry only an order id and a status. No token, entity, phone number, address or amount is ever pushed.
- Every `Watch` call is authorized against the order with `OrderOwnerPolicy`. A refused call throws `HubException` and the connection joins no group.

### Day 67 — AI model rules

1. The model's reply is untrusted input. It is parsed, the category is matched by name against the six allowed values, and the confidence is clamped to 0–1. It is never rendered raw, executed, or used for any permission decision.
2. Authorization is code (Day 62). The model is never asked whether a user may do something.
3. Only the complaint text is sent, after phone numbers, emails and long digit runs are stripped. Never the order, the customer, tokens, keys or payment detail.
4. The API key is in user secrets. The prompt and the model's reply are never logged. Only text lengths, token counts and the correlation id are.
5. Prompt injection has no clean fix. Mitigations: instructions in the system message, delimited user text, no secrets in prompts, output validated to an enum, and instruction-like text routed to the General queue for a human.
6. The feature flag `Ai:Enabled` disables every provider call without a redeploy. With it off, complaints are still accepted and routed to General.
    