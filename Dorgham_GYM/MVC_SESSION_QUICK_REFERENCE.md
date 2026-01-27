# MVC Account Service - Quick Reference

## ?? What Changed?

Account Service refactored from **API-focused** to **MVC-focused**:

```
BEFORE: Login ? JWT Token ? TempData
AFTER:  Login ? ApplicationUser ? Session
```

---

## ?? Key Changes at a Glance

### 1. Service Interface Change
```csharp
// BEFORE
public Task<Result<string>> Login(LoginUserDto loginUserDTO);

// AFTER
public Task<Result<ApplicationUser>> Login(LoginUserDto loginUserDTO);
```

### 2. Controller Login Method
```csharp
// BEFORE
TempData["Token"] = result.ReturnedObj;

// AFTER
var user = result.ReturnedObj;
HttpContext.Session.SetUserSession(user.Id, user.UserName ?? "", user.Email ?? "");
```

### 3. Controller Logout Method
```csharp
// BEFORE
TempData.Remove("Token");

// AFTER
HttpContext.Session.ClearUserSession();
```

---

## ?? Using Sessions in Your Code

### In Controllers
```csharp
// Check if user is logged in
if (HttpContext.Session.IsUserLoggedIn())
{
    var userId = HttpContext.Session.GetUserId();
    var userName = HttpContext.Session.GetUserName();
    var email = HttpContext.Session.GetEmail();
}

// Set user session (done automatically in AccountController)
HttpContext.Session.SetUserSession(userId, userName, email);

// Clear on logout (done automatically)
HttpContext.Session.ClearUserSession();
```

### In Views
```html
@if (Context.Session.IsUserLoggedIn())
{
    <p>Welcome, @Context.Session.GetUserName()!</p>
}
```

---

## ?? Files Modified

| File | Changes |
|------|---------|
| `IAccountService.cs` | Login return type: `Result<string>` ? `Result<ApplicationUser>` |
| `AccountService.cs` | Removed JWT, added IConfiguration, improved error handling |
| `AccountController.cs` | Removed TempData token, added session management |
| `Program.cs` | Added session middleware & configuration |
| `SessionHelper.cs` | NEW - Extension methods for session management |

---

## ?? Session Configuration

**In Program.cs:**
- Session timeout: 1 hour
- HttpOnly: true (secure from JavaScript)
- Account lockout: 5 failed attempts, 15 min timeout

---

## ? Build Status

? **Compiles successfully**
? **No warnings**
? **All dependencies resolved**
? **Ready for development**

---

## ?? New Methods Available

### SessionHelper Extension Methods
```csharp
// Set user session
HttpContext.Session.SetUserSession(int userId, string userName, string email);

// Get user ID
int? userId = HttpContext.Session.GetUserId();

// Get username
string userName = HttpContext.Session.GetUserName();

// Get email
string email = HttpContext.Session.GetEmail();

// Check if logged in
bool isLoggedIn = HttpContext.Session.IsUserLoggedIn();

// Clear on logout
HttpContext.Session.ClearUserSession();
```

---

## ?? Common Tasks

### Protect a Controller Method
```csharp
[HttpGet]
public IActionResult Dashboard()
{
    if (!HttpContext.Session.IsUserLoggedIn())
        return RedirectToAction("Login", "Account");
    
    var userId = HttpContext.Session.GetUserId();
    // ... load user-specific data ...
}
```

### Display Welcome Message
```html
@{
    var isLoggedIn = Context.Session.IsUserLoggedIn();
    var userName = Context.Session.GetUserName();
}

@if (isLoggedIn)
{
    <div class="alert alert-info">
        Welcome back, <strong>@userName</strong>!
    </div>
}
```

### Logout Button
```html
<form method="post" action="@Url.Action("Logout", "Account")">
    @Html.AntiForgeryToken()
    <button type="submit" class="btn btn-danger">Logout</button>
</form>
```

---

## ?? Session Data

After login, session contains:
- **UserId** (int) - Numeric ID of logged-in user
- **UserName** (string) - Username/email alias
- **Email** (string) - User's email address

---

## ?? User Flow

```
1. User visits /Account/Login
2. Enters email/username and password
3. Controller calls accountService.Login()
4. Service returns ApplicationUser object
5. Controller stores user in session
6. User redirected to Home
7. User can access protected pages (check session)
8. Click logout ? Session cleared
```

---

## ?? Important Notes

? **No JWT tokens** - Session-based now
? **No Bearer tokens** - Direct session access
? **Server-side sessions** - More secure
? **Automatic timeout** - 1 hour idle
? **Account lockout** - After 5 failed attempts

---

## ?? Testing Session

**In Browser Console:**
```javascript
// Check if session cookie exists
document.cookie // look for .AspNetCore.Session=...
```

**In Controller:**
```csharp
var sessionId = HttpContext.Session.Id;
var isLoggedIn = HttpContext.Session.IsUserLoggedIn();
```

---

## ?? Before You Start New Features

? Import SessionHelper in views/controllers:
```csharp
@using Dorgham_GYM.Helpers
// OR in controller
using Dorgham_GYM.Helpers;
```

? Always check session in protected methods:
```csharp
if (!HttpContext.Session.IsUserLoggedIn())
    return RedirectToAction("Login", "Account");
```

? Use SessionHelper methods consistently

---

## ?? You're Ready!

Account service is now **MVC-optimized** with:
- ? Session-based authentication
- ? Account lockout protection
- ? Easy session management
- ? Clean architecture

**Next steps:** Build MVC features using sessions! ??

---

**Questions?** See **MVC_REFACTORING_GUIDE.md** for detailed documentation.

---
