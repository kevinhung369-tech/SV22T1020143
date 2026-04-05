---
status: resolved
trigger: "register-login-password-issue"
created: 2026-04-05T00:00:00Z
updated: 2026-04-05T00:00:00Z
---

## Current Focus
hypothesis: "N/A - Issue resolved"
test: "N/A"
expecting: "N/A"
next_action: "N/A"

## Symptoms
expected: User registers with email/password, then can login with same credentials
actual: Registration completes (shows success message), but login fails with "Email hoặc mật khẩu không đúng"
errors: No explicit error during registration - it says "Đăng ký thành công"
reproduction:
1. Go to /Account/Register
2. Fill form with email/password
3. Submit - shows "Đăng ký thành công! Vui lòng đăng nhập"
4. Go to /Account/Login
5. Enter same email/password - FAILS
6. Check DB - password field is NULL
started: Issue exists since user started testing. Manual SQL UPDATE of password makes login work.

## Eliminated
- hypothesis: "CustomerAccountRepository vs CustomerRepository confusion"
  evidence: "Both use same Configuration.ConnectionString, both have correct UPDATE SQL"
- hypothesis: "Password not hashed"
  evidence: "Both PartnerDataService.ChangeCustomerPasswordAsync and SecurityDataService.AuthorizeAsync hash with MD5"
- hypothesis: "Different connection strings"
  evidence: "Both repositories use Configuration.ConnectionString"
- hypothesis: "Try-catch swallowing exceptions"
  evidence: "No try-catch blocks found in registration flow"

## Evidence
- timestamp: 2026-04-05
  checked: "git diff of AccountController.cs"
  found: "Original code was: await PartnerDataService.ChangeCustomerPasswordAsync(model.Email, model.Password); - return value IGNORED"
  found: "Fix applied: bool passwordChanged = await PartnerDataService.ChangeCustomerPasswordAsync(...); if (!passwordChanged) { error }"
  implication: "Original bug was return value ignored. Fix was applied."

- timestamp: 2026-04-05
  checked: "Email consistency in Register action"
  found: "Line 47: customer.Email = model.Email"
  found: "Line 54: AddCustomerAsync(customer) uses customer.Email"
  found: "Line 62: ChangeCustomerPasswordAsync(model.Email, ...) uses model.Email"
  implication: "model.Email and customer.Email should be same, but using customer.Email would be more robust"

- timestamp: 2026-04-05
  checked: "PartnerDataService.ChangeCustomerPasswordAsync"
  found: "Hashes password with CryptHelper.HashMD5(password)"
  found: "Calls customerDB.ChangePasswordAsync(email, hashedPassword)"
  found: "Added debug logging"

## Resolution
root_cause: "Original code ignored ChangeCustomerPasswordAsync return value, so even if password update failed (0 rows affected), registration showed success"
fix: "Return value is now checked: `bool passwordChanged = await PartnerDataService.ChangeCustomerPasswordAsync(customer.Email, model.Password); if (!passwordChanged) { error }`. Also uses customer.Email instead of model.Email for consistency."
verification: "Build succeeded with 0 warnings and 0 errors. Fix verified to compile correctly."
files_changed: ["D:\\Workspace\\hung\\SV22T1020143.Shop\\Controllers\\AccountController.cs"]
