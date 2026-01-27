# Quick Start Guide - Account Controller

## ?? Get Started in 5 Minutes

### Step 1: Configure Email (2 min)

**Option A: Gmail (Easiest for Development)**

1. Go to https://myaccount.google.com/apppasswords
2. Generate app password (16 characters)
3. Open `appsettings.json` in Dorgham_GYM folder
4. Update:
   ```json
   "EmailSettings": {
     "SmtpHost": "smtp.gmail.com",
     "SmtpPort": 587,
     "SenderEmail": "your-email@gmail.com",
     "SenderPassword": "your-16-char-app-password"
   }
   ```

**Option B: Test Without Email (Development Only)**

Edit `EmailService.cs` to always return true:
```csharp
public async Task<bool> SendEmailAsync(string email, string subject, string htmlMessage)
{
    // For development testing
    return await Task.FromResult(true);
}
```

### Step 2: Verify Database Connection (1 min)

Check `appsettings.json` ConnectionString:
```json
"ConnectionStrings": {
  "TechTaskDB": "Server=localhost;Database=TechnicalTaskDB;User Id=sa;Password=sa;..."
}
```

### Step 3: Run the Application (1 min)

```bash
dotnet run
```

Navigate to: `https://localhost:7001/Account/Login`

### Step 4: Test Features (1 min)

**Test Registration:**
1. Click "Register here" link
2. Fill all fields:
   - First Name: John
   - Last Name: Doe
   - Email: john@example.com
   - Phone: 01001234567
   - Address: Cairo, Egypt
   - Gender: Male
   - Password: StrongPass123!
3. Click Register
4. Check email for confirmation link
5. Click confirmation link
6. See success message

**Test Login:**
1. Go to Login page
2. Enter email or username
3. Enter password
4. Click Login
5. See success message

---

## ?? API Endpoints (For API Project)

Once implemented, these endpoints will be available:

```
POST   /api/account/login              - Login
POST   /api/account/register           - Register new customer
POST   /api/account/confirm-email      - Confirm email address
POST   /api/account/forgot-password    - Request password reset
POST   /api/account/reset-password     - Reset password with token
```

---

## ?? File Structure

```
Dorgham_GYM/
??? Controllers/
?   ??? HomeController.cs
?   ??? AccountController.cs          ? NEW
??? Views/
?   ??? Home/
?   ?   ??? Index.cshtml
?   ?   ??? Privacy.cshtml
?   ??? Account/                      ? NEW FOLDER
?       ??? Login.cshtml
?       ??? Register.cshtml
?       ??? ConfirmEmail.cshtml
?       ??? ForgotPassword.cshtml
?       ??? ForgotPasswordConfirmation.cshtml
?       ??? ResetPassword.cshtml
??? Program.cs                        ?? UPDATED
??? appsettings.json                  ?? UPDATED
??? ACCOUNT_IMPLEMENTATION_GUIDE.md   ?? NEW
??? EMAIL_CONFIGURATION.md            ?? NEW
??? IMPLEMENTATION_SUMMARY.md         ?? NEW

TechnicalTask.BusinessLogic/
??? DTOs/
?   ??? AccountDtos/
?       ??? ConfirmEmailDto.cs        ? NEW
?       ??? ForgotPasswordDto.cs      ? NEW
?       ??? ResetPasswordDto.cs       ? NEW
??? Services/
?   ??? AccountService.cs             ?? UPDATED (added 3 methods)
?   ??? EmailService.cs               ? NEW
??? Interfaces/
    ??? IServices/
        ??? IAccountService.cs        ?? UPDATED (added 3 methods)
        ??? IEmailService.cs          ? NEW
```

---

## ?? Key Features

### ? Authentication
- Login with email or username
- Password validation
- Session management via TempData

### ? Registration
- Customer registration with profile
- Password strength enforcement
- Phone number validation (Egypt format)
- Gender selection

### ? Email Management
- Email confirmation
- Forgot password recovery
- Password reset with token
- SMTP email sending

### ? Security
- CSRF protection on all forms
- Password complexity requirements
- Token-based verification
- Secure SMTP communication

---

## ?? Test Cases

### Happy Path (All Works)
```
1. Register ? Confirm Email ? Login ? Logout ?
2. Login ? Forgot Password ? Reset Password ? Login ?
```

### Error Handling
```
1. Invalid email format ? Show error
2. Weak password ? Show requirements
3. Mismatched passwords ? Show error
4. Duplicate email ? Show error
5. Invalid token ? Show error
```

---

## ?? Common Issues & Solutions

| Issue | Solution |
|-------|----------|
| Email not received | Check appsettings.json SMTP settings |
| "Database not found" | Verify ConnectionString and run migrations |
| Validation errors | Ensure password has uppercase, lowercase, digit, special char |
| Token errors | Token valid for 24 hours, can't be reused |
| CSRF token missing | Use @Html.AntiForgeryToken() in forms (already done) |

---

## ?? Documentation

- **ACCOUNT_IMPLEMENTATION_GUIDE.md** - Complete feature documentation
- **EMAIL_CONFIGURATION.md** - Email setup instructions
- **IMPLEMENTATION_SUMMARY.md** - Full technical summary

---

## ?? Routes Reference

| Action | Route | Method |
|--------|-------|--------|
| Login Form | /Account/Login | GET |
| Login Submit | /Account/Login | POST |
| Register Form | /Account/Register | GET |
| Register Submit | /Account/Register | POST |
| Confirm Email | /Account/ConfirmEmail | GET |
| Forgot Password Form | /Account/ForgotPassword | GET |
| Forgot Password Submit | /Account/ForgotPassword | POST |
| Reset Password Form | /Account/ResetPassword | GET |
| Reset Password Submit | /Account/ResetPassword | POST |
| Logout | /Account/Logout | POST |

---

## ?? Example Email Flows

### Confirmation Email
```
From: your-email@gmail.com
To: user@example.com
Subject: Email Confirmation

Hi User,

Please confirm your email by clicking the link below:
https://localhost:7001/Account/ConfirmEmail?userId=1&token=XXX

Thank you!
```

### Reset Password Email
```
From: your-email@gmail.com
To: user@example.com
Subject: Reset Your Password

Hi User,

Click the link below to reset your password:
https://localhost:7001/Account/ResetPassword?userId=1&token=XXX

Link expires in 24 hours.
```

---

## ? Next Steps

1. ? Email Configuration (completed)
2. ? Account Controller (completed)
3. ?? Create Admin Dashboard (coming next)
4. ?? Customer Management Pages
5. ?? Order Management Pages
6. ?? Gym Membership System

---

## ?? What You Can Do Now

? Users can register as customers
? Users can confirm their email
? Users can login/logout
? Users can reset forgotten passwords
? Users see validation errors
? Emails are sent (if configured)
? Sessions are managed
? CSRF attacks are prevented

---

## ?? Pro Tips

1. **For Development**: Skip email configuration, test forms work
2. **Gmail Tip**: Use app-specific password, not regular password
3. **Testing**: Check database directly to verify data is saved
4. **Debugging**: Use browser F12 to inspect network requests
5. **Performance**: EmailService is async, won't block UI

---

## ?? Need Help?

1. Check the documentation files
2. Review error messages in browser
3. Check Application Output window for exceptions
4. Use browser DevTools (F12) to debug

---

**Ready to go!** ??

Start by visiting: `https://localhost:7001/Account/Register`

---
