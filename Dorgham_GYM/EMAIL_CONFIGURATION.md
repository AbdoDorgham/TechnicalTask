# Email Configuration Quick Reference

## For Local Development (Gmail with App Password)

### Step 1: Enable 2-Factor Authentication
1. Go to https://myaccount.google.com/security
2. Enable 2-Step Verification

### Step 2: Generate App Password
1. Go to https://myaccount.google.com/apppasswords
2. Select "Mail" and "Windows Computer"
3. Google will generate a 16-character password
4. Copy this password

### Step 3: Update appsettings.json
```json
{
  "EmailSettings": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "SenderEmail": "your-email@gmail.com",
    "SenderPassword": "your-16-char-app-password"
  },
  "AppUrl": "https://localhost:7001"
}
```

### Step 4: Test Email Sending
1. Register a new account
2. You should receive a confirmation email
3. Click the confirmation link

---

## For Production (Gmail)

### Step 1: Create Google Cloud Project
1. Go to https://console.cloud.google.com
2. Create a new project
3. Enable Gmail API
4. Create OAuth 2.0 credentials
5. Use OAuth token instead of app password

### Configuration for OAuth:
```json
{
  "EmailSettings": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "SenderEmail": "your-business-email@gmail.com",
    "SenderPassword": "oauth-token"
  }
}
```

---

## Email Links Configuration

### Current Implementation
```
Confirmation: https://yourappurl.com/Account/ConfirmEmail?userId=1&token=XXX
Reset Password: https://yourappurl.com/Account/ResetPassword?userId=1&token=XXX
```

### Update AppUrl in appsettings.json:
- **Development**: `https://localhost:7001`
- **Production**: `https://yourdomain.com`

---

## Alternative SMTP Providers

### SendGrid
```json
{
  "SmtpHost": "smtp.sendgrid.net",
  "SmtpPort": 587,
  "SenderEmail": "apikey",
  "SenderPassword": "SG.your-api-key"
}
```

### Mailgun
```json
{
  "SmtpHost": "smtp.mailgun.org",
  "SmtpPort": 587,
  "SenderEmail": "postmaster@yourdomain.mailgun.org",
  "SenderPassword": "your-mailgun-password"
}
```

### AWS SES
```json
{
  "SmtpHost": "email-smtp.us-east-1.amazonaws.com",
  "SmtpPort": 587,
  "SenderEmail": "verified-email@yourdomain.com",
  "SenderPassword": "your-ses-smtp-password"
}
```

---

## Never Commit Credentials

### Use User Secrets (Development)
```bash
dotnet user-secrets init
dotnet user-secrets set "EmailSettings:SenderEmail" "your-email@gmail.com"
dotnet user-secrets set "EmailSettings:SenderPassword" "your-app-password"
```

### Use Azure Key Vault (Production)
1. Create Key Vault in Azure
2. Add secrets for email settings
3. Reference in code:
```csharp
var builder = WebApplication.CreateBuilder(args);
var keyVaultEndpoint = new Uri(builder.Configuration["KeyVault:VaultUri"]);
builder.Configuration.AddAzureKeyVault(keyVaultEndpoint, ...);
```

---

## Testing Email Configuration

### Manual Test
1. Start the application
2. Go to `/Account/Register`
3. Fill in all fields with valid data
4. Submit the form
5. Check your email for confirmation link

### Debugging
If email doesn't arrive:
1. Check `EmailService.cs` for exceptions
2. Verify SMTP credentials are correct
3. Ensure firewall allows port 587 outbound
4. Check email provider's rate limits
5. Use online tools to test SMTP: telnet smtp.gmail.com 587

---

## Default Test Credentials

After setup, you can test with:
- **Username**: testuser
- **Email**: testuser@gmail.com
- **Password**: TestPassword123!

---
